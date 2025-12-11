/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
} */

using UnityEngine;
using UnityEngine.SceneManagement; // Required for scene management

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject restartMenuUI; // Drag your restart menu panel/canvas group here

    void Start()
    {
        // Ensure the restart menu is hidden at the start of the game
        if (restartMenuUI != null)
        {
            restartMenuUI.SetActive(false);
        }
    }

    // This is the method called by PlayerController when a player dies
    public void ShowRestartMenu()
    {
        if (restartMenuUI != null)
        {
            // Show the menu
            restartMenuUI.SetActive(true);
        }
    }

    // You can hook this method up to a "Restart" button in your UI
    public void RestartGame()
    {
        // Reloads the currently active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void QuitGame()
    {
        // This works in a built game, but not in the editor.
        Application.Quit();
        // To see it work in the editor, you can add this line:
        // Debug.Log("Quit button pressed!");
    }
}