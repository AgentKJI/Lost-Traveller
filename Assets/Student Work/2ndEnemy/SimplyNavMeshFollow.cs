using UnityEngine;
using UnityEngine.AI;

public class SimplyNavMeshFollow : MonoBehaviour
{
    public Transform target;
    [SerializeField] private float enemyHealth = 1f;

    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private bool canFollowing = false;

    [SerializeField] private CircleCollider2D attackRange;
    [SerializeField] private CircleCollider2D followRange;

    [Header("Attack Settings")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackCooldown = 1.5f;
    private float nextAttackTime = 0f;
    private bool playerInAttackRange = false;
    private Health playerHealth;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform;


    }

    void Update()
    {
        if (canFollowing && !playerInAttackRange) // Follow the player if in follow range and not in attack range
        {
            agent.SetDestination(target.position);
        }

        if (playerInAttackRange)       // Attack the player if in attack range
        {
            Cooldown();
        }
    }

    private void Cooldown()
    {
        if (Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    private void Attack()
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            Debug.Log("Enemy attacked player!");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) // Check if the player enters the follow or attack range
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }
        if (followRange.IsTouching(collision))
        {
            canFollowing = true;
            Debug.Log("Player entered follow range");
        }

        if (attackRange.IsTouching(collision))
        {
            agent.isStopped = true;
            playerInAttackRange = true;

            playerHealth = collision.GetComponent<Health>();

            Debug.Log("Player entered attack range");
        }

        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (!followRange.IsTouching(collision))
        {
            canFollowing = false;
            Debug.Log("Exited follow range");
        }

        if (!attackRange.IsTouching(collision))
        {
            agent.isStopped = false;
            playerInAttackRange = false;

            Debug.Log("Exited attack range");
        }
    }
    public void attackEnemy(float damageDealt)
    { 
        enemyHealth = enemyHealth - damageDealt;
        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}

