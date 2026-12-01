using Godot;
using static Godot.TextServer;

[GlobalClass]
public partial class Enemy : CharacterBody2D
{
    [Export] private EnemyData _data = new EnemyData();
    [Export] public Sprite2D Sprite { get; set; } // Ссылка на Node спрайта, настроенная в редакторе
    private RandomNumberGenerator random = new RandomNumberGenerator();
    private Timer timer = new Timer();

    private Vector2 _direction;

    public void SetEnemyData(EnemyData data)
    {
        _data = data;

        // Применяем параметры, которые построил Строитель
        if (Sprite != null && _data.SpriteTexture != null)
        {
            Sprite.Texture = _data.SpriteTexture;
            // Пример уменьшения масштаба на 20%, если спрайт слишком большой
            Sprite.Scale = new Vector2(0.2f, 0.2f);
        }

        // Рандомное направление движения для демонстрации (как на записи)
        _direction = new Vector2(GD.Randf() - 0.5f, GD.Randf() - 0.5f).Normalized();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_direction != Vector2.Zero)
        {
            Vector2 _v = Velocity;
            _v = _data.Speed * _direction;// * (float)delta;
            Velocity = _v;
            MoveAndSlide();
        }
    }

    public override void _Ready()
    {
        random.Randomize();
        AddChild(timer);
        timer.Autostart = true;
        timer.WaitTime = 10;
        timer.Timeout += onTimerTimeout;
        timer.Start();
    }

    public void applyData()
    {
        Sprite.Texture = _data.SpriteTexture;
        Sprite.Scale = new Vector2(0.2f, 0.2f);
        float randX = random.RandfRange(-1, 1);
        float randY = random.RandfRange(-1, 1);
        _direction = new Vector2(randX, randY);
        _direction = _direction.Normalized();
    }

    private void onTimerTimeout()
    {
        QueueFree();
    }

}
