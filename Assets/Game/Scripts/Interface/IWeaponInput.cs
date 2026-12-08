using UnityEngine;

public interface IWeaponInput
{
    bool IsPrimaryShootHeld { get; }
    bool IsSecondaryShootHeld { get; }
}