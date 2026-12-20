using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    public ScoreSystem scoreSystem;
    public TMPro.TextMeshProUGUI m_uiLabel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        m_uiLabel.text = "Score: " + scoreSystem.m_score;
    }


}
