using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string levelSceneName = "SampleScene";

    public void StartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(levelSceneName);
    }

    public void QuitGame()
    {


        Application.Quit(); // Quit the built application
    }
}
