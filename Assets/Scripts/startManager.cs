using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class startManager : MonoBehaviour
{
    public void onStart()
    {
        SceneManager.LoadScene("Main");
    }

    public void onExit()
    {
        Application.Quit();
    }
}
