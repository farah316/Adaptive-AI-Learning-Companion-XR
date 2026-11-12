
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TaskGuidanceManager : MonoBehaviour
{
    [System.Serializable]
    public class TaskData
    {
        [TextArea(6, 15)]
        public string taskText;
    }

    [Header("UI References")]
    public TMP_Text taskContentText;
    public Button previousButton;
    public Button nextButton;

    [Header("Task Activation")]
    public Button useThisTaskButton;
    public TMP_Text useThisTaskButtonText;

    [Header("Tasks")]
    public TaskData[] tasks;

    private int currentTaskIndex = 0;
    private int activeTaskIndex = -1;

    public bool HasActiveTask => activeTaskIndex >= 0;

    public int ActiveTaskIndex => activeTaskIndex;

    public string ActiveTaskContext =>
        HasActiveTask && tasks != null &&
        activeTaskIndex < tasks.Length
            ? tasks[activeTaskIndex].taskText
            : "";

    void Start()
    {
        previousButton.onClick.AddListener(ShowPreviousTask);
        nextButton.onClick.AddListener(ShowNextTask);

        useThisTaskButton.onClick.AddListener(ToggleCurrentTask);

        ShowTask();
    }

    public void ShowPreviousTask()
    {
        if (currentTaskIndex > 0)
        {
            currentTaskIndex--;
            ShowTask();
        }
    }

    public void ShowNextTask()
    {
        if (currentTaskIndex < tasks.Length - 1)
        {
            currentTaskIndex++;
            ShowTask();
        }
    }

    public void ToggleCurrentTask()
    {
        if (tasks == null || currentTaskIndex >= tasks.Length)
            return;

        if (activeTaskIndex == currentTaskIndex)
        {
            activeTaskIndex = -1;
            Debug.Log("Task deactivated. Free conversation enabled.");
        }
        else
        {
            activeTaskIndex = currentTaskIndex;
            Debug.Log("Task activated: " + activeTaskIndex);
        }

        UpdateTaskButton();
    }

    private void ShowTask()
    {
        if (tasks == null || tasks.Length == 0)
            return;

        taskContentText.text = tasks[currentTaskIndex].taskText;
        // Hide task activation button on the instruction page (index 0).
        if (useThisTaskButton != null)
        {
            useThisTaskButton.gameObject.SetActive(currentTaskIndex > 0);
        }

        previousButton.interactable = currentTaskIndex > 0;
        nextButton.interactable = currentTaskIndex < tasks.Length - 1;

        UpdateTaskButton();
    }

    private void UpdateTaskButton()
    {
        if (useThisTaskButtonText == null)
            return;

        useThisTaskButtonText.text =
            activeTaskIndex == currentTaskIndex
                ? "End This Task"
                : "Use This Task";
    }
}
