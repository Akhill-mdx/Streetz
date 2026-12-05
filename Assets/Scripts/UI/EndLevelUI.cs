using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class EndLevelUI : MonoBehaviour
{
       public void NextLevelButton()
       {
        //load the game when button is pressed
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
       }

    public void MainMenuButton()
    {
        //load the game when button is pressed
        SceneManager.LoadScene(0);
    }

    public void QuitGameButton()
    {
        //quit the game when button is pressed
        Application.Quit();
    }
}


