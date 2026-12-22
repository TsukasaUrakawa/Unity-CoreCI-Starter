using System.Collections;
using CoreCIStarter.Stage1.ObjectPooling;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace CoreCIStarter.Tests.PlayMode.Stage1.ObjectPooling
{
    /// <summary>
    /// Issue #1 判定用 PlayMode テスト。
    /// REVIEW_RULES.md に従い、このテストファイルは原則書き換えず、Runtime 側の実装を修正して合格させてください。
    /// </summary>
    public sealed class BulletShooterPoolTests
    {
        private GameObject _shooterObject;
        private BulletShooter _shooter;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            CleanupSceneBullets();
            yield return null;

            _shooterObject = new GameObject("BulletShooter_Test");
            _shooter = _shooterObject.AddComponent<BulletShooter>();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_shooterObject != null)
            {
                UnityEngine.Object.Destroy(_shooterObject);
                _shooterObject = null;
                _shooter = null;
            }

            CleanupSceneBullets();
            yield return null;
        }

        [UnityTest]
        public IEnumerator FireAndReturn_100Times_ReusesInstancesWithinPoolLimit()
        {
            const int maxPoolSize = 10;
            const int shotCount = 100;

            _shooter.Configure(poolSize: maxPoolSize, lifetime: 1.0f, enableAutoFire: false);

            for (int i = 0; i < shotCount; i++)
            {
                Bullet bullet = _shooter.Fire();
                Assert.That(bullet, Is.Not.Null, "発射された弾丸が null です。");
                Assert.That(bullet.gameObject.activeSelf, Is.True, "発射直後の弾丸はアクティブである必要があります。");

                _shooter.ReturnBullet(bullet);
                Assert.That(bullet.gameObject.activeSelf, Is.False, "回収後の弾丸は非アクティブである必要があります。");
            }

            // Destroy が呼ばれていた場合に確実に反映させるため 1 フレーム待機
            yield return null;

            Bullet[] sceneBullets = UnityEngine.Object.FindObjectsByType<Bullet>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            Assert.That(
                _shooter.TotalCreatedCount,
                Is.LessThanOrEqualTo(maxPoolSize),
                $"100 回発射・回収しても新規生成数は上限（{maxPoolSize}）以下である必要があります。");
            Assert.That(
                sceneBullets.Length,
                Is.InRange(1, maxPoolSize),
                $"回収後もプール内に弾丸が保持され、シーン上の弾丸総数は 1〜{maxPoolSize} の範囲である必要があります。");
            Assert.That(_shooter.ActiveBulletCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator FireBurstAndReturn_ExceedingMaxPoolSize_KeepsSceneObjectCountWithinLimit()
        {
            const int maxPoolSize = 5;
            const int burstCount = 12;

            _shooter.Configure(poolSize: maxPoolSize, lifetime: 2.0f, enableAutoFire: false);

            var activeBullets = new Bullet[burstCount];
            for (int i = 0; i < burstCount; i++)
            {
                activeBullets[i] = _shooter.Fire();
                Assert.That(activeBullets[i], Is.Not.Null);
            }

            for (int i = 0; i < burstCount; i++)
            {
                _shooter.ReturnBullet(activeBullets[i]);
            }

            // 上限超過分の Destroy 完了を待つ
            yield return null;

            Bullet[] sceneBullets = UnityEngine.Object.FindObjectsByType<Bullet>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            Assert.That(
                sceneBullets.Length,
                Is.InRange(1, maxPoolSize),
                $"上限（{maxPoolSize}）を超える同時発射の回収後、シーン上の弾丸数は 1〜{maxPoolSize} の範囲に収まる必要があります。");
            Assert.That(_shooter.ActiveBulletCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator AutoFire_OverTime_ReusesExpiredBulletsWithoutExceedingLimit()
        {
            const int maxPoolSize = 10;
            const int targetShots = 20;

            _shooter.Configure(
                poolSize: maxPoolSize,
                interval: 0.02f,
                speed: 10f,
                lifetime: 0.05f,
                enableAutoFire: true);

            float elapsed = 0f;
            const float timeoutSeconds = 5f;
            while (_shooter.TotalFiredCount < targetShots && elapsed < timeoutSeconds)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            _shooter.SetAutoFire(false);
            yield return new WaitForSeconds(0.15f);
            yield return null;

            Bullet[] sceneBullets = UnityEngine.Object.FindObjectsByType<Bullet>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            Assert.That(
                _shooter.TotalFiredCount,
                Is.GreaterThanOrEqualTo(targetShots),
                "一定間隔での自動発射が想定回数まで完了しませんでした。");
            Assert.That(
                _shooter.TotalCreatedCount,
                Is.LessThan(_shooter.TotalFiredCount),
                "時間経過で自動回収された弾丸が再利用されておらず、発射数と同じ数だけ新規生成されています。");
            Assert.That(
                sceneBullets.Length,
                Is.InRange(1, maxPoolSize),
                $"全弾回収後のシーン内弾丸数は 1〜{maxPoolSize} の範囲である必要があります。");
            Assert.That(_shooter.ActiveBulletCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator FireAndReturn_WarmPool_DoesNotAllocateGcMemory()
        {
            _shooter.Configure(poolSize: 10, lifetime: 1.0f, enableAutoFire: false);

            // 1 回目の生成パスおよび 2 回目の再利用パスの双方をウォームアップ（JIT・初期確保を除外）
            for (int i = 0; i < 2; i++)
            {
                Bullet warmup = _shooter.Fire();
                _shooter.ReturnBullet(warmup);
            }

            yield return null;

            Assert.That(
                () =>
                {
                    for (int i = 0; i < 50; i++)
                    {
                        Bullet bullet = _shooter.Fire();
                        _shooter.ReturnBullet(bullet);
                    }
                },
                Is.Not.AllocatingGCMemory(),
                "プール再利用時の発射・回収ループで GC Alloc が発生しています（Instantiate/Destroy や毎回のデリゲート生成を確認してください）。");
        }

        private static void CleanupSceneBullets()
        {
            Bullet[] remaining = UnityEngine.Object.FindObjectsByType<Bullet>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            for (int i = 0; i < remaining.Length; i++)
            {
                if (remaining[i] != null)
                {
                    UnityEngine.Object.Destroy(remaining[i].gameObject);
                }
            }
        }
    }
}
