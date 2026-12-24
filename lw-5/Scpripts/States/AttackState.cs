using Godot;

[GlobalClass]
public partial class AttackState : State
{
    [Export] private State _chaseState;
    [Export] private State _retreatState;
    [Export] private Node3D _target;
    [Export] HealthComponent _healthComp;
    [Export] private float _attackRadius = 1.5f;
    [Export] private float _minHealth = 10f;
    [Export] private float _attackCooldown = 1.0f;

    private CharacterBody3D _body;
    private double _attackTimer;

    public override void Enter()
    {
        _body = _stateMachine.entity as CharacterBody3D;
        _attackTimer = 0;
    }

    public override void Process(double delta)
    {
        if (_body == null || _target == null)
        {
            return;
        }

        if (_healthComp.currentHealth < _minHealth)
        {
            _stateMachine.ChangeState(_retreatState);
            return;
        }

        float distanceToTarget = _body.GlobalPosition.DistanceTo(_target.GlobalPosition);
        if (distanceToTarget > _attackRadius)
        {
            _stateMachine.ChangeState(_chaseState);
            return;
        }

        _attackTimer += delta;
        if (_attackTimer >= _attackCooldown)
        {
            _attackTimer = 0;
            // Атакуем _target через отдельный компонент атаки
            _healthComp.TakeDamage(10f);//пока так чтобы суметь проследить изменение состояния
        }
    }

    public override void Exit()
    {
        if (_body != null)
        {
            _body.Velocity = Vector3.Zero;
        }
    }
}
