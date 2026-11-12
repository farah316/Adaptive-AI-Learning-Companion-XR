using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class LLMManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField questionInput;
    public TMP_Text conversationText;
    public TMP_Dropdown modeDropdown;
    public TMP_Dropdown styleDropdown;
    public SessionManager sessionManager;
    public TaskGuidanceManager taskGuidanceManager;
    public TMP_Text activeStyleText;
    public GameObject activeStyleBackground;

    [Header("Backend")]
    public string backendUrl = "http://172.20.10.6:3000/ask";

    [Header("TTS")]
    public string ttsUrl = "http://172.20.10.6:3000/tts";
    public AudioSource avatarAudioSource;
    public Animator avatarAnimator;
    public AvatarSpeakingCamera avatarSpeakingCamera;
    private string conversationHistory = "";
    private int ttsRequestVersion = 0;

    // Current research session identifiers
    private string participantId;
    private string participantName;
    private string participantRole;
    private string chatId;

    // Stores the conversation for LLM context
    private List<ChatMessage> contextMessages =
        new List<ChatMessage>();

    [System.Serializable]
    private class ChatMessage
    {
        public string role;
        public string content;

        public ChatMessage(string role, string content)
        {
            this.role = role;
            this.content = content;
        }
    }

    [System.Serializable]
    private class ConversationRequest
    {
        public string participantId;
        public string participantName;
        public string participantRole;
        public string chatId;

        public string interactionMode;
        public string communicationMode;
        public string selectedStyle;
        public string activeTaskContext;

        public List<ChatMessage> messages;
    }

    [System.Serializable]
    private class AnswerResponse
    {
        public string answer;
        public string interactionStyle;
    }

    private void Start()
    {
        modeDropdown.onValueChanged.AddListener(OnModeChanged);
        OnModeChanged(modeDropdown.value);
    }
    private void OnModeChanged(int modeIndex)
    {
        bool isAdaptive = modeIndex == 0;

        if (activeStyleText != null)
        {
            activeStyleText.gameObject.SetActive(isAdaptive);

            if (isAdaptive)
                activeStyleText.text = "-";
        }

        if (activeStyleBackground != null)
        {
            activeStyleBackground.SetActive(isAdaptive);
        }

        if (styleDropdown != null)
        {
            styleDropdown.gameObject.SetActive(!isAdaptive);
        }
    }

    // Called by SessionManager when a new session starts
    public void StartNewSession(
    string newParticipantId,
    string newParticipantName,
    string newParticipantRole,
    string newChatId
)
    {
        participantId = newParticipantId;
        participantName = newParticipantName;
        participantRole = newParticipantRole;
        chatId = newChatId;

        // Clear previous session data
        conversationHistory = "";
        contextMessages.Clear();

        if (conversationText != null)
        {
            conversationText.text = "";
        }

        if (questionInput != null)
        {
            questionInput.text = "";
        }

        Debug.Log(
            "LLM session initialized. Participant: " +
            participantId +
            " | Chat: " +
            chatId
        );
    }

    // Called by SessionManager when the current session ends
    public void EndCurrentSession()
    {
        // Clear current session identifiers
        participantId = "";
        chatId = "";

        // Clear conversation data from memory
        conversationHistory = "";
        contextMessages.Clear();

        // Clear conversation UI
        if (conversationText != null)
        {
            conversationText.text = "";
        }

        if (questionInput != null)
        {
            questionInput.text = "";
        }

        Debug.Log(
            "LLM session ended and local conversation context cleared."
        );
    }

    public void SendQuestion()
    {
        // Prevent messages from being sent without an active session
        if (string.IsNullOrEmpty(participantId) ||
            string.IsNullOrEmpty(chatId))
        {
            Debug.LogWarning(
                "No active session. Start a participant session first."
            );
            return;
        }

        string question = questionInput.text.Trim();

        if (string.IsNullOrEmpty(question))
        {
            Debug.LogWarning("Question is empty.");
            return;
        }

        // Add learner message to visible conversation
        conversationHistory +=
            "Learner: " + question + "\n\n";

        conversationText.text =
            conversationHistory + "Companion: Thinking...";

        // Add learner message to LLM context
        contextMessages.Add(
            new ChatMessage("user", question)
        );

        // Clear input after sending
        questionInput.text = "";

        StartCoroutine(SendConversationToBackend());
    }

    private IEnumerator SendConversationToBackend()
    {
        string interactionMode =
            modeDropdown.value == 0 ? "adaptive" : "manual";

        string selectedStyle = "";

        if (interactionMode == "manual")
        {
            if (styleDropdown.value == 0)
                selectedStyle = "supportive";
            else if (styleDropdown.value == 1)
                selectedStyle = "directive";
            else if (styleDropdown.value == 2)
                selectedStyle = "socratic";
        }

        Debug.Log(
            "Interaction Mode: " +
            interactionMode
        );

        Debug.Log(
            "Selected Style: " +
            selectedStyle
        );

        ConversationRequest requestData =
            new ConversationRequest
            {
                participantId = participantId,
                participantName = participantName,
                participantRole = participantRole,
                chatId = chatId,

                interactionMode = interactionMode,
                communicationMode = sessionManager.InteractionInputMode,
                selectedStyle = selectedStyle,

                activeTaskContext =
    taskGuidanceManager != null
        ? taskGuidanceManager.ActiveTaskContext
        : "",

                messages = contextMessages
            };

        string json =
            JsonUtility.ToJson(requestData);

        Debug.Log(
            "Sending context: " +
            json
        );

        using (UnityWebRequest request =
               new UnityWebRequest(backendUrl, "POST"))
        {
            byte[] bodyRaw =
                System.Text.Encoding.UTF8.GetBytes(json);

            request.uploadHandler =
                new UploadHandlerRaw(bodyRaw);

            request.downloadHandler =
                new DownloadHandlerBuffer();

            request.SetRequestHeader(
                "Content-Type",
                "application/json"
            );

            yield return request.SendWebRequest();

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                AnswerResponse response =
                    JsonUtility.FromJson<AnswerResponse>(
                        request.downloadHandler.text
                    );
                Debug.Log("Backend interaction style: " + response.interactionStyle);

                if (modeDropdown.value == 0 && activeStyleText != null)
                {
                    string formattedStyle =
                        char.ToUpper(response.interactionStyle[0]) +
                        response.interactionStyle.Substring(1);

                    activeStyleText.text = formattedStyle;
                }

                // Add companion response to visible history
                conversationHistory +=
                    "Companion: " +
                    response.answer +
                    "\n\n";

                // Add companion response to LLM context
                contextMessages.Add(
                    new ChatMessage(
                        "assistant",
                        response.answer
                    )
                );

                conversationText.text =
                    conversationHistory;
                ttsRequestVersion++;
                StartCoroutine(SpeakWithTTS(response.answer, response.interactionStyle, ttsRequestVersion));
                Debug.Log(
                    "LLM response received successfully."
                );
            }
            else
            {
                conversationHistory +=
                    "Companion: Sorry, I could not get a response." +
                    "\n\n";

                conversationText.text =
                    conversationHistory;

                Debug.LogError(
                    "Backend request failed: " +
                    request.error +
                    "\n" +
                    request.downloadHandler.text
                );
            }
        }
    }
    private IEnumerator SpeakWithTTS(
        string text,
        string interactionStyle,
        int requestVersion,
        int retryCount = 0
    )
    {
        if (sessionManager.InteractionInputMode != "voice")
        {
            yield break;
        }

        string json =
    "{\"text\":\"" +
    text.Replace("\\", "\\\\")
        .Replace("\"", "\\\"")
        .Replace("\n", "\\n")
        .Replace("\r", "") +
    "\",\"interactionStyle\":\"" +
    interactionStyle +
    "\"}";

        using (UnityWebRequest request =
               new UnityWebRequest(ttsUrl, "POST"))
        {
            byte[] bodyRaw =
                System.Text.Encoding.UTF8.GetBytes(json);

            request.uploadHandler =
                new UploadHandlerRaw(bodyRaw);

            request.downloadHandler =
                new DownloadHandlerAudioClip(
                    ttsUrl,
                    AudioType.MPEG
                );

            request.SetRequestHeader(
                "Content-Type",
                "application/json"
            );

            yield return request.SendWebRequest();
            if (requestVersion != ttsRequestVersion)
            {
                Debug.Log("Ignoring outdated TTS response.");
                yield break;
            }
            Debug.Log("TTS REQUEST RESULT: " + request.result + " | CODE: " + request.responseCode + " | ERROR: " + request.error);
            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                AudioClip clip =
                    DownloadHandlerAudioClip.GetContent(request);

                avatarAudioSource.clip = clip;
                Debug.Log("TTS Clip: length=" + clip.length + " sec, frequency=" + clip.frequency + ", channels=" + clip.channels);
                if (avatarSpeakingCamera != null)
                {
                    yield return StartCoroutine(
                        avatarSpeakingCamera.PrepareForSpeech()
                    );
                }
                avatarAudioSource.Play();
               
                Debug.Log(
                    "Avatar TTS audio playing."
                );
              
                yield return new WaitWhile(() => avatarAudioSource.isPlaying);
            }
            else
            {
                Debug.LogError(
                    "TTS request failed: " +
                    request.error
                );

                if (retryCount < 1 && requestVersion == ttsRequestVersion)
                {
                    Debug.Log("Retrying current TTS response once...");

                    yield return new WaitForSeconds(0.5f);

                    yield return StartCoroutine(
                        SpeakWithTTS(
                            text,
                            interactionStyle,
                            requestVersion,
                            retryCount + 1
                        )
                    );
                }
            }
        }
    }
    private IEnumerator PlayOccasionalGestures()
    {
        while (avatarAudioSource != null && avatarAudioSource.isPlaying)
        {
            yield return new WaitForSeconds(Random.Range(3.5f, 6.0f));

            if (!avatarAudioSource.isPlaying)
            {
                yield break;
            }
        }
    }
}
