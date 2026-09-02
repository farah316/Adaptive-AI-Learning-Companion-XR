# Prototype Development Log

This document records the iterative development of the XR prototype for the master's thesis project:

**Designing and Evaluating an Adaptive LLM-Based AI Learning Companion in XR Learning Environments**

---

## 2 September 2026 - Initial XR Learning Environment Development

### Objective

The objective of this development session was to establish an initial physical learning space for the XR prototype in Unity and prepare the environment for the later integration of an embodied AI learning companion.

### Development Progress

The following elements were created and configured in Unity:

- Created the initial XR learning environment scene.
- Configured the environment floor and a dedicated learning-area rug.
- Constructed a pavilion-style learning space using simple Unity primitives.
- Added structural pavilion elements, including:
  - front and back columns,
  - supporting beams,
  - roof framing,
  - roof sections,
  - roof trim.
- Modified the roof design to include a central opening, allowing the virtual sky/environment to remain visible from inside the learning space.
- Created an inner ceiling/roof structure and experimented with materials to visually distinguish different architectural elements.
- Created a dedicated platform for the future AI learning companion.
- Added a temporary capsule-based placeholder representing the approximate future position of the embodied AI companion.
- Continued adjusting pavilion dimensions and column positions to improve alignment with the learning area.
- Tested the scene from the approximate learner viewpoint to identify spatial and alignment issues.

### XR Setup Status

The project currently uses an XR Origin (XR Rig) as the learner's XR reference point.

The basic Unity-to-Meta Quest development pipeline has already been established, and Android builds of the XR project can be successfully generated.

### Current Prototype Structure

The current scene contains the main spatial components required for the next stage of development:

1. Learner XR area
2. Pavilion-style learning space
3. Open-roof visual design
4. Dedicated AI companion location
5. Temporary AI companion placeholder

### Design Rationale

The environment is intentionally being kept relatively simple at this stage. The purpose is not to create a highly detailed virtual world, but to establish a controlled and understandable XR learning space in which interaction with an AI learning companion can later be implemented and evaluated.

The central roof opening was introduced to make the learning space feel less enclosed while retaining a visually identifiable learning area.

The AI companion platform provides a consistent spatial location for the future embodied companion and can later support avatar placement and learner-companion interaction.

### Current Issues / Refinement

The pavilion structure is still being refined. In particular:

- Some pavilion column positions require further alignment with the learning-area boundaries.
- Final dimensions and visual proportions are not yet fixed.
- Materials and visual appearance may be refined later.
- The capsule is only a temporary placeholder and does not represent the final AI companion/avatar.

### Next Development Steps

Planned technical work includes:

- Finalize the basic pavilion geometry and alignment.
- Verify the environment inside the Meta Quest headset.
- Refine the learner starting position and viewing direction.
- Replace the temporary AI companion placeholder with an appropriate avatar.
- Establish the basic architecture for learner-to-AI interaction.
- Investigate LLM integration for conversational interaction.
- Investigate voice input/output options for more natural interaction in XR.

### Parallel Research Activity

Prototype development is being conducted in parallel with the literature review.

Current literature work focuses on establishing evidence for the pedagogical interaction styles considered for the AI learning companion, including Supportive, Directive, and Socratic interaction, as well as broader literature concerning pedagogical agents, adaptive tutoring, LLM-based educational interaction, and XR learning environments.

Design decisions will be progressively connected to evidence from the literature as the review develops.
