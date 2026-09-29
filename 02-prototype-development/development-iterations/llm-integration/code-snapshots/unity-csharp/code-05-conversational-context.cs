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

    [Header("Backend")]
    public string backendUrl = "http://172.20.10.6:3000/ask";

    private string conversationHistory = "";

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
        public List<ChatMessage> messages;
    }

    [System.Serializable]
    private class AnswerResponse
    {
        public string answer;
    }

    public void SendQuestion()
    {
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
        ConversationRequest requestData =
            new ConversationRequest
            {
                messages = contextMessages
            };

        string json = JsonUtility.ToJson(requestData);

        Debug.Log("Sending context: " + json);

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

                // Add companion response to visible history
                conversationHistory +=
                    "Companion: " + response.answer +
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
}
