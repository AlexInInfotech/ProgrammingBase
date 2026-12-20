using Godot;

public partial class NoteManager : Node
{
    private static int _noteCount;
    private static Label _noteLabel;
    private static Control _winScreen;
    private static SceneTree _tree;

    public override void _Ready()
    {
        _tree = GetTree();
        _noteLabel = GetNode<Label>("LabelItemsNumber");
        _noteCount = 0;
        _noteLabel.Text = _noteCount.ToString() + "/8";
        _winScreen = GetNode<Control>("WinScreen");
        _winScreen.Visible = false;
    }

    public static void ShowWinScreen()
    {
        _winScreen.Visible = true;
        _tree.Paused = true; // Останавливаем игрока, Призрака и взаимодействия
        Input.MouseMode = Input.MouseModeEnum.Visible;

        // Таймер на 3 секунды, работающий даже во время паузы (processAlways: true)
        _tree.CreateTimer(3.0, processAlways: true).Timeout += () => _tree.Quit();
    }

    public static void NoteIsFound()
    {
        _noteCount++;
        _noteLabel.Text = _noteCount.ToString() + "/8";
        if (_noteCount >= 8)
            ShowWinScreen();
    }
}
