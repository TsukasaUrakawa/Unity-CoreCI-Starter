using System;
using UnityEngine;

namespace CoreCIStarter.Stage1.ObjectPooling
{
    /// <summary>
    /// [Issue #1 課題用スターターコード（アンチパターン）]
    /// 現在は発射のたびに Instantiate / 新規生成、回収のたびに Destroy を呼んでおり、
    /// オブジェクト生成数の増加と毎回の GC アロケーションが発生します。
    ///
    /// TODO (Issue #1):
    /// 1. UnityEngine.Pool.ObjectPool&lt;Bullet&gt;（または自作オブジェクトプール）を導入し、
    ///    弾丸インスタンスを再利用する構造へリファクタリングしてください。
    /// 2. プール上限（maxPoolSize）を超えた回収分は破棄し、シーン内の保持数を上限以下に抑えてください。
    /// 3. プール再利用時の発射・回収ループで GC Alloc が 0 B になるように実装してください
    ///    （Instantiate / Destroy 以外の隠れ GC にも注意してください）。
    /// 4. このコンポーネント破棄時（OnDestroy）に、プール内に残った弾丸もクリーンアップしてください。
    /// </summary>
    public sealed class BulletShooter : MonoBehaviour
    {
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private int maxPoolSize = 10;
        [SerializeField] private float fireInterval = 0.05f;
        [SerializeField] private float bulletSpeed = 10f;
        [SerializeField] private float bulletLifetime = 0.2f;
        [SerializeField] private bool autoFire;

        private float _fireTimer;

        /// <summary>プールに保持できる弾丸の最大数。</summary>
        public int MaxPoolSize => maxPoolSize;

        /// <summary>これまでに新規生成された弾丸の総数。</summary>
        public int TotalCreatedCount { get; private set; }

        /// <summary>これまでに発射された延べ弾数。</summary>
        public int TotalFiredCount { get; private set; }

        /// <summary>現在アクティブに飛行中の弾丸数。</summary>
        public int ActiveBulletCount { get; private set; }

        /// <summary>テストおよび外部からのパラメータ設定用メソッド。</summary>
        public void Configure(
            int poolSize,
            float interval = 0.05f,
            float speed = 10f,
            float lifetime = 0.2f,
            bool enableAutoFire = false)
        {
            if (poolSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(poolSize), "poolSize must be greater than 0.");
            }

            maxPoolSize = poolSize;
            fireInterval = interval;
            bulletSpeed = speed;
            bulletLifetime = lifetime;
            autoFire = enableAutoFire;
            _fireTimer = 0f;

            // TODO: Configure で poolSize が変更されるため、既存プールがあればクリアして再構築（または遅延初期化）する
        }

        public void SetAutoFire(bool enabled)
        {
            autoFire = enabled;
        }

        private void Update()
        {
            if (!autoFire)
            {
                return;
            }

            _fireTimer += Time.deltaTime;
            if (_fireTimer >= fireInterval)
            {
                _fireTimer -= fireInterval;
                Fire();
            }
        }

        /// <summary>
        /// 弾丸を 1 発発射します。
        /// TODO: 毎回新規生成するのではなく、オブジェクトプールから取得して再利用するように変更してください。
        /// </summary>
        public Bullet Fire()
        {
            // アンチパターン: 発射のたびに新規生成している
            Bullet bullet = CreateBulletInstance();
            bullet.gameObject.SetActive(true);
            bullet.Launch(
                transform.position,
                transform.forward,
                bulletSpeed,
                bulletLifetime,
                ReturnBullet);

            TotalFiredCount++;
            ActiveBulletCount++;
            return bullet;
        }

        /// <summary>
        /// 使い終わった弾丸を回収します。
        /// TODO: 毎回 Destroy するのではなく、オブジェクトプールへ返却するように変更してください。
        /// </summary>
        public void ReturnBullet(Bullet bullet)
        {
            if (bullet == null || !bullet.IsLaunched)
            {
                return;
            }

            bullet.MarkReturned();
            ActiveBulletCount = Mathf.Max(0, ActiveBulletCount - 1);

            // アンチパターン: 回収のたびに破棄しているため、次回発射時にまた生成コストと GC が発生する
            bullet.gameObject.SetActive(false);
            Destroy(bullet.gameObject);
        }

        /// <summary>
        /// 弾丸インスタンスを新規生成するヘルパー。
        /// 生成数（TotalCreatedCount）を計測するため、プールからの新規生成時にもこのメソッドを使用してください。
        /// </summary>
        private Bullet CreateBulletInstance()
        {
            TotalCreatedCount++;

            if (bulletPrefab != null)
            {
                return Instantiate(bulletPrefab);
            }

            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Bullet";
            go.transform.localScale = Vector3.one * 0.25f;

            if (go.TryGetComponent<Collider>(out Collider col))
            {
                col.enabled = false;
            }

            return go.AddComponent<Bullet>();
        }
    }
}
