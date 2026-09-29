const express = require("express");

const app = express();
const PORT = 3000;

app.use(express.json());

app.get("/", (req, res) => {
    res.json({
        status: "ok",
        message: "XR Learning Companion backend is running."
    });
});

app.listen(PORT, () => {
    console.log(`XR Learning Companion backend running on port ${PORT}`);
});
