using UnityEngine;

public class AvatarLipSync : MonoBehaviour
{
    public SkinnedMeshRenderer faceRenderer;
    public AudioSource avatarAudioSource;
    private int jawOpenIndex;
    private int mouthFunnelIndex;
    private int mouthPuckerIndex;
    private float[] audioSamples = new float[256];
    private float currentJawValue = 0f;

    private void Start()
    {
        jawOpenIndex = faceRenderer.sharedMesh.GetBlendShapeIndex("jawOpen");
        mouthFunnelIndex = faceRenderer.sharedMesh.GetBlendShapeIndex("mouthFunnel");
        mouthPuckerIndex = faceRenderer.sharedMesh.GetBlendShapeIndex("mouthPucker");

        Debug.Log("jawOpen BlendShape Index: " + jawOpenIndex);
    }
    private void Update()
    {
        if (avatarAudioSource != null &&
            avatarAudioSource.isPlaying &&
            jawOpenIndex >= 0)
        {
            avatarAudioSource.GetOutputData(audioSamples, 0);

            float volume = 0f;

            for (int i = 0; i < audioSamples.Length; i++)
            {
                volume += Mathf.Abs(audioSamples[i]);
            }

            volume /= audioSamples.Length;

            float targetJawValue =
                Mathf.Clamp(volume * 1000f, 0f, 60f);

            currentJawValue =
                Mathf.Lerp(currentJawValue, targetJawValue, Time.deltaTime * 15f);

            faceRenderer.SetBlendShapeWeight(
                jawOpenIndex,
                currentJawValue
            );
            if (mouthFunnelIndex >= 0)
            {
                faceRenderer.SetBlendShapeWeight(
                    mouthFunnelIndex,
                    currentJawValue * 0.25f
                );
            }
            if (mouthPuckerIndex >= 0)
            {
                faceRenderer.SetBlendShapeWeight(
                    mouthPuckerIndex,
                    currentJawValue * 0.15f
                );
            }
        }
        else
        {
            currentJawValue =
                Mathf.Lerp(currentJawValue, 0f, Time.deltaTime * 15f);

            if (jawOpenIndex >= 0)
            {
                faceRenderer.SetBlendShapeWeight(
                    jawOpenIndex,
                    currentJawValue
                );
            }
            if (mouthFunnelIndex >= 0)
            {
                faceRenderer.SetBlendShapeWeight(
                    mouthFunnelIndex,
                    currentJawValue * 0.25f
                );
            }
        }
        if (mouthPuckerIndex >= 0)
        {
            faceRenderer.SetBlendShapeWeight(
                mouthPuckerIndex,
                currentJawValue * 0.15f
            );
        }
    }
}
