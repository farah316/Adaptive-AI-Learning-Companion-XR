using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class VoiceManager : MonoBehaviour

{
    public LLMManager llmManager;
    public GameObject voiceButton;
    public GameObject stopVoiceButton;
    private AudioClip recordedClip;
    private bool isRecording = false;
    private string microphoneName;

    [SerializeField]
    private string transcribeUrl = "http://172.20.10.6:3000/transcribe";

    public void ToggleRecording()
    {
        if (!isRecording)
        {
            StartRecording();
        }
        else
        {
            StopRecording();
        }
    }

    private void StartRecording()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone found.");
            return;
        }

        microphoneName = Microphone.devices[0];

        recordedClip = Microphone.Start(
            microphoneName,
            false,
            30,
            16000
        );

        isRecording = true;
        voiceButton.SetActive(false);
        stopVoiceButton.SetActive(true);

        Debug.Log("Voice recording started.");
    }

    private void StopRecording()
    {
        if (!isRecording)
        {
            return;
        }

        int recordedSamples = Microphone.GetPosition(microphoneName);

        Microphone.End(microphoneName);
        isRecording = false;
        stopVoiceButton.SetActive(false);
        voiceButton.SetActive(true);

        if (recordedClip == null || recordedSamples <= 0)
        {
            Debug.LogError("No voice audio was recorded.");
            return;
        }

        AudioClip trimmedClip = TrimAudioClip(recordedClip, recordedSamples);

        byte[] wavData = ConvertAudioClipToWav(trimmedClip);

        Debug.Log(
            "Voice recording stopped. WAV bytes: " + wavData.Length
        );

        StartCoroutine(SendAudioForTranscription(wavData));
    }

    private AudioClip TrimAudioClip(AudioClip clip, int sampleFrames)
    {
        sampleFrames = Mathf.Clamp(sampleFrames, 1, clip.samples);

        float[] data = new float[sampleFrames * clip.channels];

        clip.GetData(data, 0);

        AudioClip trimmedClip = AudioClip.Create(
            "RecordedVoice",
            sampleFrames,
            clip.channels,
            clip.frequency,
            false
        );

        trimmedClip.SetData(data, 0);

        return trimmedClip;
    }

    private IEnumerator SendAudioForTranscription(byte[] wavData)
    {
        Debug.Log("Sending voice to STT...");

        WWWForm form = new WWWForm();

        form.AddBinaryData(
            "audio",
            wavData,
            "voice.wav",
            "audio/wav"
        );

        using (UnityWebRequest request =
               UnityWebRequest.Post(transcribeUrl, form))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(
                    "STT request failed: " +
                    request.error +
                    "\n" +
                    request.downloadHandler.text
                );

                yield break;
            }

            string json = request.downloadHandler.text;

            Debug.Log("STT response: " + json);

            TranscriptionResponse response =
                JsonUtility.FromJson<TranscriptionResponse>(json);

            if (response != null &&
    !string.IsNullOrWhiteSpace(response.text))
            {
                Debug.Log("TRANSCRIPT: " + response.text);

                llmManager.questionInput.text = response.text;
 
            }
            else
            {
                Debug.LogWarning("STT returned an empty transcript.");
            }
        }
    }

    private byte[] ConvertAudioClipToWav(AudioClip clip)
    {
        float[] samples =
            new float[clip.samples * clip.channels];

        clip.GetData(samples, 0);

        byte[] pcmData = new byte[samples.Length * 2];

        int offset = 0;

        foreach (float sample in samples)
        {
            short value = (short)Mathf.Clamp(
                sample * short.MaxValue,
                short.MinValue,
                short.MaxValue
            );

            byte[] bytes = BitConverter.GetBytes(value);

            pcmData[offset++] = bytes[0];
            pcmData[offset++] = bytes[1];
        }

        using (MemoryStream stream = new MemoryStream())
        using (BinaryWriter writer = new BinaryWriter(stream))
        {
            int sampleRate = clip.frequency;
            short channels = (short)clip.channels;
            short bitsPerSample = 16;

            writer.Write(
                System.Text.Encoding.ASCII.GetBytes("RIFF")
            );

            writer.Write(36 + pcmData.Length);

            writer.Write(
                System.Text.Encoding.ASCII.GetBytes("WAVE")
            );

            writer.Write(
                System.Text.Encoding.ASCII.GetBytes("fmt ")
            );

            writer.Write(16);
            writer.Write((short)1);
            writer.Write(channels);
            writer.Write(sampleRate);

            writer.Write(
                sampleRate * channels * bitsPerSample / 8
            );

            writer.Write(
                (short)(channels * bitsPerSample / 8)
            );

            writer.Write(bitsPerSample);

            writer.Write(
                System.Text.Encoding.ASCII.GetBytes("data")
            );

            writer.Write(pcmData.Length);
            writer.Write(pcmData);

            writer.Flush();

            return stream.ToArray();
        }
    }

    [Serializable]
    private class TranscriptionResponse
    {
        public string text;
    }
}
