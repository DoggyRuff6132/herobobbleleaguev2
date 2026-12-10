using Godot;
using System;

namespace HeroBobbleLeague.Hover;

public interface IHover
{
    public bool CanPlace();
    public void Place(Vector3 pos);
    public void SetValidLocationVisual();
    public void SetInvalidLocationVisual();
}