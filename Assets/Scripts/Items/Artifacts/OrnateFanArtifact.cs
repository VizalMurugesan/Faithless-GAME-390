using UnityEngine;

public class OrnateFanArtifact : ArtifactBase
{
    [Header("Ornate Fan Settings")]
    [SerializeField] private float knockbackMultiplier = 8f;
    
    protected override void Awake()
    {
        base.Awake();
        
        if (string.IsNullOrEmpty(artifactName))
        {
            artifactName = "Ornate Fan";
        }
        
        if (string.IsNullOrEmpty(artifactDescription))
        {
            artifactDescription = $"Attacks have {knockbackMultiplier}x knockback.";
        }
    }
    
    protected override void ApplyEffect(GameObject player)
    {
        AttackBase attack = player.GetComponent<AttackBase>();
        
        if (attack != null)
        {
            attack.AddKnockbackMultiplier(knockbackMultiplier - 1f);
            Debug.Log($"[Ornate Fan] Applied to {player.name}. Knockback multiplier: {attack.GetKnockbackMultiplier()}x");
        }
        else
        {
            Debug.LogWarning($"[Ornate Fan] Player {player.name} has no AttackBase component!");
        }
    }
    
    protected override void RemoveEffect(GameObject player)
    {
        AttackBase attack = player.GetComponent<AttackBase>();
        
        if (attack != null)
        {
            attack.AddKnockbackMultiplier(-(knockbackMultiplier - 1f));
            Debug.Log($"[Ornate Fan] Removed from {player.name}. Knockback multiplier: {attack.GetKnockbackMultiplier()}x");
        }
        else
        {
            Debug.LogWarning($"[Ornate Fan] Player {player.name} has no AttackBase component!");
        }
    }
    
    public void SetKnockbackMultiplier(float multiplier)
    {
        knockbackMultiplier = Mathf.Max(1f, multiplier);
    }
    
    protected override void OnDestroy()
    {
        base.OnDestroy();
    }
}

