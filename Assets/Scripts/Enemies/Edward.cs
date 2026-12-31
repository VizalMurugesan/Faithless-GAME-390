using System.Collections;
using UnityEngine;

public class Edward : EnemyBase
{
    [SerializeField] private ArchdemonAnim anim;

    [Header("Rifle Stats")]
    [SerializeField] private float rifleRange = 20f;
    [SerializeField] GameObject rifleBulletPrefab;
    bool firing;

    [Header("Traps")]
    [SerializeField] private GameObject[] trapPrefabs;
    bool trapping;

    [Header("Movement Stats")]
    [SerializeField] private float speed = 4f;

    private GameObject player;

    public void Start()
    {
        rank = "Archdemon";
        maxAttackCooldown = 1f;
        attackCooldown = maxAttackCooldown;
    }

    protected override void Awake()
    {
        base.Awake();
    }

    public override void TakeDecision()
    {
        if (!CanAct()) return;

        if (isAggroed)
        {
            Aggro();
        }
        else
        {
            Idle();
        }
    }

    private void Idle()
    {

    }

    private void Aggro()
    {
        MoveTowardPlayer();

        if (targetPlayer != null && Vector2.Distance(transform.position, targetPlayer.transform.position) < rifleRange)
        {
            if (!trapping)
                StartCoroutine(PlaceTrap());        
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            if (moveCoroutine != null) { StopCoroutine(moveCoroutine); moveCoroutine = null; }
            if (!firing)
                StartCoroutine(FireRifle());
        }
    }

    IEnumerator FireRifle()
    {
        PlayAttackSFX();
        if (anim != null) anim.TriggerAttack(0);
        firing = true;
        yield return new WaitForSeconds(2);
        var bullet = Instantiate(rifleBulletPrefab, transform.position, Quaternion.LookRotation(targetPlayer.transform.position - transform.position));
        bullet.GetComponent<EdwardProjectile>().Initialize((targetPlayer.transform.position - transform.position).normalized);
        firing = false;
    }

    IEnumerator PlaceTrap()
    {
        trapping = true;
        yield return new WaitForSeconds(1f);
        int trapIndex = Random.Range(0, trapPrefabs.Length);
        Instantiate(trapPrefabs[trapIndex], transform.position, Quaternion.identity);
        trapping = false;
    }

    private void Attack()
    {
       
    }



    private void OnDrawGizmos()
    {

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rifleRange);

        if (CurrentPath == null || CurrentPath.Count == 0)
            return;

        Gizmos.color = Color.red;

        foreach (Node node in CurrentPath)
        {
            Gizmos.DrawSphere(HellModeInfo.Instance.pathFinder.tileManager.grid.CellToWorld(node.Cell), 0.2f);
        }

        Gizmos.color = Color.yellow;
        for (int i = 0; i < CurrentPath.Count - 1; i++)
        {
            Gizmos.DrawLine(CurrentPath[i].WorldPos, CurrentPath[i + 1].WorldPos);
        }

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(targetPlayer.transform.position, 0.25f);
        Gizmos.color = Color.blue;
    }
}
