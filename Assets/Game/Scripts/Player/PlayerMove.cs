using UnityEngine;
[RequireComponent(typeof(PlayerInput))]
public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _velocity;
    [SerializeField] private PlayerInput _input;
    private float _boostSpeed = 1f;
    [SerializeField] private Rigidbody _rigidbody;
    private void Awake()
    {
        _input = GetComponent<PlayerInput>();
        _rigidbody = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        Rotation();
        //Move();
    }
    private void FixedUpdate()
    {
        Move();
    }
    private void Move()
    {
        //float _verticalInput = Input.GetAxis("Vertical");
        if (_input.IsShiftHeld)
        {
            _boostSpeed = _velocity * 2;
        }
        else
        {
            _boostSpeed = _velocity * 1;
        }
       // _rigidbody.MovePosition(_rigidbody.position + _boostSpeed * _input.VerticalInput * Time.fixedDeltaTime * transform.forward);
        _rigidbody.AddForce(_boostSpeed * _input.VerticalInput * transform.forward, ForceMode.VelocityChange);

    }
    private void Rotation()
    {
        float xMouse = _input.XMouseInput;
        float yMouse = _input.YMouseInput;
        transform.Rotate(Vector3.up, xMouse, Space.Self);
        transform.Rotate(Vector3.right, -yMouse, Space.Self);
        transform.Rotate(Vector3.forward, -xMouse, Space.Self);
    }
}