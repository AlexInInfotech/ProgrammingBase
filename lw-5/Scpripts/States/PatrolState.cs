using Godot;

[GlobalClass]
public partial class PatrolState : State
{
    [Export] private State _exitState;
    [Export] private Node3D _target;
    [Export] private Node3D[] _patrolPoints;
    [Export] private MoveComponent _moveComp;
    [Export] private float _detectionRadius = 8.0f;
    [Export] private float _reachDistance = 1.0f;

    private CharacterBody3D _body;
    private int _currentIndex = 0;

    public override void Enter()
    {
        _body = _stateMachine.entity as CharacterBody3D;
        _currentIndex = GD.RandRange(0, _patrolPoints.Length - 1);
        _moveComp.target = _patrolPoints[_currentIndex].GlobalPosition;
    }

    public override void Process(double delta)
    {
        if (_body == null || _target == null)
            return;
        
        if (_body.GlobalPosition.DistanceTo(_patrolPoints[_currentIndex].GlobalPosition) <= _reachDistance)
            SelectNextPatrolPoint();

        float distanceToTarget = _body.GlobalPosition.DistanceTo(_target.GlobalPosition);
        if (distanceToTarget <= _detectionRadius)
            _stateMachine.ChangeState(_exitState);
    }

    public override void Exit()
    {
        if (_body != null)
        {
            _body.Velocity = Vector3.Zero;
            _moveComp.target = null;// В отдельный метод, который управляет движением родителя, очищаем цель движения
        }
    }

    private void SelectNextPatrolPoint()
    {
        _currentIndex = (_currentIndex+1) % _patrolPoints.Length;
        _moveComp.target = _patrolPoints[_currentIndex].GlobalPosition;// В отдельный метод, который управляет движением родителя, отправляем _currentPatrolPoint
    }
}
