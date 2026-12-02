using UnityEngine;
using TMPro; // Import the TextMeshPro namespace for text rendering

public class BallScoreManager : MonoBehaviour
{
    [Header("UI Reference")]
    public TextMeshProUGUI shotCounterText; // Reference to the TextMeshProUGUI component for displaying the score

    private int shotCount = 0; // Variable to keep track of the number of shots

    private void Start()
    {
        UpdateUI(); // Initialize the UI with the current shot count at the start
    }

    public void AddShot()
    {
        shotCount++; // Increment the shot count by 1
        UpdateUI(); // Update the UI to reflect the new shot count
    }

    public void ResetShots()
    {
        shotCount = 0; // Reset the shot count to 0
        UpdateUI(); // Update the UI to reflect the reset shot count
    }

    private void UpdateUI()
    {
        shotCounterText.text = "Shots: " + shotCount.ToString(); // Update the text of the UI element to show the current shot count
    }
}
