using UnityEngine;
using TMPro;

public class RandomDirectionsGenerator : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;

    private string[] directions = { "Arriba", "Abajo", "Derecha", "Izquierda" };
    private string[] generatedDirections = new string[5];

    void Start()
    {
        GenerateDirections();
        DisplayDirections();
    }

    public void GenerateDirections()
    {
        for (int i = 0; i < 5; i++)
        {
            int randomIndex = Random.Range(0, directions.Length);
            generatedDirections[i] = directions[randomIndex];
        }
    }

    public void DisplayDirections()
    {
        string directionsText = "";
        for (int i = 0; i < generatedDirections.Length; i++)
        {
            directionsText += generatedDirections[i] + "\n";
        }
        textDisplay.text = directionsText;
    }

    public void ClearText()
    {
        textDisplay.text = "";
    }
}