using Godot;
using System;

public interface ILocked : IInterectable
{

    public bool isLocked { get; set; }
    public void TryOpen();
}
