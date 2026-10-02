// Manual Interaction Style Selection
// Snapshot of the backend-side dynamic style selection implementation.

const participantId = req.body.participantId;
const chatId = req.body.chatId;
const interactionMode = req.body.interactionMode;
const selectedStyle = req.body.selectedStyle;
const messages = req.body.messages;

console.log("Interaction mode:", interactionMode);
console.log("Selected style:", selectedStyle);

let activeStylePrompt;
let activeStyle;

if (interactionMode === "manual") {
    if (selectedStyle === "supportive") {
        activeStylePrompt = supportivePrompt;
        activeStyle = "supportive";
    } 
    else if (selectedStyle === "directive") {
        activeStylePrompt = directivePrompt;
        activeStyle = "directive";
    } 
    else if (selectedStyle === "socratic") {
        activeStylePrompt = socraticPrompt;
        activeStyle = "socratic";
    } 
    else {
        return res.status(400).json({
            error: "Invalid manual interaction style."
        });
    }
}

console.log("Active style:", activeStyle);
