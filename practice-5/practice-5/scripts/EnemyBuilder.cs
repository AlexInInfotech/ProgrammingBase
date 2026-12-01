using Godot;
using System;

public abstract partial class EnemyBuilder : Node
{
    // Защищенное поле продукта, к которому имеют доступ наследники
    protected EnemyData product = new EnemyData();

    public abstract void BuildHp();
    public abstract void BuildDamage();
    public abstract void BuildSpeed();
    public abstract void BuildSprite();

    // Метод получения итогового результата
    public EnemyData GetResult()
    {
        return product;
    }
}
