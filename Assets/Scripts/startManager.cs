using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class startManager : MonoBehaviour
{
    // Free the cursor
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void onStart()
    {
        SceneManager.LoadScene("Main");
    }

    public void onExit()
    {
        Application.Quit();
    }
}
