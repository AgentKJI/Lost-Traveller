using UnityEngine;

public class ScoreSystem : MonoBehaviour
{
    public int testingScore = 50;
    public int m_score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AddScore()
    {
        //m_score += scoreToAdd;
        m_score += testingScore;
    }
}
