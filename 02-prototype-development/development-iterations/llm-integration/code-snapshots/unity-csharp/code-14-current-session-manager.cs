using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
public class SessionManager : MonoBehaviour
{
    public TMP_InputField participantInput;
    public TMP_InputField participantNameInput;
    public TMP_Dropdown participantRoleDropdown;
    public GameObject sessionSetupPanel;
    public GameObject modeSelectionPanel;
    public TMP_Dropdown interactionModeDropdown;
    public GameObject conversationPanel;
    public GameObject taskPanel;
    public GameObject voiceButton;
    public LLMManager llmManager;
    public string endSessionUrl = "http://172.20.10.6:3000/end-session";
    public string ParticipantId { get; private set; }
    public string ChatId { get; private set; }
    public string ParticipantName { get; private set; }
    public string ParticipantRole { get; private set; }
    public string InteractionInputMode { get; private set; }

    public void StartSession()
    {
        string enteredId = participantInput.text.Trim();
        string enteredName = participantNameInput.text.Trim();
        string selectedRole = participantRoleDropdown.options[participantRoleDropdown.value].text;

        if (string.IsNullOrEmpty(enteredId))
        {
            Debug.LogWarning("Participant ID is required.");
            return;
        }

        if (string.IsNullOrEmpty(enteredName))
        {
            Debug.LogWarning("Participant name is required.");
            return;
        }

        if (participantRoleDropdown.value == 0)
        {
            Debug.LogWarning("Participant role is required.");
            return;
        }

        ParticipantId = enteredId;
        ParticipantName = enteredName;
        ParticipantRole = selectedRole;

        // Generate a unique internal chat ID for every new session.
        // The participant sees friendly names such as Chat 01 later,
        // while the database uses this unique ID.
        ChatId =
            ParticipantId + "-" +
            Guid.NewGuid().ToString("N");

        // Initialize a clean conversation in LLMManager.
        llmManager.StartNewSession(
     ParticipantId,
     ParticipantName,
     ParticipantRole,
     ChatId
 );

        Debug.Log(
            "Session started. Participant: " +
            ParticipantId +
            " | Chat: " +
            ChatId
        );

        sessionSetupPanel.SetActive(false);
        modeSelectionPanel.SetActive(true);
        conversationPanel.SetActive(false);
        taskPanel.SetActive(false);
    }
    public void ConfirmInteractionMode()
    {
        if (interactionModeDropdown.value == 0)
        {
            Debug.LogWarning("Please select Text or Voice mode.");
            return;
        }

        if (interactionModeDropdown.value == 1)
        {
            InteractionInputMode = "text";
        }
        else if (interactionModeDropdown.value == 2)
        {
            InteractionInputMode = "voice";
        }

        Debug.Log("Selected interaction input mode: " + InteractionInputMode);
        voiceButton.SetActive(InteractionInputMode == "voice");

        modeSelectionPanel.SetActive(false);
        conversationPanel.SetActive(true);
        taskPanel.SetActive(true);
    }

    public void SwitchInteractionMode()
    {
        conversationPanel.SetActive(false);
        taskPanel.SetActive(false);
        modeSelectionPanel.SetActive(true);

        interactionModeDropdown.value = 0;
        interactionModeDropdown.RefreshShownValue();

        InteractionInputMode = "";
    }
    [System.Serializable]
    private class EndSessionRequest
    {
        public string chatId;
    }
    public void EndSession()
    {
        Debug.Log(
            "Session ended. Participant: " +
            ParticipantId +
            " | Chat: " +
            ChatId
        );
        string endingChatId = ChatId;

        if (!string.IsNullOrEmpty(endingChatId))
        {
            StartCoroutine(SendEndSessionToBackend(endingChatId));
        }

        // Clear the active LLM session and local conversation context
        llmManager.EndCurrentSession();

        // Hide the conversation interface
        conversationPanel.SetActive(false);
        taskPanel.SetActive(false);

        // Show the session setup interface again
        sessionSetupPanel.SetActive(true);

        // Clear the participant input for the next participant/session
        participantInput.text = "";

        // Clear the current session identifiers
        ParticipantId = "";
        ChatId = "";
    }
    private IEnumerator SendEndSessionToBackend(string endingChatId)
    {
        EndSessionRequest requestData = new EndSessionRequest
        {
            chatId = endingChatId
        };

        string json = JsonUtility.ToJson(requestData);

        using (UnityWebRequest request =
               new UnityWebRequest(endSessionUrl, "POST"))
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
                Debug.Log(
                    "Session end time saved successfully."
                );
            }
            else
            {
                Debug.LogError(
                    "Failed to save session end time: " +
                    request.error +
                    "\n" +
                    request.downloadHandler.text
                );
            }
        }
    }
}
