using Godot;
using System;

namespace HeroBobbleLeague.Drag;

/// <summary>
/// A draggable object that you only use for its readable position.
/// </summary>
public partial class EmptyDraggable : Node3D, IDraggable
{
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