using System;
using UnityEngine;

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

    private Vector3 lastPosition;
    private FacingDirection currentFacing = FacingDirection.Down;
    private bool isMoving = false;

    public event Action<bool, FacingDirection> OnVisualStateChanged;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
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
        bool wasMoving = isMoving;
        FacingDirection previousDirection = currentFacing;
        isMoving = direction.sqrMagnitude >= moveThreshold * moveThreshold;

        if (isMoving)
        {
            if (Mathf.Abs(direction.x) >= Mathf.Abs(direction.y))
            {
                currentFacing = direction.x > 0 ? FacingDirection.Right : FacingDirection.Left;
            }
            else
            {
                currentFacing = direction.y > 0 ? FacingDirection.Up : FacingDirection.Down;
            }

        }

        if (wasMoving != isMoving || previousDirection != currentFacing)
        {
            OnVisualStateChanged?.Invoke(isMoving, currentFacing);
            ApplyVisuals();
        }
    }

    private void ApplyVisuals()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        // If we have no animator, swap sprites directly.
        spriteRenderer.sprite = currentFacing switch
        {
            FacingDirection.Up => upSprite,
            FacingDirection.Left => leftSprite,
            FacingDirection.Right => rightSprite,
            _ => downSprite
        };

        // Might not need it, as I have sprites for both directions.
        spriteRenderer.flipX = flipLeftForRight && currentFacing == FacingDirection.Right;
    }
}
