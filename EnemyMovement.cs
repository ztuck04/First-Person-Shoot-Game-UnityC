using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("References")]
    public Transform player;                 // player reference
   

    [Header("Layers")]
    public LayerMask player_layer;
    public LayerMask obstacles; // walls 

    [Header("Patrolling")]
    [HideInInspector] public Transform[] patrolPoints; // given in spawner at runtime
    private int currentPointIndex = 0;
    private Vector3 targetPatrolPosition;
    public float patrolSpeed = 2f;           // movement speed
    //public float patrolOffsetRange = 2f;     // small randomization around points

    [Header("States")]
    public float sightRange = 8f;
    public float attackRange = 3f;
    bool playerInSightRange, playerInAttackRange;
    
    [Header("Attack")]
    public GameObject attackPrefab;
    public float timeBetweenAttacks = 3f;
    bool alreadyAttacked;
    public float chaseSpeed = 5f;

    private Rigidbody rb;
    //[HideInInspector] public Vector3 spawnPosition;


    private EnemyHealth enemyHealth;
    private Spawner spawner; // assigned in spawner
    [HideInInspector] public bool patrolSetup = false; 

    private void Awake()
    {

        
        player = GameObject.Find("Player").transform;

        if (player != null)
        {
            player = player.transform;

        }
           
        else
            Debug.LogWarning($"{name} cannot find Player in scene!");


        enemyHealth = GetComponentInChildren<EnemyHealth>(); // to check if dead
                                                             //spawnPosition = transform.position; // Remember where this enemy started don't need this anymore 

        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation; // prevent tipping over
        enemyHealth = GetComponentInChildren<EnemyHealth>();

    }

    private void Update()
    {
        if (!patrolSetup || patrolPoints == null || patrolPoints.Length == 0) return;


        if (enemyHealth.isDead) return;  // stop all behavior if dead


        // Detect player
        DetectPlayer(); // should run no matter what state the enemy is in

        

        // Decide behavior
        if (playerInAttackRange && playerInSightRange) AttackPlayer();
        else if (playerInSightRange) ChasePlayer();
        else Patrol();
    }

    private void DetectPlayer()
    {
        playerInAttackRange = Vector3.Distance(transform.position, player.position) <= attackRange;

        // direction from enemy to player
        Vector3 direction = (player.position - transform.position).normalized;

        // cast a ray toward the player to see if there are obstacles in the way, the ray will only consider objects on the player layer or obstacle layer   
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, sightRange, player_layer | obstacles))
        {
            // If the ray hits the player first, the enemy can see the player (no walls in the way)
            if (hit.collider.CompareTag("Player"))
                playerInSightRange = true;// the ray hit the player
            else
                playerInSightRange = false;// the ray hit a wall
        }
        else // didn't hit anything within sight range
        {
            playerInSightRange = false;
        }
    }

    private void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        Transform targetPoint = patrolPoints[currentPointIndex];

        // move toward the point
        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, patrolSpeed * Time.deltaTime);

        // rotate to face the point (snapped to 90° increments)
        Vector3 direction = (targetPoint.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, 5f * Time.deltaTime);
        }

        // check if reached 
        if (Vector3.Distance(transform.position, targetPoint.position) < 0.2f)
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
    }



    private void ChasePlayer()
    {
        // move directly toward the player
        float step = patrolSpeed * chaseSpeed * Time.deltaTime; // slightly faster than patrol
        transform.position = Vector3.MoveTowards(transform.position, player.position, step);

        // rotate to face player
        Vector3 direction = (player.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, 5f * Time.deltaTime);
        }
    }

    // ---------- Attack ----------
    private void AttackPlayer()
    {
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            FireProjectile();
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks); // reset attack after delay
        }
    }

    private void FireProjectile()
    {
        Vector3 spawnPos = transform.position + transform.forward * 2f;

        GameObject proj = Instantiate(attackPrefab, spawnPos, Quaternion.identity);
        Rigidbody rb = proj.GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
        rb.AddForce(transform.up * 8f, ForceMode.Impulse);
        Destroy(proj, 2f);
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    
    private void OnDrawGizmosSelected()
    {
        // Sight range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);

        // Attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // Target patrol point
        if (targetPatrolPosition != Vector3.zero)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(targetPatrolPosition, 0.3f);
            Gizmos.DrawLine(transform.position, targetPatrolPosition);
        }
    }
}
