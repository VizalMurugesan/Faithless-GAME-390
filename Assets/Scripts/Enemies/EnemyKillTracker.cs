using UnityEngine;
using System;

//Used to track enemy kills
//Used for artifacts
public static class EnemyKillTracker
{
    public static event Action<GameObject, GameObject> OnEnemyKilled;
    
    //Called by HealthSystem when an enemy dies
    public static void NotifyEnemyKilled(GameObject enemy, GameObject killer)
    {
        if (enemy == null || killer == null) return;
        
        OnEnemyKilled?.Invoke(enemy, killer);
    }
}

