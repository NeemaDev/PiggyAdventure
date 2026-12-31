using UnityEngine;

public class DirectionalRigAnimator : MonoBehaviour
{
    private static readonly int moveXHash = Animator.StringToHash("MoveX");
    private static readonly int moveYHash = Animator.StringToHash("MoveY");
    private static readonly int isMovingHash = Animator.StringToHash("IsMoving");

    [SerializeField] private Animator frontAnimator;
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
        Debug.Log($"Received ismoving: {isMoving} and direction {direction}");
        Vector2 facingVector = Vector2.down;
        Animator newAnimator = direction switch
        {
            FacingDirection.Down => frontAnimator,
            _ => frontAnimator
        };

        if (activeAnimator != newAnimator)
        {
            if (activeAnimator != null)
            {
                activeAnimator.gameObject.SetActive(false);
            }

            newAnimator.gameObject.SetActive(true);
            activeAnimator = newAnimator;

        }

        activeAnimator.GetComponent<Animator>().SetBool(isMovingHash, isMoving);
        //     animator.SetFloat(MoveXHash, facingVector.x);
    }
}
