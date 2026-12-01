using Godot;
using System;

[GlobalClass]
public partial class DragonBuilder : EnemyBuilder
{
    public override void BuildHp() => product.Hp = 500f;
    public override void BuildDamage() => product.Damage = 50f;
    public override void BuildSpeed() => product.Speed = 100f;
    public override void BuildSprite()
    {
        product.SpriteTexture = GD.Load<Texture2D>("res://Sprites/dragon.png");
    }
}