using UnityEngine;

public interface IShipInputMovement
{
    float XMouseInput { get; }
    float YMouseInput { get; }
    float VerticalInput { get; }
    bool IsShiftHeld { get; }
    bool IsShootHeld { get; }
}
