using System.Collections;
using UnityEngine;

public class Laser : MonoBehaviour, IWeapon
{
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private LaserDefinition _laserDefinition;
    private AudioClip _fireAudioClip;
    private AudioClip _reloadAudioClip;
    private float _laserDistance = 200f;
    private float _attackDelay = 1f;
    private float _delayFiring = 0.3f;
    private float _attackAmount;
    private float _currentTime = 0f;
    private bool _isCanFire = true;
    private bool _isReloading = false;
    private LayerMask _hitLayerMask;
    private void Update()
    {
        //if (_isReloading)
        //{
        //    return;
        //}
        _currentTime += Time.deltaTime;
        if (_currentTime >= _attackDelay && !_isCanFire)
        {
            //_isReloading = false;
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
        Vector3 direction = (aimPoint - transform.position).normalized;
        Vector3 endPoint = transform.position + direction * _laserDistance;

        AudioManager.Instance.PlaySFX(_fireAudioClip);
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit,_laserDistance,_hitLayerMask))
        {
            endPoint = hit.point;
            IDamageable damagable = hit.transform.GetComponentInParent<IDamageable>();
            if (damagable!=null)
            {
                HitInfo hitInfo = new HitInfo
                {
                    Damage = _attackAmount,
                    HitPosition = hit.point

                };
                damagable.TakeDamage(hitInfo);
            }
        }
        _lineRenderer.enabled = true;
        _lineRenderer.SetPosition(0, transform.position);
        _lineRenderer.SetPosition(1, endPoint);
        StartCoroutine(FilingCoroutine());
    }
    private IEnumerator FilingCoroutine()
    {        
        yield return new WaitForSeconds(_delayFiring);
        _lineRenderer.enabled = false; 
        _lineRenderer.SetPosition(0, transform.position);
        _lineRenderer.SetPosition(1, transform.position);
        //_isReloading = true;
    }

    public void Inizialize()
    {
        _attackAmount = _laserDefinition.AttackAmount;
        _laserDistance = _laserDefinition.LaserDistance;
        _delayFiring = _laserDefinition.DelayFiring;
        _hitLayerMask = _laserDefinition.HitLayerMask;
        _attackDelay = _laserDefinition.AttackSpeed;
        _fireAudioClip = _laserDefinition.LaserFireAudioClip;
        _reloadAudioClip = _laserDefinition.LaserReloadAudioClip;
    }
}