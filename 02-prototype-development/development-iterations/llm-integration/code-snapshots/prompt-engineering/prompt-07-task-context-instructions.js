
const taskInstructions = activeTaskContext.trim()
    ? `
ACTIVE LEARNING TASK CONTEXT:
${activeTaskContext}

The learner has voluntarily activated this task.

Use this scenario as background context when answering
questions related to the task.

The learner may ask short or follow-up questions.
Interpret these questions using the active scenario
and the conversation history when relevant.

Do not require the learner to repeat the scenario.

If the learner asks about an unrelated topic,
answer normally without forcing the task context.

Do not automatically start discussing the task.
Wait for the learner's question.

Continue following the selected tutoring style.
`
    : "";
