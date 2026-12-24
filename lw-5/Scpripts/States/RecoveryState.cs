using Godot;

[GlobalClass]
public partial class RecoveryState : State
{
    [Export] private State _exitState;
    [Export] HealthComponent _healthComp;
    [Export] private float _healthPerSecond = 1f;
    [Export] private float _tickInterval = 1f;

    private double _timer;

    public override void Enter()
    {
        _timer = 0;
    }

    public override void Process(double delta)
    {
        _timer += delta;

        if (_timer >= _tickInterval)
        {
            _timer -= _tickInterval;
            _healthComp.Heal(_healthPerSecond);
        }

        if (_healthComp.currentHealth >= _healthComp.maxHealth)
        {
            _stateMachine.ChangeState(_exitState);
        }
    }

}
