using UnityEngine;
using System;

public class LLMManager : MonoBehaviour
{
    void Start()
    {
        string apiKey = Environment.GetEnvironmentVariable(
            "OPENAI_API_KEY",
            EnvironmentVariableTarget.User
        );

        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogError("OpenAI API key NOT found.");
        }
        else
        {
            Debug.Log("OpenAI API key found successfully.");
        }
    }
}
