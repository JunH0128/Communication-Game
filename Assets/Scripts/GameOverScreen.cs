using System.Collections;
using UnityEngine;

public class GameOverScreen : MonoBehaviour
{
    public CanvasGroup screen;
    public GameObject buttons;
    public MonsterManager monster;
    public float waitBeforeFade = 2f;
    public float fadeTime = 1.5f;

    bool shown;

    void Start()
    {
        screen.alpha = 0f;
        screen.gameObject.SetActive(false);
        buttons.SetActive(false);
    }

    public void Show()
    {
        if (shown) return;
        shown = true;
        monster.enabled = false;
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        yield return new WaitForSeconds(waitBeforeFade);
        screen.gameObject.SetActive(true);

        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            screen.alpha = t / fadeTime;
            yield return null;
        }
        screen.alpha = 1f;

        buttons.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
