using UnityEngine;
[CreateAssetMenu(fileName = "newShip", menuName = "Def/Ship/newShip")]
public class SpaceShipDefinition : ScriptableObject
{
    public float Health = 100f;
    public float Velocity;
    public float ConvergenceDistance = 400f;
    public float LinearDrag = 2f;
    public LayerMask TargetLayerMask;
}