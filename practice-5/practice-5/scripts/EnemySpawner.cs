using Godot;
[GlobalClass]
public partial class EnemySpawner : Node2D
{
    private OrcBuilder orcBuilder = new OrcBuilder();
    private DragonBuilder dragonBuilder = new DragonBuilder();

    private Timer timer = new Timer();

    private RandomNumberGenerator random = new RandomNumberGenerator();
    [Export]private Godot.Collections.Array<EnemyBuilder> builders = new Godot.Collections.Array<EnemyBuilder>();
    [Export] private PackedScene enemyScene;

    public override void _Ready()
    {
        random.Randomize();
        timer.Autostart = true;
        timer.WaitTime = 1.0;
        timer.Timeout += onTimerTimeout;
        AddChild(timer);
        timer.Start();

        builders.Add(orcBuilder);
        builders.Add(dragonBuilder);
    }

    public EnemyData Construct(EnemyBuilder builder)
    {
        builder.BuildHp();
        builder.BuildDamage();
        builder.BuildSpeed();
        builder.BuildSprite();
        return builder.GetResult();
    }

    private void onTimerTimeout() { SpawnRandomEnemy(); }

    private void SpawnRandomEnemy()
    {
        GD.Print("Spawning random enemy!");
        int RandomIndex = random.RandiRange(0, builders.Count - 1);
        //Construct(builders[RandomIndex]);

        //EnemyData enemyData = builders[RandomIndex].getResult();

        Enemy enemy = (Enemy)enemyScene.Instantiate();
        enemy.SetEnemyData(Construct(builders[RandomIndex]));
        enemy.applyData();
        AddChild(enemy);
    }

}