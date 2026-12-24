using Godot;
using System;
using System.Collections.Generic;
[GlobalClass]

public partial class StateMachine : Node
{
    [Export] public Node3D entity;
    [Export] private Label3D _stateLabel;
    private List<State> _states = new();
    public State currentState { get; private set; }
    public override void _Ready()
    {
        _states.Clear();

        foreach (Node child in GetChildren())
        {
            if (child is State state)
            {
                state.Initialize(this);
                _states.Add(state);
            }
        }
        if (_states.Count > 0)
            ChangeState(_states[0]);
    }
    public override void _Process(double delta)
    {
        currentState?.Process(delta);
    }
    public void ChangeState(State state)
    {
        if (state == null || state == currentState || !_states.Contains(state))
        {
            return;
        }

        currentState?.Exit();
        currentState = state;
        currentState.Enter();
        _stateLabel.Text = currentState.Name;
    }
}
