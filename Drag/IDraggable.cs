using Godot;
using System;

namespace HeroBobbleLeague.Drag;

public interface IDraggable
{
    public bool HasValidLocation();
    public void Place(Vector3 pos);
    public void SetValidLocationVisual();
    public void SetInvalidLocationVisual();
}