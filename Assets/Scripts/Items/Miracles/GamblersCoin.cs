using System.Collections;
using UnityEngine;

public class GamblersCoin : MiracleBase
{
    public int soulTokens;
    bool rolling;
    AttackBase playerAttack;
    HealthSystem healthSystem;
    PlayerMovement playerMovement;

    int lastModifiedStat = -1;
    float lastIncreasePercent;
    float lastHealthPercentageChange;
    float lastWalkSpeedChange;
    float lastSprintSpeedChange;

    protected override void Awake()
    {
        base.Awake();

        if (string.IsNullOrEmpty(miracleName))
        {
            miracleName = "Gambler's Coin";
        }

        if (string.IsNullOrEmpty(description))
        {
            description = "Kill lost souls and absorb their power. Will the dice yield a blessing or a curse?";
        }

        cooldownTime = 30f;
    }

    public override void Activate(GameObject player)
    {
        if (!CanActivate())
        {
            Debug.Log($"Cannot activate {miracleName}: {GetBlockReason()}");
            return;
        }

        if(soulTokens == 0)
        {
            return;
        }

        StartCoroutine(RollDelay());
    }

    IEnumerator RollDelay()
    {
        rolling = true;
        yield return new WaitForSeconds(1);
        ResetStat();
        int randStat = Random.Range(0, 8);
        lastModifiedStat = randStat;
        float increacePercent = soulTokens / 100;
        lastIncreasePercent = increacePercent;

        //STATS
        float currentHP = 0;
        float currentWalkSpeed = 0;
        float currentSprintSpeed = 0;

        switch (randStat)
        {
            case 0:
                // +DMG
                playerAttack.AddDamageMultiplier(increacePercent);
                break;
            case 1:
                // +HP
                currentHP = healthSystem.maxHealth;
                lastHealthPercentageChange = currentHP * increacePercent;
                healthSystem.SetMaxHealth(currentHP + (currentHP * increacePercent));
                break;
            case 2:
                // +SPD
                currentWalkSpeed = playerMovement.walkSpeed;
                lastWalkSpeedChange = currentWalkSpeed * increacePercent;
                playerMovement.walkSpeed = currentWalkSpeed + (currentWalkSpeed * increacePercent);
                currentSprintSpeed = playerMovement.sprintSpeed;
                lastSprintSpeedChange = currentSprintSpeed * increacePercent;
                playerMovement.sprintSpeed = currentSprintSpeed + (currentSprintSpeed * increacePercent);
                break;
            case 3:
                // +ATK SPD
                playerAttack.AddAttackSpeedMultiplier(increacePercent);
                break;
            case 4:
                // -DMG
                playerAttack.AddDamageMultiplier(-increacePercent);
                break;
            case 5:
                // -HP
                currentHP = healthSystem.maxHealth;
                lastHealthPercentageChange = currentHP * increacePercent;
                healthSystem.SetMaxHealth(currentHP - (currentHP * -increacePercent));
                break;
            case 6:
                // -SPD
                currentWalkSpeed = playerMovement.walkSpeed;
                lastWalkSpeedChange= currentWalkSpeed * increacePercent;
                playerMovement.walkSpeed = currentWalkSpeed - (currentWalkSpeed * increacePercent);
                currentSprintSpeed = playerMovement.sprintSpeed;
                lastSprintSpeedChange= currentSprintSpeed * increacePercent;
                playerMovement.sprintSpeed = currentSprintSpeed - (currentSprintSpeed * increacePercent);
                break;
            case 7:
                // -ATK SPD
                playerAttack.AddAttackSpeedMultiplier(-increacePercent);
                break;
        }

        soulTokens = 0;
        rolling = false;
    }

    void ResetStat()
    {
        float currentHP;
        float currentWalkSpeed;
        float currentSprintSpeed;

        if(lastModifiedStat < 0)
        {
            return;
        }

        switch (lastModifiedStat)
        {
            case 0:
                // +DMG
                playerAttack.AddDamageMultiplier(-lastIncreasePercent);
                break;
            case 1:
                // +HP
                currentHP = healthSystem.maxHealth;
                healthSystem.SetMaxHealth(currentHP - lastHealthPercentageChange);
                break;
            case 2:
                // +SPD
                currentWalkSpeed = playerMovement.walkSpeed;
                playerMovement.walkSpeed = currentWalkSpeed - lastWalkSpeedChange;
                currentSprintSpeed = playerMovement.sprintSpeed;
                playerMovement.sprintSpeed = currentSprintSpeed - lastSprintSpeedChange; 
                break;
            case 3:
                // +ATK SPD
                playerAttack.AddAttackSpeedMultiplier(-lastIncreasePercent);
                break;
            case 4:
                // -DMG
                playerAttack.AddDamageMultiplier(lastIncreasePercent);
                break;
            case 5:
                // -HP
                currentHP = healthSystem.maxHealth;
                healthSystem.SetMaxHealth(currentHP + lastHealthPercentageChange);
                break;
            case 6:
                // -SPD
                currentWalkSpeed = playerMovement.walkSpeed;
                playerMovement.walkSpeed = currentWalkSpeed + lastWalkSpeedChange;
                currentSprintSpeed = playerMovement.sprintSpeed;
                playerMovement.sprintSpeed = currentSprintSpeed + lastSprintSpeedChange;
                break;
            case 7:
                // -ATK SPD
                playerAttack.AddAttackSpeedMultiplier(lastIncreasePercent);
                break;
        }
    }

    protected override void ApplyEffect(GameObject player)
    {
        playerAttack = player.GetComponent<AttackBase>();
        playerHealth = player.GetComponent<HealthSystem>();
        playerMovement = player.GetComponent<PlayerMovement>();
    }

    void OnEnemyKill(GameObject enemy)
    {
        soulTokens++;
    }

    public override bool CanActivate()
    {
        if(!base.CanActivate()) return false;
        if(rolling) return false;

        return true;
    }
}
