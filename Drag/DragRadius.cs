using Godot;
using HeroBobbleLeague.Drag;
using System;

public partial class DragRadius : Node3D, IDraggable
{
    public void SetRadius(float val)
    {
        Scale = Vector3.One * val;
    }

    public bool HasValidLocation()
    {
        return true;
    }

    public void Place(Vector3 pos)
    {
        return;
    }

    public void SetInvalidLocationVisual() {}

    public void SetValidLocationVisual() {}

}
