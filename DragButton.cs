using Godot;
using System;

public partial class DragButton : Button
{
    DragHandler _dragHandler;
    [Export] PackedScene prefab;

    public override void _Ready()
    {
        _dragHandler = GetTree().GetFirstNodeInGroup("DragHandler") as DragHandler;
        ButtonUp += _onButtonUp;
        MouseEntered += _onMouseEntered;
        MouseExited += _onMouseExited;
    }

    private void _onButtonUp()
    {
        _dragHandler.TryPlaceUnit();
    }

    private void _onMouseEntered()
    {
        _dragHandler.CancelHover();
    }
    private void _onMouseExited()
    {
        if (ButtonPressed && Input.IsMouseButtonPressed(MouseButton.Left))
        {
            Select();
        }
    }

    public void Select()
    {
        _dragHandler.SetSpawn(prefab);
        _dragHandler.Hover();
    }
}
