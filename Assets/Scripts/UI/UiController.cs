using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class UiController : MonoBehaviour
{
    [SerializeField] private PlayerMechanics mechanics;
    [SerializeField] private TaskHandler taskHandler;
    private VisualElement braveryBarFill;
    private Label currentTask;
    private Coroutine typingCoroutine;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        braveryBarFill = root.Q<VisualElement>("BraveryBarFill");
        currentTask = root.Q<Label>("CurrentTask");

        mechanics.notifyBraveryUpdate += UpdateBraveryBar;
        taskHandler.taskUpdated += UpdateCurrentTask;
    }

    private void OnDisable()
    {
        mechanics.notifyBraveryUpdate -= UpdateBraveryBar;
        taskHandler.taskUpdated -= UpdateCurrentTask;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
    }

    private void UpdateBraveryBar(float currentBraveryNormalized)
    {
        braveryBarFill.style.width = Length.Percent(Mathf.Clamp01(currentBraveryNormalized) * 100f);
    }

    private void UpdateCurrentTask(string taskText)
    {
        // Stop animation if its still running.
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeTask(taskText));
    }

    private IEnumerator TypeTask(string text)
    {
        currentTask.text = string.Empty;

        foreach (char character in text)
        {
            currentTask.text += character;
            yield return new WaitForSeconds(0.04f);
        }

        typingCoroutine = null;
    }
}
