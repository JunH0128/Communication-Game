using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TransmitterRepair : MonoBehaviour
{
    [SerializeField] private int scrapRequired = 10;

    [Header("UI Elements")]
    [SerializeField] private TMP_Text scrapText;
    [SerializeField] private AudioSource signalReceived;
    [SerializeField] private GameOverScreen winScreen;

    private int currentScrap = 0;
    private bool repairCompleted;

    public void addScrap(int amount)
    {
        if (repairCompleted)
        {
            return;
        }

        currentScrap += amount;

        if (currentScrap > scrapRequired)
        {
            currentScrap = scrapRequired;
        }

        UpdateCounter();

        Debug.Log("Current scrap: " + currentScrap + "/" + scrapRequired);

        if (currentScrap >= scrapRequired)
        {
            RepairComplete();
        }
    }

    private void RepairComplete()
    {
        repairCompleted = true;
        scrapText.text = "TRANSMITTER ONLINE";

        if (signalReceived != null)
        {
            signalReceived.Play();
        }
        Debug.Log("Transmitter repaired");

        if (winScreen != null)
        {
            winScreen.Show();
        }
        else
        {
            StartCoroutine(LoadStartScreenAfterDelay());
        }
    }

    private IEnumerator LoadStartScreenAfterDelay()
    {
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene("startScreen");
    }

    private void UpdateCounter()
    {
        if (scrapText != null)
        {
            scrapText.text = currentScrap + "/" + scrapRequired;
        }
    }
}
