using System;
using UnityEngine;

namespace CoreCIStarter.Stage1.ObjectPooling
{
    /// <summary>
    /// 発射された弾丸の移動と生存時間を管理するコンポーネント。
    /// 生存時間が経過すると、登録されたコールバックを通じて発射元へ回収を通知します。
    /// </summary>
    public sealed class Bullet : MonoBehaviour
    {
        private Vector3 _direction;
        private float _speed;
        private float _remainingLifetime;
        private Action<Bullet> _onExpired;
        private bool _isLaunched;

        public float RemainingLifetime => _remainingLifetime;
        public bool IsLaunched => _isLaunched;

        public void Launch(
            Vector3 position,
            Vector3 direction,
            float speed,
            float lifetime,
            Action<Bullet> onExpired)
        {
            transform.position = position;
            _direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector3.forward;
            _speed = speed;
            _remainingLifetime = lifetime;
            _onExpired = onExpired;
            _isLaunched = true;
        }

        public void MarkReturned()
        {
            _isLaunched = false;
            _onExpired = null;
        }

        private void Update()
        {
            if (!_isLaunched)
            {
                return;
            }

            transform.position += _direction * (_speed * Time.deltaTime);
            _remainingLifetime -= Time.deltaTime;

            if (_remainingLifetime <= 0f)
            {
                Expire();
            }
        }

        private void Expire()
        {
            if (!_isLaunched)
            {
                return;
            }

            Action<Bullet> callback = _onExpired;
            _onExpired = null;
            callback?.Invoke(this);
        }
    }
}
