using UnityEngine;

public class DirectionalRigAnimator : MonoBehaviour
{
    private static readonly int isMovingHash = Animator.StringToHash("isMoving");

    [SerializeField] private Animator frontAnimator;
    [SerializeField] private Animator backAnimator;
    [SerializeField] private Animator sideAnimator;
    [SerializeField] private DirectionalVisuals movementTracker;

    private Animator activeAnimator;

    private void OnEnable()
    {
        movementTracker.OnVisualStateChanged += ChangeVisuals;
        ChangeVisuals(false, FacingDirection.Down);
    }

    private void OnDisable()
    {
        movementTracker.OnVisualStateChanged -= ChangeVisuals;
    }

    private void ChangeVisuals(bool isMoving, FacingDirection direction)
    {
        Animator newAnimator = direction switch
        {
            FacingDirection.Down => frontAnimator,
            FacingDirection.Up => backAnimator,
            FacingDirection.Left => sideAnimator,
            FacingDirection.Right => sideAnimator,
            _ => frontAnimator
        };

        // If facing right, flip the gameobject.
        if (direction == FacingDirection.Left || direction == FacingDirection.Right)
        {
            Transform newObjTransform = newAnimator.transform;
            Vector3 scale = newObjTransform.localScale;
            scale.x = Mathf.Abs(scale.x) * (direction == FacingDirection.Right ? -1f : 1f);

            newObjTransform.localScale = scale;
        }

        if (activeAnimator != newAnimator)
        {
            if (activeAnimator != null)
            {
                activeAnimator.gameObject.SetActive(false);
            }

            newAnimator.gameObject.SetActive(true);
            activeAnimator = newAnimator;

        }

        activeAnimator.SetBool(isMovingHash, isMoving);
    }
}
