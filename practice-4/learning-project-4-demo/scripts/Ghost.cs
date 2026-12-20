using Godot;
using System;

public partial class Ghost : CharacterBody3D, IDamagable
{

    [Export] public MoveComponent moveComp;
    [Export] public VisibilityComponent visibilityComp;
    [Export] public MeshInstance3D ghostMesh;
    private StandardMaterial3D _material;

    [Export] public Area3D attackArea;
    [Export] public Marker3D[] patrolPoints;

    [Export] public float damage = 10f;
    [Export] public float attackDelay = 1f;
    [Export] public float slowMultiplier = 0.4f;
    [Export] public float slowDuration = 3.0f;

    private float _baseSpeed;
    private Marker3D _currentPoint;

    public override void _Ready()
    {
        _baseSpeed = moveComp.speed;
        attackArea.BodyEntered += OnContact;
        if (ghostMesh != null)
            _material = ghostMesh.GetActiveMaterial(0) as StandardMaterial3D;

        SetAlwaysVisible();

    }

    public override void _PhysicsProcess(double delta)
    {
        // Если никого не видим — идём к случайной точке
        if (visibilityComp.CurrentTarget == null && patrolPoints.Length > 0)
        {
            if (_currentPoint == null || GlobalPosition.DistanceTo(_currentPoint.GlobalPosition) < 1.0f)
                _currentPoint = patrolPoints[GD.Randi() % patrolPoints.Length];

            moveComp.SetTarget(_currentPoint);
        }
    }

    public void TakeDamage(float damage) // Замедление вместо смерти
    {
        moveComp.speed = _baseSpeed * slowMultiplier;
        GetTree().CreateTimer(slowDuration).Timeout += () => moveComp.speed = _baseSpeed;
    }

    private void OnContact(Node3D body)
    {
        if (body.IsInGroup("Player"))
        {
            GetTree().Quit();
        }
        else if (body is IDamagable prop && body != this)
        {
            GetTree().CreateTimer(attackDelay).Timeout += () => { prop.ReceiveDamage(damage); }; // Ломает мебель с  таймером
        }
    }
    public void SetAlwaysVisible()
    {
        if (_material != null)
            _material.NoDepthTest = true;
    }

    public void SetHidden()
    {
        if (_material != null)
            _material.NoDepthTest = false;
    }

}