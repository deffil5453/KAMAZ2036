using UnityEngine;

public class Blaster : MonoBehaviour, IWeapon
{
    [SerializeField]private BulletDefinition _bulletDefinition;
    [SerializeField] private BlasterDefinition _blasterDefinition;
     private AudioClip _audioClip;
     private float _attackDelay = 1f;
    private float _currentTime = 0f;
    private bool _isCanFire = true;
    private void Update()
    {
        _currentTime += Time.deltaTime;
        if (_currentTime >= _attackDelay && !_isCanFire)
        {
            _currentTime = 0f;
            _isCanFire = true;
        }
    }
    public void Shoot(Vector3 aimPoint)
    {
        if (!_isCanFire)
        {
            return;
        }

        _isCanFire = false;
        AudioManager.Instance.PlaySFX(_audioClip);
        //for (int i = 0; i < _spawnBulletPositions.Length; i++)
        //{
        //    //Transform spawnPosition = _spawnBulletPositions[i];
        //}
        Vector3 direction = (aimPoint - transform.position).normalized;
        GameObject bullet = BulletPool.Instance.SpawnBullet(_bulletDefinition.PrefabBullet, transform.position, Quaternion.LookRotation(direction));
        bullet.GetComponent<BulletControl>().Init(_bulletDefinition);
    }

    public void Inizialize()
    {
        _attackDelay = _blasterDefinition.AttackDelay;
        _audioClip = _blasterDefinition.BlasterFireAudioClip;
    }
}
