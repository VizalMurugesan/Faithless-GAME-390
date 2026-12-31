using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using FMODUnity;
public class CopAttack : AttackBase
{
    [Header("Shooting Settings")]
    public float damage = 20f;
    [SerializeField] private float shootRange = 15f;
    public float fireRate = 0.7f;
    
    [Header("Ammo Settings")]
    [SerializeField] private int maxAmmo = 9;
    [SerializeField] private float reloadTime = 2f;
    [SerializeField] EventReference reloadSFX;
    float currentReloadTime = 0f;

    [Header("Knockback Settings")]
    [SerializeField] private float knockbackForce = 1f;
    [SerializeField] private float knockbackDuration = 0.2f;
    
    [Header("Bullet VFX")]
    [SerializeField] private bool showBulletTrail = true;
    [SerializeField] private Color bulletColor = Color.yellow;
    [SerializeField] private float bulletWidth = 0.05f;
    [SerializeField] private float bulletDisplayTime = 0.1f;
    //Used for visuals only
    [SerializeField] private float bulletTrailLength = 3f;
    
    [Header("References")]
    [SerializeField] private Transform shootPoint;
    
    private bool canShoot = true;
    private bool isReloading = false;
    private int currentAmmo;
    private LineRenderer bulletLine;
    [SerializeField] TMP_Text ammoDisplayText;
    [SerializeField] GameObject reloadPromptText;
    [SerializeField] Image reloadGraphic;
    [SerializeField] GameObject bulletImage;

    protected override void Awake()
    {
        base.Awake();
        currentAmmo = maxAmmo;
        
        //Create a shooting point
        if (shootPoint == null)
        {
            GameObject shootPointObj = new GameObject("ShootPoint");
            shootPoint = shootPointObj.transform;
            shootPoint.parent = transform;
            shootPoint.localPosition = new Vector3(0, 0, 0);
        }
        
        //Bullet temporary VFX
        if (showBulletTrail)
        {
            GameObject vfxObj = new GameObject("BulletTrail");
            vfxObj.transform.SetParent(transform);
            bulletLine = vfxObj.AddComponent<LineRenderer>();
            bulletLine.useWorldSpace = true;
            bulletLine.material = new Material(Shader.Find("Sprites/Default"));
            bulletLine.startWidth = bulletWidth;
            bulletLine.endWidth = bulletWidth;
            bulletLine.startColor = bulletColor;
            bulletLine.endColor = bulletColor;
            bulletLine.sortingOrder = 1000;
            bulletLine.enabled = false;
        }

        ammoDisplayText.text = $"{currentAmmo}/{maxAmmo}";
    }
    
    protected override void Update()
    {
        base.Update();
    }

    private void FixedUpdate()
    {
       if(isReloading)
       {
            reloadGraphic.fillAmount -= 1 / currentReloadTime * Time.fixedDeltaTime;
       }
       else
       {
            currentReloadTime = reloadTime;
            reloadGraphic.fillAmount = 1;
       }
    }

    //Call input manager to attack
    public override void Attack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        if (canShoot && !isReloading && currentAmmo > 0)
        {
            PlayAtttackSFX();
            if (anim != null)
                anim.TriggerAttacking();
            Shoot();
            ammoDisplayText.text = $"{currentAmmo}/{maxAmmo}";
        }
        else if (currentAmmo == 0)
        {
            reloadPromptText.SetActive(true);
            Debug.Log("Out of ammo! Press R to reload.");
        }
        else if (isReloading)
        {
            Debug.Log("Reloading...");
        }
    }
    
    //Call input manager to reload
    public void Reload(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        if (!isReloading && currentAmmo < maxAmmo)
        {
            SFXManager.PlaySingleSFX(reloadSFX, "CopReload");
            StartCoroutine(ReloadCoroutine());
        }
        else if (currentAmmo == maxAmmo)
        {
            Debug.Log("Already at full ammo!");
        }
    }
    
    private void Shoot()
    {
        canShoot = false;
        currentAmmo--;
        
        //Trigger attack performed event for artifacts
        TriggerAttackPerformed();
        
        Debug.Log($"Shot fired! Ammo: {currentAmmo}/{maxAmmo}");
        
        //Apply damage and range multipliers from items
        float currentDamage = ApplyDamageMultiplier(damage);
        float currentRange = ApplyRangeMultiplier(shootRange);
        
        //Shot direction
        Vector2 shootDirection = lastMoveDirection.normalized;
        Vector2 shootOrigin = shootPoint.position;
        
        RaycastHit2D hit = Physics2D.Raycast(shootOrigin, shootDirection, currentRange, enemyLayer);
        
        Vector2 hitPoint;
        
        if (hit.collider != null)
        {
            hitPoint = hit.point;
            
            //Deal damage
            HealthSystem enemyHealth = hit.collider.GetComponent<HealthSystem>();
            if (enemyHealth != null && !enemyHealth.IsDead)
            {
                enemyHealth.TakeDamage(currentDamage, gameObject);
                Debug.Log($"Cop shot {hit.collider.name} for {currentDamage} damage!");
                
                //Trigger on-hit event for artifacts
                TriggerEnemyHit(hit.collider.gameObject);
                
                //Apply knockback and hit flash
                EnemyBase enemyBase = hit.collider.GetComponent<EnemyBase>();
                if (enemyBase != null)
                {
                    float currentKnockbackForce = ApplyKnockbackMultiplier(knockbackForce);
                    enemyBase.ApplyKnockback(shootDirection, currentKnockbackForce, knockbackDuration);
                    enemyBase.TriggerHitFlash();
                }
            }
        }
        else
        {
            hitPoint = shootOrigin + shootDirection * bulletTrailLength;
        }
        
        //Show temporary VFX
        if (showBulletTrail && bulletLine != null)
        {
            StartCoroutine(ShowBulletTrail(shootOrigin, hitPoint));
        }
        
        //Fire rate
        StartCoroutine(FireRateCooldown());
    }
    

    //VFX
    private IEnumerator ShowBulletTrail(Vector2 start, Vector2 end)
    {
        bulletLine.positionCount = 2;
        bulletLine.SetPosition(0, start);
        bulletLine.SetPosition(1, end);
        bulletLine.enabled = true;
        
        yield return new WaitForSeconds(bulletDisplayTime);
        
        bulletLine.enabled = false;
    }
    

    //Fire rate
    private IEnumerator FireRateCooldown()
    {
        //Apply attack speed multiplier (faster attack speed = shorter fire rate)
        float currentFireRate = ApplyAttackSpeedMultiplier(fireRate);
        yield return new WaitForSeconds(currentFireRate);
        canShoot = true;
    }
    

    //Reload time
    private IEnumerator ReloadCoroutine()
    {
        bulletImage.SetActive(false);
        reloadGraphic.gameObject.SetActive(true);
        reloadPromptText.SetActive(false);
        isReloading = true;
        
        //Apply attack speed multiplier to reload time (faster attack speed = faster reload)
        float currentReloadTime = ApplyAttackSpeedMultiplier(reloadTime);
        Debug.Log($"Reloading... ({currentReloadTime}s)");
        ammoDisplayText.text = $"--/{maxAmmo}";

        yield return new WaitForSeconds(currentReloadTime);
        
        currentAmmo = maxAmmo;
        isReloading = false;
        ammoDisplayText.text = $"{currentAmmo}/{maxAmmo}";
        Debug.Log($"Reload complete! Ammo: {currentAmmo}/{maxAmmo}");
        reloadGraphic.gameObject.SetActive(false);
        bulletImage.SetActive(true);
    }
    
    //Editor Debug
    void OnDrawGizmosSelected()
    {
        if (!showDebugGizmos || shootPoint == null) return;
        
        //Show current range with multipliers applied
        float currentRange = ApplyRangeMultiplier(shootRange);
        
        Gizmos.color = Color.red;
        Vector3 shootDirection = new Vector3(lastMoveDirection.x, lastMoveDirection.y, 0);
        Gizmos.DrawLine(shootPoint.position, shootPoint.position + shootDirection * currentRange);
        
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(shootPoint.position + shootDirection * currentRange, 0.2f);
    }
}
