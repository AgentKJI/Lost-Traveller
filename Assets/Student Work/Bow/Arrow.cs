using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] private float damage = 0.5f;   
    [SerializeField] private float speed = 10f;      
    [SerializeField] private float lifetime = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision) // Called when the arrow collides with another collider
    {
        // Check if the arrow hit an enemy
        SimplyNavMeshFollow enemy = collision.GetComponentInParent<SimplyNavMeshFollow>();
        if (enemy != null && collision.CompareTag("EnemyHitbox'"))
        {
            enemy.attackEnemy(damage);
            Destroy(gameObject);

        }

    }
}
