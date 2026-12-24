using Godot;
using System;

[GlobalClass]
public partial class MoveComponent : Node
{
    [Export] private CharacterBody3D _body;
    [Export] public float speed { get; set; } = 4.0f;

    public Vector3? target { get; set; }

    public override void _PhysicsProcess(double delta)
    {
        if (_body == null || target == null)
            return;
        Vector3 targetPos = new(target.Value.X, _body.GlobalPosition.Y, target.Value.Z);
        Vector3 direction = (targetPos - _body.GlobalPosition).Normalized();

        _body.Velocity = direction * speed;
        _body.MoveAndSlide();
    }
}