using System;
using UnityEngine;

public class movingObstacle : MonoBehaviour
{
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float m_speed = 5;
    [SerializeField] private float randint = 0;
    private int index = 0;
    private Transform m_Target;



    private void Start()
    {
        m_Target = waypoints[index];
  

    }

    private void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, m_Target.position, m_speed * Time.deltaTime);
    }

    private void ChangeTarget()
    {
        if (index < waypoints.Length -1)
        {
            index++;
            m_Target = waypoints[index];
            Debug.Log("next waypoint");
        }
        else
        {
            index = 0;
            m_Target = waypoints[index];
            Debug.Log("reset waypoint");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("MovingObstacleWaypoint"))
        {
            ChangeTarget();
            Debug.Log("changeTarget");
        }
    }
}
