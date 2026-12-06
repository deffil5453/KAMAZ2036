using UnityEngine;
using UnityEngine.U2D;

public class PlayerInput : MonoBehaviour, IShipInputMovement
{
    [SerializeField] private float _sensivity = 2f;

    public float XMouseInput { get; private set; }

    public float YMouseInput { get; private set; }

    public float VerticalInput { get; private set; }

    public bool IsShiftHeld { get; private set; }

    public bool IsShootHeld { get; private set; }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void Update()
    {
        XMouseInput = Input.GetAxis("Mouse X") * _sensivity;
        YMouseInput = Input.GetAxis("Mouse Y") * _sensivity;
        VerticalInput = Input.GetAxis("Vertical");
        if (Input.GetKey(KeyCode.LeftShift))
        {
            IsShiftHeld = true;
        }
        else
        {
            IsShiftHeld = false;
        }

        if (Input.GetMouseButton(0))
        {
            IsShootHeld = true;
        }
        else
        {
            IsShootHeld = false;
        }

    }

}