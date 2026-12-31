using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;
using FMOD.Studio;
//using FMOD;

public class Director : MonoBehaviour
{
    public static Director Instance { get; private set; }

    // Backing fields for properties
    private List<Horde> _hordes;
    private List<Team> _teams;
    private int _waveCount;
    private bool _isInSafeMode;
    private int _killingsofCurrentState;

    // Public read-only properties for external access
    public int WaveCount { get => _waveCount; internal set => _waveCount = value; }
    public bool IsInSafeMode { get => _isInSafeMode; internal set => _isInSafeMode = value; }
    public List<Team> Teams { get => _teams; internal set => _teams = value; }
    public List<Horde> Hordes { get => _hordes; internal set => _hordes = value; }
    public int KillingsofCurrentState { get => _killingsofCurrentState; internal set => _killingsofCurrentState = value; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        EventReference var = fmodEvent[SceneManager.GetActiveScene().buildIndex - 2];
        musicMan =  new MusicManager(var);

    }

    public EventReference[] fmodEvent;
    MusicManager musicMan;

    [Header("Chest Management")]
    public GameObject chestToSpawn;
    private Vector2 chestSpawnPos;

    [Header("Enemy Lists For Object Pooling")]
    public EnemyParent[] EnemiesType1;
    public EnemyParent[] EnemiesType2;
    public EnemyParent[] EnemiesType3;
    public EnemyParent[] EnemiesType4;
    public EnemyParent[] EnemiesType5;
    public EnemyParent[] EnemiesType6;
    public EnemyParent[] EnemiesType7;

    private List<EnemyParent> AllInActiveEnemies;

    [Header("Pressure Configuration")]
    public float IntervalBetweenDecisions;
    public float MinimalPressureMultiplier;
    bool spawning = true;

    [Header("State Durations")]
    public float BuildPressureDuration;
    public float MaintainPeakPressureDuration;
    public float ReducePressureToMinimalDuration;
    public float MaintainMinimalPressureDuration;

    [Header("Kill Requirements")]
    public int BuildPressureKillings;
    public int MaintainPeakPressureKillings;
    public int ReducePressureToMinimalKillings;
    public int MaintainMinimalPressureKillings;

    [Header("Serialized For Debug")]
    [SerializeField] private float CurrentPressure;
    private float PressureStateCooldownTimer;
    private float DecisionCooldownTimer;
    private float TotalTime;
    [SerializeField] private float PeakPressure;
    private float CurrentPressure;
    private int killsToGet;

    private bool archdemonAlive = false;

    [Header("Difficulty Multiplier After Each Wave")]
    public float DifficultyMultiplier = 1.1f;

    public enum StateEnum
    {
        BuildingPressure,
        MaintainingPeakPressure,
        ReducingPressureToMinimal,
        MaintainingMinimalPressure,
        SafeZone
    }
    public StateEnum State;

    enum Difficulty { Easy, Normal, Hard, NightMare }
    [SerializeField] Difficulty difficulty;

    private List<PressureState> PressureStates;
    private PressureState CurrentState;
    private PressureState DefaultState;

    private const float AttackDecisionThreshold = 6.0f;

    [Header("Dynamic Flocking Settings")]
    public float CohesiveStrength;
    public float SeperationStrength;
    public float SeperationRadius = 2.0f;
    public float NarrowSeperationRadius = 0.8f;
    private float _currentSeperationRadius;

    [Header("UI")]
    [SerializeField] TMP_Text WaveIndicatorText;

    public void Start()
    {
        Startup();
    }

    public void Startup()
    {
        WaveIndicatorText = GameObject.FindWithTag("GrabText").GetComponent<TMP_Text>();
        Hordes = new List<Horde>();
        Teams = new List<Team>();
        PressureStates = new List<PressureState>();
        AllInActiveEnemies = new List<EnemyParent>();

        PeakPressure = PeakPressure * GetDifficultyMultiplier();
        InitializePressureStates();
        CurrentState = DefaultState;
        State = ChangeStateEnumAccordingToCurrent(CurrentState.Name);

        AllInActiveEnemies.AddRange(EnemiesType1);
        AllInActiveEnemies.AddRange(EnemiesType2);
        AllInActiveEnemies.AddRange(EnemiesType6);
        AllInActiveEnemies.AddRange(EnemiesType5);
        AllInActiveEnemies.AddRange(EnemiesType4);
        AllInActiveEnemies.AddRange(EnemiesType3);
        AllInActiveEnemies.AddRange(EnemiesType7);

        GameObject[] foundplayers = GameObject.FindGameObjectsWithTag("Player");
        List<GameObject> playersInTeamA = new List<GameObject>();
        foreach (var player in foundplayers)
            playersInTeamA.Add(player);

        Teams.Add(new Team(playersInTeamA));
        StartCoroutine(PauseWaves());
    }

    public void FixedUpdate()
    {
        killsToGet = CurrentState.KillingsReqToEndState;
        HandleHordeFlocking();
        TotalTime += Time.fixedDeltaTime;

        if (!IsInSafeMode)
            DecisionCooldownTimer += Time.fixedDeltaTime;
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Main Menu" || SceneManager.GetActiveScene().name == "Game Over")
            Destroy(this.gameObject);

        if (!spawning) 
        {
            Debug.Log($"<color=grey>Spawning disabled, waiting...</color>");
            return;
        }

        UpdateTeamsCurrentRoom();

        if (AreAllTeamsInSafeZone())
        {
            HandleSafeZoneLogic();
            return;
        }
        else if (IsInSafeMode)
        {
            ExitSafeZoneLogic();
        }

        RemoveInActiveDeadEnemies();
        CurrentPressure = CheckForCurrrentPressure();

        if (DecisionCooldownTimer > IntervalBetweenDecisions)
        {
            Debug.Log($"<color=yellow>SPAWN DECISION: State={State}, CurrentPressure={CurrentPressure}, MaxPressure={CurrentState.MaxPressure}</color>");
            DecisionCooldownTimer = 0f;

            CurrentState.InvokeActionMethod();
            UpdateHordeAggroLogic();
            CurrentPressure = CheckForCurrrentPressure();
            HellModeInfo.Instance.CheckForRevivals(WaveCount);
            CheckForSplitHordes(15.0f);
            CheckForHordeMerges(5.0f, 12.0f);
            CheckForSplitTeams(20f);
            CheckForTeamMerges(20f);
        }

        if (PressureStateCooldownTimer >= CurrentState.Duration || KillingsofCurrentState >= CurrentState.KillingsReqToEndState)
        {
            ChangeToNextState();
        }
        else
        {
            PressureStateCooldownTimer += Time.deltaTime;
        }
    }

    public void NotifyArchdemonSpawned()
    {
        archdemonAlive = true;
        musicMan.SetMusicState(2);
    }

    public void NotifyArchdemonDied()
    {
        archdemonAlive = false;
        TriggerWaveClear();
    }

    public void SetChestSpawnPoint(Vector2 pos)
    {
        chestSpawnPos = pos;
    }

    public Vector3 CalculateSpawnPositionNearTeam(Team team)
    {
        return CalculatePositionToSpawnNormal(team);
    }

    IEnumerator RevealWaveIndicator()
    {
        float alpha = 1f;
        WaveIndicatorText.color = new Color(WaveIndicatorText.color.r, WaveIndicatorText.color.g, WaveIndicatorText.color.b, alpha);
        yield return new WaitForSeconds(2f);
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime / 2f;
            WaveIndicatorText.color = new Color(WaveIndicatorText.color.r, WaveIndicatorText.color.g, WaveIndicatorText.color.b, alpha);
            yield return null;
        }
    }

    IEnumerator PauseWaves()
    {
        HandleSafeZoneLogic();
        spawning = false;
        yield return new WaitForSeconds(20f);
        spawning = true;
        musicMan.SetMusicState(1);
        WaveIndicatorText.color = Color.red;
        WaveIndicatorText.text = $"Wave: {WaveCount + 1}";
        StartCoroutine(RevealWaveIndicator());
        ExitSafeZoneLogic();
    }

    private bool AreAllTeamsInSafeZone()
    {
        if (Teams == null || Teams.Count == 0) return false;
        foreach (Team team in Teams)
        {
            if (team.CurrentRoom == null || team.CurrentRoom.roomType != Room.RoomType.SafeZone)
                return false;
        }
        return true;
    }

    private void HandleSafeZoneLogic()
    {
        if (!IsInSafeMode)
        {
            Debug.Log("<color=green>Director: Entering Safe Zone Mode</color>");
            IsInSafeMode = true;
            State = StateEnum.SafeZone;
        }

        CurrentPressure = 0;

        if (Hordes.Count > 0)
        {
            for (int i = Hordes.Count - 1; i >= 0; i--)
            {
                Horde h = Hordes[i];
                foreach (var enemy in h.enemies)
                {
                    if (enemy != null) enemy.gameObject.SetActive(false);
                }
                h.enemies.Clear();
                Hordes.RemoveAt(i);
            }
            AddingInActiveEnemiesBackIntoTheArray();
        }

        DecisionCooldownTimer = 0;
        PressureStateCooldownTimer = 0;

        if (CurrentState != DefaultState)
        {
            CurrentState = DefaultState;
            CurrentState.ResetMaxPressure();
        }
    }

    private void ExitSafeZoneLogic()
    {
        Debug.Log("<color=red>Director: Exiting Safe Zone Mode</color>");
        IsInSafeMode = false;
        State = ChangeStateEnumAccordingToCurrent(CurrentState.Name);
        musicMan.SetMusicState(1);
    }

    public void HandleHordeFlocking()
    {
        if (Hordes == null) return;

        float leaderBufferRadius = 2.5f;
        float smoothSpeed = 5f;

        foreach (Horde horde in Hordes)
        {
            EnemyParent leaderEnemy = horde.GetLeader();
            if (horde == null || leaderEnemy == null) continue;

            Node leaderNode = HellModeInfo.Instance.pathFinder.GetNodeFromWorldPos(leaderEnemy.transform.position);
            float targetRadius = (leaderNode != null && leaderNode.isNarrowPath) ? NarrowSeperationRadius : SeperationRadius;
            _currentSeperationRadius = Mathf.Lerp(_currentSeperationRadius, targetRadius, Time.fixedDeltaTime * smoothSpeed);

            Vector3 leaderPos = leaderEnemy.transform.position;

            foreach (EnemyParent enemy in horde.enemies)
            {
                if (enemy == null || enemy.gameObject == null || enemy == leaderEnemy) continue;
                if (enemy.IsBeingKnockedBack) continue;

                Rigidbody2D rb = enemy.rb;
                if (rb == null) continue;

                Vector3 currentPos = enemy.transform.position;
                float distToLeader = Vector3.Distance(currentPos, leaderPos);

                Vector3 cohesionForce = Vector3.zero;
                if (distToLeader > leaderBufferRadius)
                {
                    cohesionForce = (leaderPos - currentPos).normalized * (CohesiveStrength * 0.5f);
                }
                else if (distToLeader < leaderBufferRadius * 0.5f)
                {
                    cohesionForce = (currentPos - leaderPos).normalized * (CohesiveStrength * 0.2f);
                }

                Vector3 separationForce = Vector3.zero;
                int separationCount = 0;

                foreach (EnemyParent neighbor in horde.enemies)
                {
                    if (neighbor == null || neighbor == enemy) continue;
                    float checkRadius = (neighbor == leaderEnemy) ? _currentSeperationRadius * 1.5f : _currentSeperationRadius;
                    float distance = Vector3.Distance(currentPos, neighbor.transform.position);
                    if (distance < checkRadius && distance > 0.01f)
                    {
                        separationForce += (currentPos - neighbor.transform.position).normalized / distance;
                        separationCount++;
                    }
                }

                if (separationCount > 0)
                    separationForce = (separationForce / separationCount) * (SeperationStrength * 1.2f);

                Vector3 targetVelocity = (cohesionForce + separationForce).normalized * 5f;
                if (!enemy.IsBeingKnockedBack)
                    rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, targetVelocity, Time.fixedDeltaTime * 10f);
            }
        }
    }

    void UpdateHordeAggroLogic()
    {
        if (Hordes == null || Hordes.Count == 0) return;

        for (int i = Hordes.Count - 1; i >= 0; i--)
        {
            Horde horde = Hordes[i];
            if (horde == null || horde.enemies.Count == 0) continue;

            EnemyParent leader = horde.GetLeader();
            if (leader == null) continue;

            GameObject target = leader.GetNearestPlayer();
            if (target == null) continue;

            bool pathPossible = HellModeInfo.Instance.pathFinder.IsPathPossible(leader.transform.position, target.transform.position);
            if (!pathPossible)
            {
                Debug.LogWarning($"Horde {i} leader cannot find path. Deactivating horde.");
                horde.DeactivateHorde();
                Hordes.RemoveAt(i);
                continue;
            }

            float distanceToTarget = Vector3.Distance(leader.transform.position, target.transform.position);
            if (distanceToTarget > AttackDecisionThreshold)
            {
                leader.isAggroed = true;
                leader.targetPlayer = target;
                leader.TakeDecision();
            }
            else
            {
                GetEveryHordeEnemyToTakeDecision(horde, target);
            }
        }
    }

    void GetEveryHordeEnemyToTakeDecision(Horde horde, GameObject targetPlayer)
    {
        foreach (EnemyParent enemy in horde.enemies)
        {
            if (enemy == null || enemy.gameObject == null) continue;
            if (enemy.IsBeingKnockedBack) continue;
            enemy.isAggroed = true;
            enemy.targetPlayer = targetPlayer;
            enemy.TakeDecision();
        }
    }

    public void CheckForSplitHordes(float distanceThreshold)
    {
        List<Horde> newHordes = new List<Horde>();

        foreach (Horde horde in Hordes)
        {
            if (horde == null || horde.enemies == null || horde.enemies.Count <= 1) continue;

            EnemyParent leader = horde.GetLeader();
            if (leader == null) continue;

            Vector3 leaderPos = leader.transform.position;
            List<EnemyParent> stragglers = new List<EnemyParent>();

            foreach (EnemyParent enemy in horde.enemies)
            {
                if (enemy == null || enemy == leader) continue;
                if (Vector3.Distance(enemy.transform.position, leaderPos) > distanceThreshold)
                    stragglers.Add(enemy);
            }

            if (stragglers.Count > 0)
            {
                foreach (var straggler in stragglers)
                    horde.enemies.Remove(straggler);

                Horde newHorde = new Horde(stragglers, horde.CohesionStrength, horde.SeparationStrength, horde.SeparationRadius, horde.target);
                newHorde.SetHordeActive(stragglers[0].transform.position);
                newHordes.Add(newHorde);
            }
        }

        if (newHordes.Count > 0)
            Hordes.AddRange(newHordes);
    }

    public void CheckForHordeMerges(float mergeDistThreshold, float playerSafeDistThreshold)
    {
        List<Horde> hordesToRemove = new List<Horde>();

        for (int i = 0; i < Hordes.Count; i++)
        {
            Horde hordeA = Hordes[i];
            if (hordesToRemove.Contains(hordeA) || hordeA.GetLeader() == null) continue;

            for (int j = i + 1; j < Hordes.Count; j++)
            {
                Horde hordeB = Hordes[j];
                if (hordesToRemove.Contains(hordeB) || hordeB.GetLeader() == null) continue;

                float distBetweenHordes = Vector3.Distance(hordeA.GetLeader().transform.position, hordeB.GetLeader().transform.position);
                if (distBetweenHordes > mergeDistThreshold) continue;

                Vector3 midPoint = (hordeA.GetLeader().transform.position + hordeB.GetLeader().transform.position) / 2f;
                if (hordeA.target != null && Vector3.Distance(midPoint, hordeA.target.GetMidpoint()) < playerSafeDistThreshold) continue;
                if (hordeA.GetCount() + hordeB.GetCount() > Horde.GetMaxCapacity()) continue;

                hordeA.MergeHorde(hordeB);
                hordesToRemove.Add(hordeB);
            }
        }

        foreach (Horde h in hordesToRemove)
            Hordes.Remove(h);
    }

    public void SpawnHorde(List<EnemyParent> enemies, float cohesiveStrength, float seperationStrength, float seperationRadius, Vector2 spawnPos, Team target)
    {
        Horde horde = new Horde(enemies, cohesiveStrength, seperationStrength, seperationRadius, target);
        Hordes.Add(horde);
        horde.SetHordeActive(spawnPos);
    }

    void RemoveInActiveDeadEnemies()
    {
        for (int i = Hordes.Count - 1; i >= 0; i--)
        {
            Hordes[i].RemoveInActiveEnemies();
            if (Hordes[i].enemies == null || Hordes[i].enemies.Count == 0)
                Hordes.RemoveAt(i);
        }
        AddingInActiveEnemiesBackIntoTheArray();
    }

    void AddingInActiveEnemiesBackIntoTheArray()
    {
        foreach (EnemyParent enemy in EnemiesType1)
            if (!enemy.gameObject.activeInHierarchy && !AllInActiveEnemies.Contains(enemy)) AllInActiveEnemies.Add(enemy);
        foreach (EnemyParent enemy in EnemiesType2)
            if (!enemy.gameObject.activeInHierarchy && !AllInActiveEnemies.Contains(enemy)) AllInActiveEnemies.Add(enemy);
        foreach (EnemyParent enemy in EnemiesType6)
            if (!enemy.gameObject.activeInHierarchy && !AllInActiveEnemies.Contains(enemy)) AllInActiveEnemies.Add(enemy);
        foreach (EnemyParent enemy in EnemiesType5)
            if (!enemy.gameObject.activeInHierarchy && !AllInActiveEnemies.Contains(enemy)) AllInActiveEnemies.Add(enemy);
        foreach (EnemyParent enemy in EnemiesType4)
            if (!enemy.gameObject.activeInHierarchy && !AllInActiveEnemies.Contains(enemy)) AllInActiveEnemies.Add(enemy);
        foreach (EnemyParent enemy in EnemiesType3)
            if (!enemy.gameObject.activeInHierarchy && !AllInActiveEnemies.Contains(enemy)) AllInActiveEnemies.Add(enemy);
        foreach (EnemyParent enemy in EnemiesType7)
            if (!enemy.gameObject.activeInHierarchy && !AllInActiveEnemies.Contains(enemy)) AllInActiveEnemies.Add(enemy);
    }

    float CheckForCurrrentPressure()
    {
        float val = 0f;
        foreach (Horde horde in Hordes)
            val += horde.GetHordePressureValue();
        return val;
    }

    List<EnemyParent> CalculateHordeToSpawn(float Pressure)
    {
        List<EnemyParent> horde = new List<EnemyParent>();
        float TotalPressure = 0f;
        int iterations = 0;

        Debug.Log($"<color=cyan>CalculateHordeToSpawn called with Pressure: {Pressure}, Pool size: {AllInActiveEnemies.Count}</color>");

        while (TotalPressure < Pressure && iterations <= 100)
        {
            if (AllInActiveEnemies.Count == 0) 
            {
                Debug.Log($"<color=yellow>Pool is empty after {horde.Count} enemies selected</color>");
                return horde;
            }

            int random = UnityEngine.Random.Range(0, AllInActiveEnemies.Count);
            EnemyParent RandomEnemy = AllInActiveEnemies[random];

            if (RandomEnemy == null)
            {
                Debug.LogWarning("RandomEnemy is null!");
                AllInActiveEnemies.RemoveAt(random);
                continue;
            }

            HealthSystem health = RandomEnemy.GetComponent<HealthSystem>();
            if (health != null)
            {
                health.Heal(999);
                health.ResetIsDead();
            }
            
            Collider2D col = RandomEnemy.GetComponent<Collider2D>();
            if (col != null)
                col.enabled = true;

            Debug.Log($"<color=blue>Enemy selected: {RandomEnemy.name}, PressureValue: {RandomEnemy.PressureValue}</color>");

            if (TotalPressure + RandomEnemy.PressureValue > Pressure * 1.2f)
            {
                iterations++;
                continue;
            }

            horde.Add(RandomEnemy);
            AllInActiveEnemies.Remove(RandomEnemy);
            TotalPressure += RandomEnemy.PressureValue;
            iterations++;
        }
        
        Debug.Log($"<color=green>Horde created with {horde.Count} enemies, Total Pressure: {TotalPressure}</color>");
        return horde;
    }

    Vector3 CalculatePositionToSpawnNormal(Team team)
    {
        Vector2 origin = team.GetMidpoint();
        Vector2 direction = UnityEngine.Random.insideUnitCircle.normalized;

        float coneAngle = 45f;
        float checkRadius = 4f;
        float startDistance = 15f;
        float maxDistance = 30f;
        float stepDistance = 1f;
        int angleSteps = 5;
        int gridSafetyRadius = 1;

        LayerMask mask = LayerMask.GetMask("Obstacles", "Player", "Enemy");
        float halfCone = coneAngle / 2f;

        for (float d = startDistance; d <= maxDistance; d += stepDistance)
        {
            for (int i = -angleSteps; i <= angleSteps; i++)
            {
                float t = (float)i / angleSteps;
                float angle = t * halfCone * Mathf.Deg2Rad;
                Vector2 rotated = RotateVector(direction, angle);
                Vector2 testPos = origin + rotated * d;

                Collider2D hit = Physics2D.OverlapCircle(testPos, checkRadius, mask);
                if (hit == null && AreNeighborsValid(testPos, gridSafetyRadius))
                    return testPos;
            }
        }

        Debug.Log("Spawn location fallback triggered");
        Vector2 fallback = origin + direction * startDistance;
        if (AreNeighborsValid(fallback, 1)) return fallback;
        return new Vector2(origin.x + 8, origin.y + 8);
    }

    Vector3 CalculatePositionToSpawnForHorde(Team team)
    {
        Vector2 origin = team.GetMidpoint();
        Vector2 spawnPos = Vector2.zero;
        bool validPositionFound = false;
        int attempts = 0;

        while (!validPositionFound && attempts < 15)
        {
            Vector2 randomDir = UnityEngine.Random.insideUnitCircle.normalized;
            float spawnDist = UnityEngine.Random.Range(15f, 20f);
            Vector2 testPos = origin + randomDir * spawnDist;

            bool isOutOfBounds = HellModeInfo.Instance.pathFinder.IsCordOuttaWorld(testPos);
            bool isInsideWall = Physics2D.OverlapCircle(testPos, 1f, LayerMask.GetMask("Obstacles"));

            if (!isOutOfBounds && !isInsideWall)
            {
                spawnPos = testPos;
                validPositionFound = true;
            }
            attempts++;
        }

        if (!validPositionFound)
            spawnPos = origin + UnityEngine.Random.insideUnitCircle.normalized * 5f;

        return spawnPos;
    }

    private bool AreNeighborsValid(Vector2 worldPos, int radius)
    {
        PathFinder pf = HellModeInfo.Instance.pathFinder;
        Node centerNode = pf.GetNodeFromWorldPos(worldPos);
        if (centerNode == null || !centerNode.IsWalkable) return false;

        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                int checkX = centerNode.x + x;
                int checkY = centerNode.y + y;

                if (checkX < 0 || checkY < 0 || checkX >= pf.tileManager.MapWidth || checkY >= pf.tileManager.MapHeight)
                    return false;

                Node neighbor = pf.grid.GetNode(checkX, checkY);
                if (neighbor == null || !neighbor.IsWalkable) return false;
            }
        }
        return true;
    }

    private Vector2 RotateVector(Vector2 v, float angleRad)
    {
        float cos = Mathf.Cos(angleRad);
        float sin = Mathf.Sin(angleRad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos);
    }

    void InitializePressureStates()
    {
        PressureState BuildPressureState = new PressureState("BuildPressureState", BuildPressureDuration, PeakPressure * MinimalPressureMultiplier, null, CanStartBuildingPressure, BuildPressure, BuildPressureKillings);
        PressureState MaintainPeakPressureState = new PressureState("MaintainPeakPressureState", MaintainPeakPressureDuration, PeakPressure, null, ShouldMaintainPeakPressure, MaintainPeakPressure, MaintainPeakPressureKillings);
        PressureState ReducePressureToMinimalState = new PressureState("ReducePressureToMinimalState", ReducePressureToMinimalDuration, PeakPressure, null, ShouldLetThePressureGoDownToMinimal, LetThePressureGoDownToMinimal, ReducePressureToMinimalKillings);
        PressureState MaintainMinimalPressureState = new PressureState("MaintainMinimalPressureState", MaintainMinimalPressureDuration, PeakPressure * MinimalPressureMultiplier, null, ShouldMaintainMinimalPressure, MaintainMinimalPressure, MaintainMinimalPressureKillings);

        MaintainMinimalPressureState.SetNextState(BuildPressureState);
        BuildPressureState.SetNextState(MaintainPeakPressureState);
        MaintainPeakPressureState.SetNextState(ReducePressureToMinimalState);
        ReducePressureToMinimalState.SetNextState(MaintainMinimalPressureState);

        PressureStates.Add(BuildPressureState);
        PressureStates.Add(ReducePressureToMinimalState);
        PressureStates.Add(MaintainMinimalPressureState);
        PressureStates.Add(MaintainPeakPressureState);

        DefaultState = BuildPressureState;
    }

    void ChangeToNextState()
    {
        if (archdemonAlive) return;

        if (CurrentState.Name.Equals("ReducePressureToMinimalState"))
        {
            TriggerWaveClear();
            return;
        }

        PressureStateCooldownTimer = 0f;
        KillingsofCurrentState = 0;
        CurrentState = CurrentState.NextState;
        CurrentState.ResetMaxPressure();
        State = ChangeStateEnumAccordingToCurrent(CurrentState.Name);
    }

    void TriggerWaveClear()
    {
        musicMan.SetMusicState(0);
        WaveCount++;
        PeakPressure *= DifficultyMultiplier;
        Debug.Log($"<color=orange>Wave {WaveCount} Started. New Peak Pressure: {PeakPressure}</color>");

        foreach (var state in PressureStates)
        {
            if (state.Name.Equals("MaintainPeakPressureState"))
            {
                state.SetMaxPressure(PeakPressure);
                state.IncreaceKillingsReqToEndState(2);
            }
            else if (state.Name.Equals("MaintainMinimalPressureState"))
                state.SetMaxPressure(PeakPressure * MinimalPressureMultiplier);
        }



        WaveIndicatorText.color = Color.green;
        WaveIndicatorText.text = "Wave Cleared";
        StartCoroutine(RevealWaveIndicator());

        Instantiate(chestToSpawn, chestSpawnPos, Quaternion.identity);
        StartCoroutine(PauseWaves());

        List<GameObject> players = new List<GameObject>();
        players.AddRange(GameObject.FindGameObjectsWithTag("Player"));
        foreach (GameObject player in players)
            player.GetComponent<HealthSystem>().Heal(999);

        PressureStateCooldownTimer = 0f;
        KillingsofCurrentState = 0;
        CurrentState = CurrentState.NextState;
        CurrentState.ResetMaxPressure();
        State = ForceStateReset();
    }

    StateEnum ChangeStateEnumAccordingToCurrent(string StateName)
    {
        switch (StateName)
        {
            case "BuildPressureState": return StateEnum.BuildingPressure;
            case "MaintainPeakPressureState": return StateEnum.MaintainingPeakPressure;
            case "ReducePressureToMinimalState": return StateEnum.ReducingPressureToMinimal;
            case "MaintainMinimalPressureState": return StateEnum.MaintainingMinimalPressure;
            default: return StateEnum.BuildingPressure;
        }
    }

    StateEnum ForceStateReset()
    {
        return StateEnum.BuildingPressure;
    }

    bool CanAddPressure()
    {
        return CurrentState.MaxPressure - CurrentPressure >= 299f;
    }

    public bool CanStartBuildingPressure()
    {
        return State == StateEnum.BuildingPressure;
    }

    public void BuildPressure()
    {
        if (CurrentPressure >= CurrentState.MaxPressure) 
        {
            Debug.Log($"<color=orange>BuildPressure: CurrentPressure ({CurrentPressure}) >= MaxPressure ({CurrentState.MaxPressure}), returning early</color>");
            return;
        }

        float pressureNeeded = CurrentState.MaxPressure - CurrentPressure;
        Debug.Log($"<color=magenta>BuildPressure: Needs {pressureNeeded} pressure (Current: {CurrentPressure}, Max: {CurrentState.MaxPressure})</color>");

        foreach (Team team in Teams)
        {
            List<EnemyParent> enemiesToSpawn = CalculateHordeToSpawn(pressureNeeded);
            if (enemiesToSpawn.Count > 0)
            {
                Vector2 spawnPos = CalculatePositionToSpawnForHorde(team);
                Debug.Log($"<color=green>Spawning horde with {enemiesToSpawn.Count} enemies at {spawnPos}</color>");
                SpawnHorde(enemiesToSpawn, CohesiveStrength, SeperationStrength, SeperationRadius, spawnPos, team);
            }
            else
            {
                Debug.LogWarning("BuildPressure: No enemies returned from CalculateHordeToSpawn!");
            }
        }

        SetBuildPressureForNextTic();
    }

    void SetBuildPressureForNextTic()
    {
        float PressureToSetForNextTic = Mathf.Min(PeakPressure, CurrentState.MaxPressure + (PeakPressure - PeakPressure * MinimalPressureMultiplier) * IntervalBetweenDecisions / CurrentState.Duration);
        CurrentState.SetMaxPressure(PressureToSetForNextTic);
    }

    public bool ShouldMaintainPeakPressure()
    {
        return State == StateEnum.MaintainingPeakPressure;
    }

    public void MaintainPeakPressure()
    {
        if (!CanAddPressure()) return;
        float PressureOfHordeToSpawn = Mathf.Max(300, CurrentState.MaxPressure - CurrentPressure);

        foreach (Team team in Teams)
        {
            List<EnemyParent> HordeToSpawn = CalculateHordeToSpawn(PressureOfHordeToSpawn);
            if (HordeToSpawn == null || HordeToSpawn.Count == 0) return;
            SpawnHorde(HordeToSpawn, CohesiveStrength, SeperationStrength, SeperationRadius, CalculatePositionToSpawnNormal(team), team);
        }
    }

    public bool ShouldLetThePressureGoDownToMinimal()
    {
        return State == StateEnum.ReducingPressureToMinimal;
    }

    public void LetThePressureGoDownToMinimal()
    {
        if (!CanAddPressure()) { SetReductionPressureForNextTic(); return; }

        float PressureDeficit = CurrentState.MaxPressure - CurrentPressure;
        if (PressureDeficit != 300f) PressureDeficit = Mathf.Max(300, PressureDeficit);

        foreach (Team team in Teams)
        {
            List<EnemyParent> HordeToSpawn = CalculateHordeToSpawn(PressureDeficit);
            if (HordeToSpawn == null || HordeToSpawn.Count == 0) return;
            SpawnHorde(HordeToSpawn, CohesiveStrength, SeperationStrength, SeperationRadius, CalculatePositionToSpawnNormal(team), team);
        }

        SetReductionPressureForNextTic();
    }

    void SetReductionPressureForNextTic()
    {
        float PressureToSetForNextTic = Mathf.Max(PeakPressure * MinimalPressureMultiplier, CurrentState.MaxPressure - (PeakPressure - PeakPressure * (1 - MinimalPressureMultiplier)) * IntervalBetweenDecisions / CurrentState.Duration);
        CurrentState.SetMaxPressure(PressureToSetForNextTic);
    }

    public bool ShouldMaintainMinimalPressure()
    {
        return State == StateEnum.MaintainingMinimalPressure;
    }

    public void MaintainMinimalPressure()
    {
        if (!CanAddPressure()) return;
        float PressureOfHordeToSpawn = Mathf.Max(300, CurrentState.MaxPressure - CurrentPressure);

        foreach (Team team in Teams)
        {
            List<EnemyParent> HordeToSpawn = CalculateHordeToSpawn(PressureOfHordeToSpawn);
            if (HordeToSpawn == null || HordeToSpawn.Count == 0) return;
            SpawnHorde(HordeToSpawn, CohesiveStrength, SeperationStrength, SeperationRadius, CalculatePositionToSpawnNormal(team), team);
        }
    }

    public void CheckForSplitTeams(float distanceThreshold)
    {
        List<Team> newTeams = new List<Team>();

        foreach (Team team in Teams.ToList())
        {
            if (team == null || team.GetPlayers() == null || team.GetPlayers().Count == 0) continue;

            Vector3 teamMidpoint = team.GetMidpoint();
            List<GameObject> playersToRemove = new List<GameObject>();

            foreach (GameObject player in team.GetPlayers())
            {
                if (player == null) continue;
                if (Vector3.Distance(player.transform.position, teamMidpoint) > distanceThreshold)
                    playersToRemove.Add(player);
            }

            foreach (GameObject player in playersToRemove)
            {
                team.RemovePlayer(player);
                newTeams.Add(new Team(new List<GameObject>() { player }));
                Debug.Log(player.name + " is far from team, so made a new team.");
            }
        }

        if (newTeams.Count > 0)
            Teams.AddRange(newTeams);
    }

    public void CheckForTeamMerges(float mergeThreshold)
    {
        List<Team> mergedTeams = new List<Team>();

        for (int i = 0; i < Teams.Count; i++)
        {
            Team teamA = Teams[i];
            if (teamA == null) continue;

            for (int j = i + 1; j < Teams.Count; j++)
            {
                Team teamB = Teams[j];
                if (teamB == null || mergedTeams.Contains(teamA) || mergedTeams.Contains(teamB)) continue;

                if (Vector3.Distance(teamA.GetMidpoint(), teamB.GetMidpoint()) <= mergeThreshold)
                {
                    List<GameObject> mergedPlayers = new List<GameObject>();
                    mergedPlayers.AddRange(teamA.GetPlayers());
                    mergedPlayers.AddRange(teamB.GetPlayers());
                    Teams.Add(new Team(mergedPlayers));
                    mergedTeams.Add(teamA);
                    mergedTeams.Add(teamB);
                    Debug.Log($"Merged two teams.");
                    break;
                }
            }
        }

        foreach (Team t in mergedTeams)
            Teams.Remove(t);
    }

    private void UpdateTeamsCurrentRoom()
    {
        if (Teams == null || HellModeInfo.Instance.pathFinder.tileManager == null) return;

        foreach (Team team in Teams)
        {
            List<Room> roomsIn = HellModeInfo.Instance.pathFinder.tileManager.GetRoomsTeamIsIn(team.GetPlayers());
            team.CurrentRoom = roomsIn.Count > 0 ? roomsIn[0] : null;
        }
    }

    float GetDifficultyMultiplier()
    {
        WaveIndicatorText = GameObject.FindWithTag("GrabText").GetComponent<TMP_Text>();
        switch (difficulty)
        {
            case Difficulty.Easy: return 1f;
            case Difficulty.Normal: return 2f;
            case Difficulty.Hard: return 3f;
            case Difficulty.NightMare: return 4f;
            default: return 1f;
        }
    }

    public void ResetDirector()
    {
        Debug.Log("<color=yellow>Director: Resetting System for New Scene</color>");
        spawning = false;

        if (Hordes != null)
        {
            for (int i = Hordes.Count - 1; i >= 0; i--)
            {
                Horde h = Hordes[i];
                if (h != null && h.enemies != null)
                {
                    foreach (var enemy in h.enemies)
                    {
                        if (enemy != null)
                        {
                            enemy.gameObject.SetActive(false);
                            if (!AllInActiveEnemies.Contains(enemy))
                                AllInActiveEnemies.Add(enemy);
                        }
                    }
                }
            }
            Hordes.Clear();
        }

        // Rebuild AllInActiveEnemies from all enemy type arrays
        AllInActiveEnemies.Clear();
        AllInActiveEnemies.AddRange(EnemiesType1);
        AllInActiveEnemies.AddRange(EnemiesType2);
        AllInActiveEnemies.AddRange(EnemiesType3);
        AllInActiveEnemies.AddRange(EnemiesType4);
        AllInActiveEnemies.AddRange(EnemiesType5);
        AllInActiveEnemies.AddRange(EnemiesType6);
        AllInActiveEnemies.AddRange(EnemiesType7);

        // Deactivate and reset all enemies in the pool
        foreach (EnemyParent enemy in AllInActiveEnemies)
        {
            if (enemy != null)
            {
                enemy.gameObject.SetActive(false);
                if (enemy.TryGetComponent<HealthSystem>(out HealthSystem health))
                {
                    health.Heal(999);
                    health.ResetIsDead();
                }
                if (enemy.TryGetComponent<Collider2D>(out Collider2D col))
                    col.enabled = true;
            }
        }

        Hordes = new List<Horde>();
        Teams = new List<Team>();
        Teams.Clear();

        GameObject[] foundplayers = GameObject.FindGameObjectsWithTag("Player");
        List<GameObject> playersInTeamA = new List<GameObject>();
        foreach (GameObject player in foundplayers)
            playersInTeamA.Add(player);

        if (playersInTeamA.Count > 0)
            Teams.Add(new Team(playersInTeamA));
        else
            Debug.LogWarning("Director Reset: No Players found in new scene!");

        HandleSafeZoneLogic();
        CurrentState = DefaultState;
        if (CurrentState != null)
        {
            CurrentState.ResetMaxPressure();
            State = ChangeStateEnumAccordingToCurrent(CurrentState.Name);
        }

        CurrentPressure = 0f;
        PeakPressure = PeakPressure * GetDifficultyMultiplier();
        DecisionCooldownTimer = 0f;
        PressureStateCooldownTimer = 0f;
        TotalTime = 0f;
        KillingsofCurrentState = 0;
        archdemonAlive = false;
        IsInSafeMode = false;
        WaveCount = 0;
        spawning = true;
        StartCoroutine(PauseWaves());
    }
}