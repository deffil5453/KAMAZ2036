using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<int> OnKillEnemy;
    public static event Action OnPlayerDied;
    public static void PlayerDead()
    {
        OnPlayerDied?.Invoke();
    }
    public static void EnemyKilled(int health)
    {
        OnKillEnemy?.Invoke(health);
    }
}
