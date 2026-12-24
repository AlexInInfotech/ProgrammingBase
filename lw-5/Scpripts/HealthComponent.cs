using Godot;
using System;

[GlobalClass]
public partial class HealthComponent : Node
{
    [Export] public float maxHealth { get; set; } = 100f;
    [Export] private Label3D _stateLabel;
    public float currentHealth { get; private set; }

    public override void _Ready()
    {
        currentHealth = maxHealth;
        _stateLabel.Text = currentHealth.ToString();
    }

    public void TakeDamage(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        _stateLabel.Text = currentHealth.ToString();
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        _stateLabel.Text = currentHealth.ToString();
    }

}