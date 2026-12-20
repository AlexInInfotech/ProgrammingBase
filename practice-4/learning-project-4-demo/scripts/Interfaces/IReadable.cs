using Godot;
using System;

public interface IReadable : IInterectable
{
    bool isOpen { get; }
    void Open() { }
	void Close() { }
}
