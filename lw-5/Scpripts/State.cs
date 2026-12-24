using Godot;
using System;

public abstract partial class State:Node
{
    protected StateMachine _stateMachine;
    public void Initialize(StateMachine stateMachine)
    {
        _stateMachine = stateMachine;

    }
    public virtual void Enter()
    {
    }
    public virtual void Process(double delta)
    {
    }

    public virtual void Exit()
    {
    }

}
