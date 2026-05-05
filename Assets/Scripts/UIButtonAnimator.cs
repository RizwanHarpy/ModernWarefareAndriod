using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class UIButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public enum AnimationStyle { None, Floating, Sliding, ConstantRotate, Wiggle, Pulse, Shake }

    [Header("Idle Animation Settings")]
    public AnimationStyle style = AnimationStyle.Floating;
    public bool playOnIdle = true;
    public float speed = 2.0f;
    public float amount = 10.0f;

    [Header("Interactivity (Optional)")]
    public bool useInteraction = false;
    public bool scaleUpOnHover = true;
    public bool punchOnClick = true;

    // We split these to handle UI and 3D properly
    private Vector2 initialAnchoredPos; // For UI
    private Vector3 initialLocalPos;    // For 3D Sprites
    private Vector3 initialScale;
    private Quaternion initialRot;
    private RectTransform rectTransform;

    private bool isHovering = false;
    private bool isTriggerAnimating = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (rectTransform != null)
        {
            // USE ANCHORED POSITION FOR UI
            initialAnchoredPos = rectTransform.anchoredPosition;
            initialScale = rectTransform.localScale;
            initialRot = rectTransform.localRotation;
        }
        else
        {
            initialLocalPos = transform.localPosition;
            initialScale = transform.localScale;
            initialRot = transform.localRotation;
        }
    }

    void Update()
    {
        if (playOnIdle && !isTriggerAnimating && (!useInteraction || !isHovering))
        {
            ApplyIdleAnimation();
        }
    }

    private void ApplyIdleAnimation()
    {
        // FIXED: Using anchoredPosition for UI prevents snapping to center
        switch (style)
        {
            case AnimationStyle.Floating:
                float newY = (rectTransform != null ? initialAnchoredPos.y : initialLocalPos.y) + (Mathf.Sin(Time.unscaledTime * speed) * amount);
                SetPosition(null, newY);
                break;

            case AnimationStyle.Sliding:
                float newX = (rectTransform != null ? initialAnchoredPos.x : initialLocalPos.x) + (Mathf.Sin(Time.unscaledTime * speed) * amount);
                SetPosition(newX, null);
                break;

            case AnimationStyle.ConstantRotate:
                transform.Rotate(Vector3.forward * speed * 10 * Time.unscaledDeltaTime);
                break;

            case AnimationStyle.Wiggle:
                float angle = Mathf.Sin(Time.unscaledTime * speed) * amount;
                transform.localRotation = Quaternion.Euler(0, 0, angle);
                break;

            case AnimationStyle.Pulse:
                float s = 1.0f + (Mathf.Sin(Time.unscaledTime * speed) * (amount * 0.01f));
                transform.localScale = initialScale * s;
                break;

            case AnimationStyle.Shake:
                float shakeX = (rectTransform != null ? initialAnchoredPos.x : initialLocalPos.x) + Random.Range(-amount, amount);
                float shakeY = (rectTransform != null ? initialAnchoredPos.y : initialLocalPos.y) + Random.Range(-amount, amount);
                SetPosition(shakeX, shakeY);
                break;
        }
    }

    // Helper to set UI vs 3D position safely
    private void SetPosition(float? x, float? y)
    {
        if (rectTransform != null)
        {
            float posX = x ?? rectTransform.anchoredPosition.x;
            float posY = y ?? rectTransform.anchoredPosition.y;
            rectTransform.anchoredPosition = new Vector2(posX, posY);
        }
        else
        {
            float posX = x ?? transform.localPosition.x;
            float posY = y ?? transform.localPosition.y;
            transform.localPosition = new Vector3(posX, posY, initialLocalPos.z);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!useInteraction) return;
        isHovering = true;
        if (scaleUpOnHover) StartCoroutine(LerpScale(initialScale * 1.1f, 0.15f));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!useInteraction) return;
        isHovering = false;
        ResetToInitial();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!useInteraction) return;
        if (punchOnClick) StartCoroutine(PunchEffect());
        if (style != AnimationStyle.Shake) StartCoroutine(TriggeredShake(0.3f));
    }

    private void ResetToInitial()
    {
        StopAllCoroutines();
        isTriggerAnimating = false;
        transform.localScale = initialScale;
        transform.localRotation = initialRot;
        if (rectTransform != null) rectTransform.anchoredPosition = initialAnchoredPos;
        else transform.localPosition = initialLocalPos;
    }

    IEnumerator LerpScale(Vector3 targetScale, float duration)
    {
        float time = 0;
        Vector3 startScale = transform.localScale;
        while (time < duration)
        {
            transform.localScale = Vector3.Lerp(startScale, targetScale, time / duration);
            time += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.localScale = targetScale;
    }

    IEnumerator PunchEffect()
    {
        isTriggerAnimating = true;
        transform.localScale = initialScale * 0.85f;
        yield return new WaitForSecondsRealtime(0.05f);
        transform.localScale = initialScale;
        isTriggerAnimating = false;
    }

    IEnumerator TriggeredShake(float duration)
    {
        isTriggerAnimating = true;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float x = (rectTransform != null ? initialAnchoredPos.x : initialLocalPos.x) + Random.Range(-amount, amount);
            float y = (rectTransform != null ? initialAnchoredPos.y : initialLocalPos.y) + Random.Range(-amount, amount);
            SetPosition(x, y);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        if (rectTransform != null) rectTransform.anchoredPosition = initialAnchoredPos;
        else transform.localPosition = initialLocalPos;
        isTriggerAnimating = false;
    }
}