async function selectAdaptiveStyle(client, messages) {
    // Adaptive Decision Layer V1
    //
    // IMPORTANT:
    // "messages" must contain only the conversation context
    // of the currently active participant and current chat/session.
    //
    // The selector does not load conversation history from the database
    // and must not use another participant's conversation.

    const recentMessages = messages.slice(-6);

    const decisionInstructions = `
You are the adaptive interaction-style selector for an AI Learning Companion.

Select exactly ONE educational interaction style for the learner's current turn.

Available styles:
supportive
directive
socratic

SUPPORTIVE:
Select supportive when the learner's current need primarily involves:
- frustration
- discouragement
- anxiety or lack of confidence
- feeling overwhelmed
- repeated difficulty or confusion where reassurance and patient support are appropriate

DIRECTIVE:
Select directive when the learner primarily needs clear information or explicit guidance, including:
- asking for a definition
- asking for a normal explanation
- asking how to do something
- asking for steps, instructions, or a procedure
- asking what to do next
- being stuck and needing direct guidance

SOCRATIC:
Select socratic when the learner is actively forming, testing, or developing their own understanding, including:
- exploring why something happens
- reasoning through a concept
- making an inference or hypothesis
- comparing ideas
- reflecting on an explanation
- showing partial or emerging understanding that can be developed through a focused question
- checking an understanding they have started to form, for example:
  "So does that mean...?"
  "Is it like...?"
  "So it learns from examples?"
  "I think it works like this..."

Distinguish emerging understanding from ordinary information seeking:
- If the learner is mainly asking for new information, a definition, an explanation, instructions, or a direct answer, select directive.
- If the learner is expressing or testing their own developing interpretation of information already discussed, select socratic.
- Do not select socratic merely because the learner's message is written as a question.

CONTEXT RULES:
- Treat the latest learner message as the primary evidence for every style-selection decision.
- First determine the learner's current interaction need from the latest learner message itself.
- Use earlier messages from the current session only when they are necessary to understand the meaning or reference of the latest learner message.
- Previous emotional or difficulty cues must not by themselves cause Supportive to continue if those cues are no longer expressed or clearly relevant in the latest learner message.
- Similarly, do not continue any previous style simply because it was selected earlier.
- If the latest learner message shows a new interaction need, select the style that best matches that new need.
- If there is no previous conversation history, classify using the current learner message alone.
- If multiple CURRENT cues appear in the latest learner message, select the style that best addresses the learner's primary current learning need.

SOCRATIC FOLLOW-UP INTERPRETATION:
- If the latest learner message is a direct response to a reasoning question from the assistant, use that immediately preceding interaction to interpret short expressions of uncertainty.
- Statements such as "I'm not sure", "I don't know", or "I can't think of an example" do not automatically indicate a need for Supportive interaction.
- If this uncertainty means that the learner is unable to answer the preceding reasoning question, and the learner does not currently express frustration, anxiety, discouragement, feeling overwhelmed, or lack of confidence, select socratic so that the interaction can continue with a small hint, scaffold, or simpler focused question.
- Select supportive instead when the learner's current message shows emotional difficulty, discouragement, anxiety, low confidence, feeling overwhelmed, or a clear need for reassurance.
- This rule does not make Socratic persistent. If the learner changes their need, for example by asking for a direct explanation or expressing emotional difficulty, select the style that matches the new current need.

- If the latest learner message is genuinely ambiguous, use recent messages from the same active session to interpret it.
- If it remains ambiguous after considering that context, use directive as the fallback.

Return ONLY one lowercase word:

supportive
directive
socratic

Do not provide an explanation or any additional text.
`;

    const decisionResponse = await client.responses.create({
        model: "gpt-5.6-luna",
        instructions: decisionInstructions,
        input: recentMessages
    });

    const selectedStyle =
        decisionResponse.output_text.trim().toLowerCase();

    if (
        selectedStyle === "supportive" ||
        selectedStyle === "directive" ||
        selectedStyle === "socratic"
    ) {
        return selectedStyle;
    }

    console.warn(
        "Adaptive selector returned an invalid style:",
        selectedStyle,
        "| Using directive fallback."
    );

    return "directive";
}

module.exports = selectAdaptiveStyle;
