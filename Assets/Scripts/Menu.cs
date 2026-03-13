using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif
public class Menu : MonoBehaviour
{
    public GameObject menuPanel;   
    public GameObject instructionsPanel;
    public GameObject gameWorld;
    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }
    public void ShowInstructions()
    {
        menuPanel.SetActive(false);
        instructionsPanel.SetActive(true);
    }
    public void Back()
    {
        instructionsPanel.SetActive(false);
        menuPanel.SetActive(true);
    }
    public void Exit()
    {
        Application.Quit();
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }
}