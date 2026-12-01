using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _velocity;
    [SerializeField] private float _sensivity = 2f;
    private float _yaw = 0f;
    private float _pitch = 0f;
    private float _roll = 0f;
    private float _boostSpeed = 1f;
    private void Update()
    {
        Rotation();
        Move();
    }
    private void Move()
    {
        float _verticalInput = Input.GetAxis("Vertical");
        if (Input.GetKey(KeyCode.LeftShift))
        {
            _boostSpeed = _velocity * 2;
        }
        else
        {
            _boostSpeed = _velocity * 1;
        }

        transform.position += _boostSpeed * _verticalInput * Time.deltaTime * transform.forward;
    }
    private void Rotation()
    {
        float xMouse = Input.GetAxis("Mouse X") * _sensivity;
        float yMouse = Input.GetAxis("Mouse Y") * _sensivity;
        transform.Rotate(Vector3.up, xMouse, Space.Self);
        transform.Rotate(Vector3.right, -yMouse, Space.Self);
        transform.Rotate(Vector3.forward, -xMouse, Space.Self);
        //_yaw += xMouse;
        //_pitch -= yMouse;
        //float targetRoll = xMouse * 5f;
        //_roll = Mathf.Lerp(_roll, targetRoll, Time.deltaTime /** 5f*/);
        //transform.localRotation = Quaternion.Euler(_pitch, _yaw, _roll);
    }
}
