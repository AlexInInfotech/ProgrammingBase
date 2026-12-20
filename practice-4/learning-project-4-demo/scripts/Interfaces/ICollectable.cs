using Godot;
using System;

public interface ICollectable : IInterectable
{
	public string name {  get;  set; }
	void Collect() { }
}
