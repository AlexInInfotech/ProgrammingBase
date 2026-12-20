using Godot;
using System;
using System.Net.Sockets;

public partial class LockedDoor : Node3D, ILocked
{
    public string hoverText { get; set; } = "Запертая дверь";
    [Export] AnimationPlayer animation;
    [Export] string keyName;
    //[Export] string LockedDoorText = "Закрытая дверь";
    [Export] string UnlockedDoorText = "Взаимодействовать с дверью";
    [Export] string LockedDoorText = "Запертая дверь";
    public bool isLocked { get; set; } = true;
    bool isOpen = false;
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
            hoverText = LockedDoorText;
            return;
        }
        hoverText = UnlockedDoorText;
        if (isOpen)
            animation.PlayBackwards("Open");
        else
            animation.Play("Open");
        isOpen = !isOpen;
    }
}
