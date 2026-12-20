using Godot;
using System;
[GlobalClass]
public partial class LockedBook : StaticBody3D, IReadable, ILocked
{
    public string hoverText { get; set; } = "Книга закрыта на ключ";
    [Export] string text;
    [Export] CanvasLayer layer;
    [Export] string keyName;
    [Export] string UnlockedText = "Прочитать книгу";
    [Export] string LockedText = "Книга закрыта на ключ";
    public bool isOpen { get; private set; } = false;
    public bool isLocked { get; set; } = true;
    public void TryOpen()
    {
        if (Player.IsItemInInventory(keyName))
            isLocked = false;
    }
    public void Interact()
    {
        TryOpen();
        if (isLocked)
        {
            hoverText = LockedText;
            return;
        }
        hoverText = UnlockedText;
        if (!isOpen)
            Open();
        else
            Close();
        isOpen = !isOpen;
    }
    public void Open()
    {
        if (layer != null)
            layer.Visible = true;
        RichTextLabel label = layer.GetNode<RichTextLabel>("RichTextLabel");
        label.Text = text;
    }
    public void Close() { layer.Visible = false; }

}
