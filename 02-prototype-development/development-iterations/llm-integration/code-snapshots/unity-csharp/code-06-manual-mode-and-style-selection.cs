// Manual and Adaptive Interaction Mode UI Selection
// Snapshot of the Unity-side mode and style selection implementation.

public TMP_Dropdown modeDropdown;
public TMP_Dropdown styleDropdown;

[System.Serializable]
private class ConversationRequest
{
    public string participantId;
    public string chatId;

    public string interactionMode;
    public string selectedStyle;

    public List<ChatMessage> messages;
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

    Debug.Log("Interaction Mode: " + interactionMode);
    Debug.Log("Selected Style: " + selectedStyle);

    ConversationRequest requestData =
        new ConversationRequest
        {
            participantId = "P001",
            chatId = "chat-001",

            interactionMode = interactionMode,
            selectedStyle = selectedStyle,

            messages = contextMessages
        };

    // The remaining request serialization and backend communication
    // continue through the existing UnityWebRequest implementation.
}
