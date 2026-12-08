using System.Collections.Generic;
using System.Linq;
using UnityEngine;
[RequireComponent(typeof(PlayerInput))]
public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _velocity;
    [SerializeField] private PlayerInput _input;
    private float _boostSpeed = 1f;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] float _linearDrag = 2f;
    private List<Engine> _engines = new List<Engine>();
    private Quaternion _turnBuffet = Quaternion.identity;
    private bool _isBoost = false;
    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _rigidbody = GetComponent<Rigidbody>();
        _engines = GetComponentsInChildren<Engine>().ToList();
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
        //float _verticalInput = Input.GetAxis("Vertical");
         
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
            engine.Thrust(_input.VerticalInput, _isBoost);
        }
        _rigidbody.AddForce(_boostSpeed * _input.VerticalInput * transform.forward, ForceMode.Acceleration);
        _rigidbody.AddForce(_linearDrag * Time.fixedDeltaTime * -_rigidbody.linearVelocity, ForceMode.Acceleration);

    }
    private void Rotation()
    {

        _rigidbody.MoveRotation(_rigidbody.rotation * _turnBuffet);
        _turnBuffet = Quaternion.identity;
        //transform.Rotate(Vector3.up, xMouse, Space.Self);
        //transform.Rotate(Vector3.right, -yMouse, Space.Self);
        //transform.Rotate(Vector3.forward, -xMouse, Space.Self);
    }
}