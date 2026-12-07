using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    private Rigidbody2D _rb;
    private List<Vector2> _directions = new List<Vector2>() { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
    private Vector2 _spawn;
    private Vector2 _turnAroundPoint;
    private EnemyStats _stats;
    private IEnemyState currentState;

    public Rigidbody2D RigidBody => _rb;
    public LayerMask WallLayer;
    public Vector2 DestinationPoint => _turnAroundPoint;
    public Vector2 Spawn => _spawn;
    public float Speed => _stats.Speed;

    private void Awake()
    {
        _stats = GetComponentInParent<EnemyStats>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _spawn = gameObject.transform.position;
        CalculateTarget(_spawn);

        ChangeState(new PatrolState());
    }

    private void FixedUpdate()
    {
        currentState?.Execute(this);
    }

    private void CalculateTarget(Vector2 spawn)
    {
        Vector2 bestTarget = Vector2.zero;
        float bestTargetDistance = 0f;

        foreach (Vector2 direction in _directions)
        {
            RaycastHit2D hit = Physics2D.Raycast(spawn, direction, Mathf.Infinity, WallLayer);

            if (hit.distance > bestTargetDistance)
            {
                bestTarget = hit.point + (hit.normal * 0.5f);
                bestTargetDistance = hit.distance;
            }
        }

        _turnAroundPoint = bestTarget;
    }

    private void ChangeState(IEnemyState state)
    {
        currentState?.Exit(this);
        currentState = state;
        currentState?.Enter(this);
    }
}
