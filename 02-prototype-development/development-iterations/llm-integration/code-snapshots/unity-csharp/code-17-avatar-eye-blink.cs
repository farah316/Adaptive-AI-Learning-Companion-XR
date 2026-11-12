
using System.Collections;
using UnityEngine;

public class AvatarEyeBlink : MonoBehaviour
{
    [Header("Avatar Face")]
    public SkinnedMeshRenderer faceRenderer;

    [Header("Blink Settings")]
    public float minBlinkInterval = 3f;
    public float maxBlinkInterval = 6f;
    public float blinkDuration = 0.16f;
    public float doubleBlinkChance = 0.15f;

    private int leftBlinkIndex = -1;
    private int rightBlinkIndex = -1;

    private void Start()
    {
        if (faceRenderer == null || faceRenderer.sharedMesh == null)
        {
            Debug.LogError("AvatarEyeBlink: Face renderer is missing.");
            enabled = false;
            return;
        }

        leftBlinkIndex =
            faceRenderer.sharedMesh.GetBlendShapeIndex("eyeBlinkLeft");

        rightBlinkIndex =
            faceRenderer.sharedMesh.GetBlendShapeIndex("eyeBlinkRight");

        if (leftBlinkIndex < 0 || rightBlinkIndex < 0)
        {
            Debug.LogError("AvatarEyeBlink: Eye blink blend shapes not found.");
            enabled = false;
            return;
        }

        StartCoroutine(BlinkLoop());
    }

    private IEnumerator BlinkLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(minBlinkInterval, maxBlinkInterval)
            );

            yield return StartCoroutine(BlinkOnce());

            if (Random.value < doubleBlinkChance)
            {
                yield return new WaitForSeconds(0.12f);
                yield return StartCoroutine(BlinkOnce());
            }
        }
    }

    private IEnumerator BlinkOnce()
    {
        float halfDuration = blinkDuration / 2f;

        yield return StartCoroutine(AnimateBlink(0f, 100f, halfDuration));
        yield return StartCoroutine(AnimateBlink(100f, 0f, halfDuration));
    }

    private IEnumerator AnimateBlink(float from, float to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float value = Mathf.Lerp(from, to, t);

            faceRenderer.SetBlendShapeWeight(leftBlinkIndex, value);
            faceRenderer.SetBlendShapeWeight(rightBlinkIndex, value);

            yield return null;
        }

        faceRenderer.SetBlendShapeWeight(leftBlinkIndex, to);
        faceRenderer.SetBlendShapeWeight(rightBlinkIndex, to);
    }
}
