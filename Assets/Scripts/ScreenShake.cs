using System.Collections;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public float duration = 0.4f;
    public float strength = 0.08f;

    public void Shake()
    {
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine());
    }

    IEnumerator ShakeRoutine()
    {
        float t = 0f;
        while (t < duration)
        {
            float fade = 1f - t / duration;
            transform.localPosition = Random.insideUnitSphere * strength * fade;
            t += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = Vector3.zero;
    }
}
