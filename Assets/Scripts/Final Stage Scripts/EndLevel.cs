using UnityEngine;
using UnityEngine.SceneManagement;  

public class EndLevel : MonoBehaviour
{
    public GameObject End;
    public GameObject EndPointTrigger;
    public BasketballController basketballController;

    private void OnTriggerEnter(Collider other)
    {
        if (other == basketballController.Ball)
        {

            Debug.Log("Basketball entered the trigger zone.");
        }

        if (other.CompareTag("Player"))
        {

            Debug.Log("Player entered the trigger zone.");
        }

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        int totalScenes = SceneManager.sceneCountInBuildSettings;

        Debug.Log($"Current index: {currentIndex}, next: {nextIndex}, total scenes in build: {totalScenes}");

        if (nextIndex < totalScenes)
        {
            SceneManager.LoadScene(nextIndex);
        }
    }
}
