using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class PlayerControl : MonoBehaviour
{
    [SerializeField]private SpaceShipDefinition _shipDefinition;
    private PlayerAttack playerAttack;
    private PlayerMove _playerMove;
    private HealthSystem _healthSystem;
    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();
        _playerMove = GetComponent<PlayerMove>();
        _healthSystem = GetComponent<HealthSystem>();
    }
    private void Start()
    {
        _healthSystem.OnDeath += Dead;
        Initialize();
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void Initialize()
    {
        _healthSystem.Initialize(_shipDefinition.Health);
        _playerMove.Initialize(_shipDefinition.Velocity, _shipDefinition.LinearDrag);
        playerAttack.Initialize(_shipDefinition.ConvergenceDistance, _shipDefinition.TargetLayerMask);
    }
    private void OnDestroy()
    {
        _healthSystem.OnDeath -= Dead;
    }
    private void Dead()
    {
        GameEvents.PlayerDead();
    }
}