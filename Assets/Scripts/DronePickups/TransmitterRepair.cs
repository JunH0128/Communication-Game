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
        Debug.Log("Transmitter repaired");

        StartCoroutine(LoadStartScreenAfterDelay());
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
