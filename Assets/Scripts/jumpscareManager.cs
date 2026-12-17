using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class jumpscareManager : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource doorBreaking;
    [SerializeField] private AudioSource screaming;
    [SerializeField] private AudioSource monster;

    [Header("Screen")]
    [SerializeField] private GameObject jumpscareScreen;

    public void BreakIn()
    {
        doorBreaking.Play();
        screaming.Play();
        monster.Play();
        jumpscareScreen.SetActive(true);

        StartCoroutine(LoadStartScreenAfterDelay());
    }

    private IEnumerator LoadStartScreenAfterDelay()
    {
        yield return new WaitForSeconds(14f);
        SceneManager.LoadScene("startScreen");
    }
}
