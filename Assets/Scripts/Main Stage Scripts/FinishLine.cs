using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"FinishLine entered by: '{other.name}' with tag '{other.tag}'");

        if (!other.CompareTag("Basketball"))
        {
            Debug.Log("Not a basketball — ignoring.");
            return;
        }

        Debug.Log("Tag matched — attempting to load next scene");

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        int totalScenes = SceneManager.sceneCountInBuildSettings;

        Debug.Log($"Current index: {currentIndex}, next: {nextIndex}, total scenes in build: {totalScenes}");

        if (nextIndex < totalScenes)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            Debug.LogError($"Cannot load scene: index {nextIndex} is out of range. " +
                           "Add the next scene to File > Build Settings > Scenes In Build.");
        }
    }
}
