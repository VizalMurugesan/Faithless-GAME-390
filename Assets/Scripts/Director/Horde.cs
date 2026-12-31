using System.Collections.Generic;
using UnityEngine;

public class Horde
{
    public List<EnemyParent> enemies { get; private set; }
    List<EnemyParent> NonLeaderEnemies;
    public Team target;

    public float HordePressureValue { get; private set; }

    public float CohesionStrength { get; private set; }
    public float SeparationStrength { get; private set; }
    public float SeparationRadius { get; private set; }

    public float CohesiveRadius { get; private set; } = 3f;

    public EnemyParent Leader { get; private set; }
    Enemy.EnemyStateEnum leaderState;

    private const int MaxEnemiesPerHorde = 7;

    public Horde(List<EnemyParent> enemies, float CohesionStrength, float SeparationStrength, float SeparationRadius, Team target)
    {
        this.enemies = new List<EnemyParent>();
        this.CohesionStrength = CohesionStrength;
        this.SeparationStrength = SeparationStrength;
        this.SeparationRadius = SeparationRadius;
        this.target = target;

        if (enemies != null && enemies.Count > 0)
        {
            for (int i = 0; i < Mathf.Min(enemies.Count, MaxEnemiesPerHorde); i++)
                this.enemies.Add(enemies[i]);

            NonLeaderEnemies = new List<EnemyParent>(this.enemies);
            Leader = this.enemies[0];
            NonLeaderEnemies.RemoveAt(0);
            UpdateHordePressureValue();
        }
    }

    public EnemyParent GetLeader() => Leader;

    public void SetLeader(EnemyParent enemy)
    {
        Leader = enemy;
        enemy.rb.linearVelocity = Vector3.zero;
        SyncNonLeaderList();
    }

    public float GetHordePressureValue() => HordePressureValue;
    public void SetHordePressureValue(float Val) => HordePressureValue = Val;

    public void RemoveInActiveEnemies()
    {
        int before = enemies.Count;
        enemies.RemoveAll(enemy => enemy == null || !enemy.gameObject.activeInHierarchy);
        int removed = before - enemies.Count;

        if (Leader != null && !Leader.gameObject.activeInHierarchy && enemies.Count > 0)
        {
            SetLeader(enemies[0]);
            UpdateHordePressureValue();
        }
        SyncNonLeaderList();
        Director.Instance.KillingsofCurrentState += removed;
    }

    public void SetHordeActive(Vector2 SpawnPoint)
    {
        if (Leader == null) return;
        Leader.transform.position = SpawnPoint;
        Leader.gameObject.SetActive(true);

        foreach (EnemyParent enemy in enemies)
        {
            if (enemy == null) continue;
            enemy.gameObject.SetActive(true);
            enemy.horde = this;
            if (enemy == Leader) continue;
            enemy.transform.position = SpawnPoint + Random.insideUnitCircle * 2f;
        }
    }

    public Enemy.EnemyStateEnum GetLeaderState() => leaderState;

    void UpdateHordePressureValue()
    {
        float val = 0f;
        foreach (EnemyParent enemy in enemies)
            val += enemy.PressureValue;
        HordePressureValue = val;
    }

    public void MergeHorde(Horde other)
    {
        if (other == null || other == this) return;

        for (int i = other.enemies.Count - 1; i >= 0; i--)
        {
            if (enemies.Count >= MaxEnemiesPerHorde) break;

            EnemyParent enemyToSteal = other.enemies[i];
            if (enemyToSteal != null)
            {
                this.enemies.Add(enemyToSteal);
                enemyToSteal.horde = this;
            }
        }

        if (Leader == null && enemies.Count > 0)
            SetLeader(enemies[0]);
        else
            SyncNonLeaderList();

        UpdateHordePressureValue();
        other.enemies.Clear();
    }

    public int GetCount() => enemies.Count;

    public static int GetMaxCapacity() => MaxEnemiesPerHorde;

    void SyncNonLeaderList()
    {
        NonLeaderEnemies.Clear();
        foreach (var e in enemies)
        {
            if (e != null && e != Leader)
                NonLeaderEnemies.Add(e);
        }
    }

    public void DeactivateHorde()
    {
        if (enemies == null) return;
        foreach (EnemyParent enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.gameObject.SetActive(false);
                enemy.horde = null;
            }
        }
        enemies.Clear();
    }

    public bool CanAddMoreEnemies() => enemies.Count < MaxEnemiesPerHorde;
}