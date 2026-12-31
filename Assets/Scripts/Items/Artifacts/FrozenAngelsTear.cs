using UnityEngine;

public class FrozenAngelsTear : ArtifactBase
{
    public float healthMultiplier = 4f;
    private HealthSystem playerHealth;
    private bool hasBeenUsed = false;

    protected override void ApplyEffect(GameObject player)
    {
        playerHealth = player.GetComponent<HealthSystem>();
        playerHealth.SetMaxHealth(playerHealth.maxHealth * 4f, true);
        AttackBase playerAttack = player.GetComponent<AttackBase>();
        playerAttack.AddDamageMultiplier(healthMultiplier);
    }

    protected override void RemoveEffect(GameObject player)
    {
        throw new System.NotImplementedException();
    }

    private bool OnDamageIntercepted(float damageAmount)
    {
        if (hasBeenUsed) return false;
        if (playerHealth == null) return false;

        RemoveFromInventory();

        return false;
    }
    private void RemoveFromInventory()
    {
        if (currentPlayer == null) return;

        GameObject playerToRemoveFrom = currentPlayer;
        InventoryManager inventoryManager = playerToRemoveFrom.GetComponentInChildren<InventoryManager>();

        isActive = false;
        currentPlayer = null;
        playerHealth = null;

        if (inventoryManager != null)
        {
            foreach (ItemSlot slot in inventoryManager.GeneralItemSlots)
            {
                if (slot.IsFull && slot.item == this)
                {
                    slot.DiscardItemInSlot();
                    slot.ResetSlot();
                    inventoryManager.GeneralCount--;

                    Debug.Log($"[Chronovisor] Removed from {playerToRemoveFrom.name}'s inventory.");
                    break;
                }
            }
        }

        hasBeenUsed = false;

        Destroy(this.gameObject);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (playerHealth != null)
        {
            playerHealth.UnregisterDamageInterceptor(OnDamageIntercepted);
        }
    }
}
