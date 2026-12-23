using UnityEngine;
using System.Collections;
public class MainButton : MonoBehaviour
{
    public Manager manager;

    void OnMouseDown()
    {
        manager.getTargetPosition();
        PlayClickEffect();
    }
    
    private Vector3 originalScale;
    private Coroutine currentAnimation;

    [SerializeField] private float clickScale = 0.85f;
    [SerializeField] private float animationDuration = 0.1f;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void PlayClickEffect()
    {
        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        currentAnimation = StartCoroutine(ClickAnimation());
    }

    IEnumerator ClickAnimation()
    {
        yield return ScaleTo(originalScale * clickScale);

        yield return ScaleTo(originalScale);

        currentAnimation = null;
    }

    IEnumerator ScaleTo(Vector3 target)
    {
        Vector3 start = transform.localScale;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / animationDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localScale =
                Vector3.Lerp(start, target, t);

            yield return null;
        }

        transform.localScale = target;
    }
}
