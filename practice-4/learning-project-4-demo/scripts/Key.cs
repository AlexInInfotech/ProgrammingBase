using Godot;
using System;

public partial class Key : StaticBody3D, ICollectable
{
    [Export] public string name { get; set; }
    public string hoverText { get; set; }
    public override void _Ready()
    {
        hoverText = "Подобрать " + name;
    }
    public void Interact()
    {
        QueueFree();
    }
}
