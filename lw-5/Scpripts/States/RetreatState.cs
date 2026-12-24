using Godot;
using System;

[GlobalClass]
public partial class RetreatState : State
{
    [Export] State _exitState;
    [Export] private Node3D _target;//пока таргетом пусть будет одна сущность
    [Export] private MoveComponent _moveComp;
    [Export] private float _retreatRadius = 1f;
    private CharacterBody3D _body;
    Vector3 _retreatPosition;
    public override void Enter()
    {
        _body = _stateMachine.entity as CharacterBody3D;

        _retreatPosition = _body.GlobalPosition + new Vector3(0, 0f, _retreatRadius);
        _moveComp.target = _retreatPosition;//В отдельный метод который управляет движением родителя отправляем _retreatPosition куда двигаться
    }
    public override void Process(double delta)
    {
        if (_body == null || _target == null)
        {
            return;
        }

        _retreatPosition = _body.GlobalPosition + new Vector3(0, 0f, _retreatRadius);
        _moveComp.target = _retreatPosition;//В отдельный метод который управляет движением родителя отправляем _retreatPosition куда двигаться


        float distanceToTarget = _body.GlobalPosition.DistanceTo(_target.GlobalPosition);
        if (distanceToTarget > _retreatRadius)
        {
            _stateMachine.ChangeState(_exitState);//заменяем на восстановление
        }
    }

    public override void Exit()
    {
        if (_body != null)
        {
            _body.Velocity = Vector3.Zero;
            _moveComp.target = null;//В отдельный метод который управляет движением родителя удаляем таргет
        }
    }
}
