using UnityEngine;

public class ChainedSpirit : ArtifactBase
{
    public float healthIncreasePercent = 2f;
    [SerializeField] GameObject spirit;

    protected override void ApplyEffect(GameObject player)
    {
        HealthSystem hp = player.GetComponent<HealthSystem>();
        float healthIncrease = hp.maxHealth * (healthIncreasePercent / 100f);
        hp.SetMaxHealth(hp.maxHealth + healthIncrease);
        Vector2 spawnPos = player.transform.position + new Vector3(40,40,0);
        GameObject ghost = Instantiate(spirit, spawnPos, Quaternion.identity);
        ghost.GetComponent<ChainedSpiritHuntingGhost>().targetPlayer = player;
    }



    protected override void RemoveEffect(GameObject player)
    {
        throw new System.NotImplementedException();
    }
}
