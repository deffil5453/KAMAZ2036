using UnityEngine;

public class AsteroidMove : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    private float _minScale = 1f;
    private float _maxScale = 3f;
    private float _rotationSpeed = 100f;
    private Vector3 _cashScale;
    private Vector3 _randomRotation;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
    public void Initialize(float minScale, float maxScale,float rotationSpeed)
    {
        _cashScale = transform.localScale;
        _minScale = minScale;
        _maxScale = maxScale;
        _rotationSpeed = rotationSpeed;
        Vector3 newScale = new Vector3
            (Random.Range(_minScale, _maxScale),
            Random.Range(_minScale, _maxScale),
            Random.Range(_minScale, _maxScale));
        transform.localScale = new Vector3(_cashScale.x * newScale.x, _cashScale.y * newScale.y, _cashScale.z * newScale.z);
        _randomRotation = new Vector3(Random.Range(-_rotationSpeed, _rotationSpeed), Random.Range(-_rotationSpeed, _rotationSpeed), Random.Range(-_rotationSpeed, _rotationSpeed));
        transform.rotation = Quaternion.Euler(_randomRotation);
    }
    private void FixedUpdate()
    {
        _rigidbody.MoveRotation(_rigidbody.rotation* Quaternion.Euler(_randomRotation * Time.fixedDeltaTime));
        //transform.Rotate(_randomRotation * Time.deltaTime);
    }
}