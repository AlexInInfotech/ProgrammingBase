using Godot;
using System;

public interface IDamagable 
{
	void ReceiveDamage(float damage) { }
	void Die() { }
}
