using UnityEngine;
using UnityEngine.UIElements;

public class UiController : MonoBehaviour
{
    [SerializeField] private PlayerMechanics mechanics;
    private VisualElement braveryBarFill;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        braveryBarFill = root.Q<VisualElement>("BraveryBarFill");

        Debug.Log($"BraveryBarFill found: {braveryBarFill != null}");
        Debug.Log($"PlayerMechanics assigned: {mechanics != null}");

        mechanics.notifyBraveryUpdate += UpdateBraveryBar;
    }

    private void OnDisable()
    {
        mechanics.notifyBraveryUpdate -= UpdateBraveryBar;
    }

    private void UpdateBraveryBar(float currentBraveryNormalized)
    {
        Debug.Log($"UI received bravery: {currentBraveryNormalized}");
        braveryBarFill.style.width = Length.Percent(Mathf.Clamp01(currentBraveryNormalized) * 100f);
    }
}
