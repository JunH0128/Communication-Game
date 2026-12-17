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
    [SerializeField] private float screenDelay = 1f;

    public void BreakIn()
    {
        doorBreaking.Play();
        StartCoroutine(JumpscareAfterDoorFlies());
        StartCoroutine(LoadStartScreenAfterDelay());
    }

    // Fix to let the door fly off before black screen
    private IEnumerator JumpscareAfterDoorFlies()
    {
        yield return new WaitForSeconds(screenDelay);
        screaming.Play();
        monster.Play();
        jumpscareScreen.SetActive(true);
    }

    private IEnumerator LoadStartScreenAfterDelay()
    {
        yield return new WaitForSeconds(14f);
        SceneManager.LoadScene("startScreen");
    }
}
