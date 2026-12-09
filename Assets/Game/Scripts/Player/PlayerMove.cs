using System.Collections.Generic;
using System.Linq;
using UnityEngine;
[RequireComponent(typeof(PlayerInput))]
public class PlayerMove : MonoBehaviour
{
    private float _velocity;
    [SerializeField] private PlayerInput _input;
    private float _boostSpeed = 1f;
    [SerializeField] private Rigidbody _rigidbody;
    float _linearDrag = 2f;
    private List<Engine> _engines = new List<Engine>();
    private Quaternion _turnBuffet = Quaternion.identity;
    private bool _isBoost = false;
    private void Awake()
    {
        if (_input == null)
        {
            _input = GetComponent<PlayerInput>();
        }
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody>();
        }
        if (_engines.Count == 0)
        {
            _engines = GetComponentsInChildren<Engine>().ToList();
        }
    }
    public void Initialize(float velocity, float linearDrag)
    {
        _velocity = velocity;
        _linearDrag = linearDrag;
    }
    private void Update()
    {
        float xMouse = _input.XMouseInput;
        float yMouse = _input.YMouseInput;
        _turnBuffet = _turnBuffet * Quaternion.Euler(-yMouse, xMouse, -xMouse);
    }
    private void FixedUpdate()
    {
        Rotation();
        Move();
    }
    private void Move()
    {
        if (_input.IsShiftHeld)
        {
            _isBoost = true;
            _boostSpeed = _velocity * 2;
        }
        else
        {
            _isBoost = false;
            _boostSpeed = _velocity * 1;
        }
        foreach (Engine engine in _engines)
        {
            if (engine != null)
            {
                engine.Thrust(_input.VerticalInput, _isBoost);
            }
        }
        _rigidbody.AddForce(_boostSpeed * _input.VerticalInput * transform.forward, ForceMode.Acceleration);
        _rigidbody.AddForce(_linearDrag * Time.fixedDeltaTime * -_rigidbody.linearVelocity, ForceMode.Acceleration);

    }
    private void Rotation()
    {
        _rigidbody.MoveRotation(_rigidbody.rotation * _turnBuffet);
        _turnBuffet = Quaternion.identity;
    }
}