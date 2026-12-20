using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class getSeed : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static int SeedValue;
    [SerializeField] private TMP_InputField playerInputSeed;

    private void Start()
    {
        playerInputSeed.contentType = TMP_InputField.ContentType.IntegerNumber;     // Sets the content type of the input field to accept only integer numbers
        playerInputSeed.ForceLabelUpdate();     
    }

    private void Update()
    {

    }
    public void SaveSeed() // Saves the seed value from the input field, if the input is not a valid integer, it generates a random seed value
    {
        if (int.TryParse(playerInputSeed.text, out int seed))
        {
            SeedValue = seed;
        }
        else
        {
            SeedValue = Random.Range(0,100000);
        }



    }


}
