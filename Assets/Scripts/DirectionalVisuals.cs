using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum FacingDirection { Down, Up, Left, Right }

public class DirectionalVisuals : MonoBehaviour
{
    [Header("Fallback Static Sprites")]
    [SerializeField] private Sprite downSprite;
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;
    [SerializeField] private bool flipLeftForRight = false;

    [Header("Motion Detection")]
    [Tooltip("Minimum movement per frame to count as moving.")]
    [SerializeField] private float moveThreshold = 0.0001f;

    [Header("Inputs")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    private Vector3 lastPosition;

    public FacingDirection CurrentFacing { get; private set; } = FacingDirection.Down;
    public bool IsMoving { get; private set; }

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        lastPosition = transform.position;
        ApplyVisuals();
    }

    private void LateUpdate()
    {
        Vector3 delta = transform.position - lastPosition;
        lastPosition = transform.position;
        UpdateDirection(delta);
    }

    private void UpdateDirection(Vector2 direction)
    {
        IsMoving = direction.sqrMagnitude >= moveThreshold * moveThreshold;

        if (IsMoving)
        {
            if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            {
                CurrentFacing = direction.x > 0 ? FacingDirection.Right : FacingDirection.Left;
            }
            else
            {
                CurrentFacing = direction.y > 0 ? FacingDirection.Up : FacingDirection.Down;
            }
        }

        ApplyVisuals();
    }

    private void ApplyVisuals()
    {
        // If there is an animator, let it handle the sprites via blend trees.
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            Vector2 facingVector = CurrentFacing switch
            {
                FacingDirection.Up => Vector2.up,
                FacingDirection.Left => Vector2.left,
                FacingDirection.Right => Vector2.right,
                _ => Vector2.down
            };

            animator.SetFloat(MoveXHash, facingVector.x);
            animator.SetFloat(MoveYHash, facingVector.y);
            animator.SetBool(IsMovingHash, IsMoving);
            return;
        }

        if (spriteRenderer == null)
        {
            return;
        }

        // If we have no animator, swap sprites directly.
        spriteRenderer.sprite = CurrentFacing switch
        {
            FacingDirection.Up => upSprite,
            FacingDirection.Left => leftSprite,
            FacingDirection.Right => rightSprite,
            _ => downSprite
        };

        // Might not need it, as I have sprites for both directions.
        spriteRenderer.flipX = flipLeftForRight && CurrentFacing == FacingDirection.Right;
    }
}
