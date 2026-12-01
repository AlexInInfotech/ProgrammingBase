using Godot;
using System;
[GlobalClass]
public partial class EnemyData : Resource
{
    [Export] public float Hp { get; set; }
    [Export] public float Damage { get; set; }
    [Export] public float Speed { get; set; }
    [Export] public Texture2D SpriteTexture { get; set; } 
    public void ApplyTo()
    {

    }
}