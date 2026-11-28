using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void ToGame()
    {
        SceneManager.LoadScene("Game");
    }
}
