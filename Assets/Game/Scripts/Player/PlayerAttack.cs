using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private Transform[] _spawnBulletPositions;
    [SerializeField] private GameObject _prefabBullet;
    [SerializeField, Min(2f)] private float _attack = 0f;
    [SerializeField] private Camera _camera;
    [SerializeField] private float _attackDelay = 1f;
    [SerializeField] private float _convergenceDistance = 400f;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private AudioClip _audioClip;
    private float _currentTime;
    public void SetBulletSpawnPositions(Transform[] positions)
    {
        _spawnBulletPositions = positions;
    }
    private void Update()
    {
        _currentTime += Time.deltaTime;
        if (Input.GetMouseButton(0) && _currentTime >= _attackDelay)
        {
            _currentTime = 0f;
            Shoot();
        }
    }
    private void Shoot()
    {
        Vector3 aimPoint = GetAimPoint();
        AudioManager.Instance.PlaySFX(_audioClip);
        for (int i = 0; i < _spawnBulletPositions.Length; i++)
        {
            Transform spawnPosition = _spawnBulletPositions[i];
            Vector3 direction = (aimPoint - spawnPosition.position).normalized;
            GameObject bullet = BulletPool.Instance.SpawnBullet(_prefabBullet, spawnPosition.position, Quaternion.LookRotation(direction));
            bullet.GetComponent<BulletControl>().Init(_attack);
        }

    }
    private Vector3 GetAimPoint()
    {
        Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, _layerMask, QueryTriggerInteraction.Ignore))
        {
            return hit.point;
        }
        return ray.GetPoint(_convergenceDistance);
    }
}