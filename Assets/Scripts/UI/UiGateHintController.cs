using UnityEngine;
using UnityEngine.UIElements;

public class UiGateHintController : MonoBehaviour
{
    [SerializeField] private string hasKeyText;
    [SerializeField] private string noKeyText;
    [SerializeField] private HintTrigger hintTrigger;
    [SerializeField] private PlayerStats playerStats;

    private VisualElement root;
    private Label hint;

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        hint = root.Q<Label>("HintLabel");

        root.style.display = DisplayStyle.None;

        hintTrigger.OnTrigger += OnTriggerFired;
    }

    private void OnDisable()
    {
        hintTrigger.OnTrigger -= OnTriggerFired;
    }

    private void OnTriggerFired(bool isInTriggerZone)
    {
        if (isInTriggerZone && hint != null)
        {
            if (playerStats.hasKey && !string.IsNullOrWhiteSpace(hasKeyText))
            {
                hint.text = hasKeyText;
            }
            else if (!playerStats.hasKey && !string.IsNullOrWhiteSpace(noKeyText))
            {
                hint.text = noKeyText;
            }

            root.style.display = DisplayStyle.Flex;
        }
        else if (!isInTriggerZone && root != null)
        {
            root.style.display = DisplayStyle.None;
        }
    }
}
