using System.Collections;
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

    [System.Serializable]
    private class QuestionRequest
    {
        public string question;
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

        // Add learner message without deleting previous conversation
        conversationHistory +=
            "Learner: " + question + "\n\n";

        conversationText.text =
            conversationHistory + "Companion: Thinking...";

        // Clear input immediately after sending
        questionInput.text = "";

        StartCoroutine(SendQuestionToBackend(question));
    }

    private IEnumerator SendQuestionToBackend(string question)
    {
        QuestionRequest requestData = new QuestionRequest
        {
            question = question
        };

        string json = JsonUtility.ToJson(requestData);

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

                // Add companion response to conversation history
                conversationHistory +=
                    "Companion: " + response.answer +
                    "\n\n";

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
