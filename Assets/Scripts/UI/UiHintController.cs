using UnityEngine;
using UnityEngine.UIElements;

public class UiHintController : MonoBehaviour
{
    [SerializeField] private string labelText;
    [SerializeField] private HintTrigger hintTrigger;

    private VisualElement root;
    private Label hint;


    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        hint = root.Q<Label>("HintLabel");

        hintTrigger.OnTrigger += OnTriggerFired;
    }

    private void OnDisable()
    {
        hintTrigger.OnTrigger -= OnTriggerFired;
    }

    private void OnTriggerFired(bool isInTriggerZone)
    {
        if (isInTriggerZone && hint != null && !string.IsNullOrWhiteSpace(labelText))
        {
            hint.text = labelText;
            root.style.display = DisplayStyle.Flex;
        }
        else if (!isInTriggerZone && root != null)
        {
            root.style.display = DisplayStyle.None;
        }
    }
}
