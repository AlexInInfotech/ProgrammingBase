using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class Player : CharacterBody3D
{
    private float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    [Export] private float Speed = 5.0f;
    [Export] private float MouseSensitivity = 0.002f;

    //private Godot.Collections.Array<Node> Inventory = new Godot.Collections.Array<Node>();

    [Export] float damage = 10f;
    private static Label label;
    bool isLocked = false;
    private static List<string> invetory = new List<string>();
    public static bool IsItemInInventory(string name)
    {
        return invetory.Contains(name);
    }
    public override void _Ready()
    {
        invetory.Clear();
        Input.MouseMode = Input.MouseModeEnum.Captured;
        label= GetNode<Label>("CanvasLayer/CameraLabel");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;
        velocity.Y -= gravity * (float)delta;

        Vector2 input = Input.GetVector("left", "right", "forward", "backward");
        Vector3 movementDirection = Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = movementDirection.X * Speed;
        velocity.Z = movementDirection.Z * Speed;
        if (isLocked)
            velocity = Vector3.Zero;
        Velocity = velocity;
        MoveAndSlide();
    }
    Node collider;
    IInterectable interactable;
    IDamagable damagable;
    public override void _Process(double delta)
    {
        RayCast3D rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
        rayCast.ForceRaycastUpdate();

        // Сбрасываем предыдущие цели каждый кадр перед проверкой
        collider = rayCast.GetCollider() as Node;
        damagable = null;
        interactable = null;

        if (collider != null)
        {
            // Ищем IDamagable на самом объекте или на его родителе (как у мебели)
            damagable = collider as IDamagable ?? collider.GetParentOfType<IDamagable>();

            // Ищем IInterectable на самом объекте или на его родителе
            interactable = collider as IInterectable ?? collider.GetParentOfType<IInterectable>();
        }

        // Выводим подсказку только если навели на интерактивный объект (и ничего не читаем)
        if (interactable != null && !isLocked)
            PrintText(interactable.hoverText);
        else
            PrintText("");
    }

    public static void PrintText(string text)
    {
        label.Text = text;
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion && !isLocked)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            Camera3D camera = GetNode<Camera3D>("Camera3D");
            camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
            Vector3 cameraRotation = camera.Rotation;
            cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
            camera.Rotation = cameraRotation;
        }
        if (@event.IsActionPressed("quit"))
        {
            GetTree().Quit();
        }
        if (collider != null)
        {
            if (interactable != null && @event.IsActionPressed("interact"))
            {
                interactable.Interact();
                if (interactable is IReadable readable)
                    isLocked = readable.isOpen;
                if (interactable is ICollectable collectable)
                    invetory.Add(collectable.name);
                //    Inventory.Add(interactable as Node);
            }
            if (@event.IsActionPressed("attack") && damagable != null && !isLocked)
            {
                damagable.ReceiveDamage(damage);
            }
        }
    }
}
