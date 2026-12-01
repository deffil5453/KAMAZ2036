using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _velocity;
    [SerializeField] private float _sensivity = 2f;
    private float _yaw = 0f;
    private float _pitch = 0f;
    private float _roll = 0f;
    private void Update()
    {
        Rotation();
        Move();
    }
    private void Move()
    {
        float _verticalInput = Input.GetAxis("Vertical");

        transform.position += _verticalInput * _velocity * transform.forward * Time.deltaTime;
    }
    private void Rotation()
    {
        float xMouse = Input.GetAxis("Mouse X") * _sensivity;
        float yMouse = Input.GetAxis("Mouse Y") * _sensivity;
        _yaw += xMouse;
        _pitch -= yMouse;
        float targetRoll = -xMouse * 15f;
        _roll = Mathf.Lerp(_roll, targetRoll, Time.deltaTime * 5f);
        transform.localRotation = Quaternion.Euler(_pitch, _yaw, _roll);
    }
}
