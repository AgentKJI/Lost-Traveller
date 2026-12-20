using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.Animations;

public class EnemyController : MonoBehaviour
{
    public Transform m_Player;
    public float m_speed;
    public float m_stoppingDistance;
    bool m_PlayerInSight; 

    enum enemyState
    {
        Idle,
        Chasing,
        Attacking
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Player = FindObjectOfType<TopDownCharacterController>().transform;
        enemyState enemyState = enemyState.Idle;
    }

    // Update is called once per frame
    void Update()
    {
        if (m_PlayerInSight && Vector2.Distance(transform.position, m_Player.position) >= m_stoppingDistance)
        {
            enemyState enemyState = enemyState.Chasing;
            transform.position = Vector2.MoveTowards(transform.position, m_Player.position, m_speed * Time.deltaTime);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision) //when the player enters the trigger area, the enemy will start chasing the player
    {
        m_PlayerInSight = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        m_PlayerInSight = false;
        enemyState enemyState = enemyState.Idle;


    }
}
