# Iteration 14 — Research Session Management and Participant Logging

## Objective

The objective of this iteration was to prepare the XR Learning Companion for structured user testing by introducing participant identification and session management.

Earlier versions of the prototype supported interaction with the learning companion, but individual research sessions were not clearly separated or associated with participant information.

## Problem

For user testing, the system needed to distinguish between different participants and separate multiple interaction sessions.

The research data needed to preserve:

- Participant ID
- Participant name
- Participant role
- Unique session identifier
- Session start and end information
- Conversation data associated with the correct participant and session

Without this structure, conversations from different testing sessions could not be reliably organized for later analysis.

## Implementation

A session setup interface was introduced before the main learning interaction.

The participant provides:

- Participant ID
- Participant name
- Participant role

When a session starts, the system generates a unique internal Chat ID using the participant ID and a GUID.

The participant and session information are passed to the existing LLM interaction system and remain associated with the conversation throughout the session.

An End Session function was also implemented. Ending the session records the session end time, clears the local conversation state, and returns the application to the session setup stage.

## Database Integration

The backend database was extended to support structured research data through separate records for:

- Participants
- Chat sessions
- Conversation messages

Each chat session is associated with a participant, and each conversation message is associated with the corresponding chat session.

A research-oriented database view was also created to combine participant, session, and message information for later analysis.

## Result

The XR Learning Companion can now maintain separate research sessions for different participants.

Each interaction can be connected to:

- The participant who performed the interaction
- The specific session in which it occurred
- The corresponding conversation history
- Session start and end information

This provides a structured foundation for subsequent user testing and analysis of interaction data.

## Next Iteration

The next iteration extends the interaction beyond text input by introducing voice input and speech-to-text functionality.
