using Godot;
using System;

[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    private Node3D parentNode => GetParent<Node3D>();
    [Export] public string PlayerGroup = "Player";
    [Export] public ShapeCast3D LineOfSightShape;

    public Node3D CurrentTarget { get; private set; }

    [Export] public MoveComponent moveComponent;

    private Godot.Collections.Array<Node3D> detectedBodies = new Godot.Collections.Array<Node3D>();

    public override void _Ready()
    {
        if (LineOfSightShape != null && parentNode is CollisionObject3D colParent)
        {
            LineOfSightShape.AddException(colParent);
        }

        if (this.GetNodeOrNull<CollisionShape3D>("CollisionShape3D") != null)
        {
            this.BodyEntered += OnBodyEntered;
            this.BodyExited += OnBodyExited;

            var overlappingBodies = GetOverlappingBodies();
            for (int i = 0; i < overlappingBodies.Count; i++)
                OnBodyEntered(overlappingBodies[i]);
        }
    }

    private void OnBodyEntered(Node3D body)
    {
        if (body == parentNode) return;

        bool isPlayer = body.IsInGroup(PlayerGroup);
        bool isDamageable = body is IDamagable;

        if ((isPlayer || isDamageable) && !detectedBodies.Contains(body))
        {
            detectedBodies.Add(body);
        }
    }

    private void OnBodyExited(Node3D body)
    {
        detectedBodies.Remove(body);
    }

    public override void _PhysicsProcess(double delta)
    {
        Node3D visiblePlayer = null;
        Node3D closestDamageable = null;
        float closestDamageableDist = float.MaxValue;

        for (int i = detectedBodies.Count - 1; i >= 0; i--)
        {
            if (!IsInstanceValid(detectedBodies[i]))
            {
                detectedBodies.RemoveAt(i);
                continue;
            }

            Node3D candidate = detectedBodies[i];

            if (!HasLineOfSight(candidate))
                continue;

            if (candidate.IsInGroup(PlayerGroup))
            {
                visiblePlayer = candidate;
            }
            else if (candidate is IDamagable)
            {
                float dist = GlobalPosition.DistanceTo(candidate.GlobalPosition);
                if (dist < closestDamageableDist)
                {
                    closestDamageableDist = dist;
                    closestDamageable = candidate;
                }
            }
        }

        CurrentTarget = visiblePlayer ?? closestDamageable;

        if (moveComponent != null)
            moveComponent.SetTarget(CurrentTarget);
    }

    private bool HasLineOfSight(Node3D targetBody)
    {
        if (LineOfSightShape == null) return false;

        // Берём X и Z цели, а высоту Y ставим такую же, как у самого луча (горизонтальный выстрел на уровне груди),
        Vector3 targetPoint = targetBody.GlobalPosition + Vector3.Up * 1.0f;
        if (targetBody.IsInGroup(PlayerGroup))
        {
            targetPoint.Y = LineOfSightShape.GlobalPosition.Y;
        }

        LineOfSightShape.TargetPosition = LineOfSightShape.ToLocal(targetPoint);
        LineOfSightShape.ForceShapecastUpdate();

        if (LineOfSightShape.IsColliding())
        {
            var collider = LineOfSightShape.GetCollider(0) as Node;
            return collider == targetBody;
        }

        return false;
    }


}
