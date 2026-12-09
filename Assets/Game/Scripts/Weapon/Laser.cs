using System.Collections;
using UnityEngine;
[RequireComponent(typeof(LineRenderer))]
public class Laser : MonoBehaviour, IWeapon
{
    [SerializeField] private WeaponGroup _weaponGroup = WeaponGroup.Secondary;
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private LaserDefinition _laserDefinition;
    public WeaponGroup WeaponGroup
    {
        get
        {
            return _weaponGroup;
        }
    }
    private Vector3 _currentPosition;
    private AudioClip _fireAudioClip;
    private AudioClip _reloadAudioClip;
    private float _laserDistance = 200f;
    private float _attackDelay = 1f;
    private float _delayFiring = 0.3f;
    private float _attackAmount = 0f;
    private float _currentTime = 0f;
    private bool _isCanFire = true;
    private LayerMask _hitLayerMask;
    private Coroutine _firingCoroutine;
    private WaitForSeconds _waitForSeconds;
    private void Awake()
    {
        if (_lineRenderer == null)
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }
        _lineRenderer.enabled = false;
    }
    public void Initialize()
    {
        _attackAmount = _laserDefinition.AttackAmount;
        _laserDistance = _laserDefinition.LaserDistance;
        _delayFiring = _laserDefinition.DelayFiring;
        _hitLayerMask = _laserDefinition.HitLayerMask;
        _attackDelay = _laserDefinition.AttackSpeed;
        _fireAudioClip = _laserDefinition.LaserFireAudioClip;
        _reloadAudioClip = _laserDefinition.LaserReloadAudioClip;

        _waitForSeconds = new WaitForSeconds(_delayFiring);
    }
    private void Update()
    {
        UpdateLaser();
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
        Vector3 direction = (aimPoint - transform.position).normalized;
        Vector3 endPoint = transform.position + direction * _laserDistance;

        AudioManager.Instance.PlaySFX(_fireAudioClip);
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, _laserDistance, _hitLayerMask))
        {
            endPoint = hit.point;
            IDamageable damagable = hit.transform.GetComponentInParent<IDamageable>();
            if (damagable != null)
            {
                HitInfo hitInfo = new HitInfo
                {
                    Damage = _attackAmount,
                    HitPosition = hit.point

                };
                damagable.TakeDamage(hitInfo);
            }
        }
        _currentPosition = endPoint;
        VisualizeFiring(endPoint);
        if (_firingCoroutine!=null)
        {
            StopCoroutine(_firingCoroutine);
        }
        _firingCoroutine = StartCoroutine(FiringCoroutine());
    }

    private void VisualizeFiring(Vector3 endPoint)
    {
        _lineRenderer.enabled = true;
        _lineRenderer.SetPosition(0, transform.position);
        _lineRenderer.SetPosition(1, endPoint);
    }

    private IEnumerator FiringCoroutine()
    {
        yield return _waitForSeconds;
        _firingCoroutine = null;
        _lineRenderer.enabled = false;
    }

    private void UpdateLaser()
    {
        if (!_lineRenderer.enabled)
        {
            return;
        }
        _lineRenderer.SetPosition(0, transform.position);
        _lineRenderer.SetPosition(1, _currentPosition);
    }

    
}