using UnityEngine;
using UnityEngine.PlayerLoop;
using Random = UnityEngine.Random;

public class AsteroidMove : MonoBehaviour
{
    private float _minScale = 1f;
    private float _maxScale = 3f;
    private float _rotationSpeed = 100f;
    private Vector3 _cashScale;
    private Vector3 _randomRotation;
    private void Start()
    {
        _cashScale = transform.localScale;
        Vector3 newScale = new Vector3
            (Random.Range(_minScale, _maxScale), 
            Random.Range(_minScale, _maxScale), 
            Random.Range(_minScale, _maxScale));
        transform.localScale = new Vector3(_cashScale.x*newScale.x, _cashScale.y * newScale.y, _cashScale.z * newScale.z);
        _randomRotation = new Vector3(Random.Range(-_rotationSpeed, _rotationSpeed), Random.Range(-_rotationSpeed, _rotationSpeed), Random.Range(-_rotationSpeed, _rotationSpeed));
    }
    private void Update()
    {
        transform.Rotate(_randomRotation*Time.deltaTime);
    }
}