using System.Collections;
using UnityEngine;

public class AvatarSpeakingCamera : MonoBehaviour
{
    public Transform xrOrigin;
    public Transform mainCamera;
    public Transform closeupPoint;
    public Transform avatarHead;
    public AudioSource avatarAudioSource;

    public float moveSpeed = 2.5f;

    private Vector3 originalRigPosition;
    private Quaternion originalRigRotation;
    private bool wasSpeaking = false;

    // Allows the camera to move before the TTS audio starts.
    private bool preparingForSpeech = false;

    void Start()
    {
        originalRigPosition = xrOrigin.position;
        originalRigRotation = xrOrigin.rotation;
    }

    void Update()
    {
        if (xrOrigin == null || mainCamera == null ||
            closeupPoint == null || avatarAudioSource == null)
            return;

        bool shouldBeClose =
            preparingForSpeech || avatarAudioSource.isPlaying;

        if (shouldBeClose)
        {
            Vector3 cameraToTarget =
                closeupPoint.position - mainCamera.position;

            Vector3 targetRigPosition =
                xrOrigin.position + cameraToTarget;

            Vector3 directionToHead =
                avatarHead.position - mainCamera.position;

            directionToHead.y = 0f;

            if (directionToHead.sqrMagnitude > 0.001f)
            {
                Quaternion desiredCameraRotation =
                    Quaternion.LookRotation(
                        directionToHead.normalized,
                        Vector3.up
                    );

                float yawDifference =
                    Mathf.DeltaAngle(
                        mainCamera.eulerAngles.y,
                        desiredCameraRotation.eulerAngles.y
                    );

                Quaternion targetRigRotation =
                    Quaternion.Euler(
                        0f,
                        xrOrigin.eulerAngles.y + yawDifference,
                        0f
                    );

                xrOrigin.rotation =
                    Quaternion.Slerp(
                        xrOrigin.rotation,
                        targetRigRotation,
                        Time.deltaTime * moveSpeed
                    );
            }

            xrOrigin.position =
                Vector3.Lerp(
                    xrOrigin.position,
                    targetRigPosition,
                    Time.deltaTime * moveSpeed
                );

            wasSpeaking = true;
        }
        else if (wasSpeaking)
        {
            xrOrigin.position =
                Vector3.Lerp(
                    xrOrigin.position,
                    originalRigPosition,
                    Time.deltaTime * moveSpeed
                );

            xrOrigin.rotation =
                Quaternion.Slerp(
                    xrOrigin.rotation,
                    originalRigRotation,
                    Time.deltaTime * moveSpeed
                );

            if (Vector3.Distance(
                    xrOrigin.position,
                    originalRigPosition) < 0.01f)
            {
                xrOrigin.position = originalRigPosition;
                wasSpeaking = false;
            }
        }
    }

    public IEnumerator PrepareForSpeech()
    {
        preparingForSpeech = true;

        // Wait until the real headset camera reaches
        // the existing close-up point.
        yield return new WaitUntil(() =>
            Vector3.Distance(
                mainCamera.position,
                closeupPoint.position
            ) < 0.03f
        );

        preparingForSpeech = false;
    }
}
