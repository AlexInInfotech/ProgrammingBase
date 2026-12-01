using Godot;
using System;


[GlobalClass]
public partial class OrcBuilder : EnemyBuilder
{
    public override void BuildHp() => product.Hp = 100f;
    public override void BuildDamage() => product.Damage = 15f;
    public override void BuildSpeed() => product.Speed = 200f;
    public override void BuildSprite()
    {
        // Загрузка текстуры орка из ресурсов проекта
        product.SpriteTexture = GD.Load<Texture2D>("res://Sprites/orc.png");//FIXXX
    }
}
