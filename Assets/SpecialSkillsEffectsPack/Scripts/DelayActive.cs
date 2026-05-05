using System.Collections;
using UnityEngine;

public class DelayedPopupChild : MonoBehaviour
{
    public float delay = 1f;
    public float duration = 0.3f;

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        StopAllCoroutines();
        StartCoroutine(ShowWithDelay());
    }

    IEnumerator ShowWithDelay()
    {
        // Hide immediately when parent opens
        transform.localScale = Vector3.zero;

        // Wait delay
        yield return new WaitForSeconds(delay);

        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            float scale = Mathf.SmoothStep(0f, 1f, t);
            transform.localScale = originalScale * scale;

            yield return null;
        }

        transform.localScale = originalScale;
    }
}