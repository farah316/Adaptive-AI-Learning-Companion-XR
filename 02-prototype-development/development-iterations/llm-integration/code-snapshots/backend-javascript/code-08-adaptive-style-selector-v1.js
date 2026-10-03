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
Select socratic when the learner is ready for reasoning or reflection, including:
- exploring why something happens
- reasoning through a concept
- making an inference or hypothesis
- comparing ideas
- reflecting on an explanation
- showing partial understanding that can be developed through a focused question

CONTEXT RULES:
- Give primary importance to the latest learner message.
- The supplied conversation belongs only to the currently active participant and current session.
- Use recent messages only when they help interpret the learner's current need.
- If there is no previous conversation history, classify using the current learner message alone.
- Do not select a style simply because it was used previously.
- The selected style may change from one turn to the next.
- If multiple cues are present, select the style that best addresses the learner's current primary learning need.
- If the current message remains genuinely ambiguous after considering available recent context, use directive as the fallback.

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
