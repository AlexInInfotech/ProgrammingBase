using Godot;

[GlobalClass]
public partial class ChaseState : State
{
    [Export] private State _attackState;
    [Export] private State _patrolState;
    [Export] private Node3D _target;
    [Export] private MoveComponent _moveComp;
    [Export] private float _attackRadius = 1.5f;
    [Export] private float _loseTargetRadius = 12.0f;

    private CharacterBody3D _body;

    public override void Enter()
    {
        _body = _stateMachine.entity as CharacterBody3D;
        _moveComp.target = _target.GlobalPosition;// В отдельный метод, который управляет движением родителя, отправляем _target
    }

    public override void Process(double delta)
    {
        if (_body == null || _target == null)
        {
            return;
        }
        _moveComp.target = _target.GlobalPosition;
        float distanceToTarget = _body.GlobalPosition.DistanceTo(_target.GlobalPosition);

        if (distanceToTarget <= _attackRadius)
        {
            _stateMachine.ChangeState(_attackState);
            return;
        }

        if (distanceToTarget >= _loseTargetRadius)
        {
            _stateMachine.ChangeState(_patrolState);
        }
    }

    public override void Exit()
    {
        if (_body != null)
        {
            _body.Velocity = Vector3.Zero;
            _moveComp.target = null;// В отдельный метод, который управляет движением родителя, очищаем цель движения
        }
    }
}
