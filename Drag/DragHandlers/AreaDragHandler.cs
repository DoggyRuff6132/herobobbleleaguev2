using Godot;
using System;

namespace HeroBobbleLeague.Drag;

public abstract partial class AreaDragHandler : BaseDragHandler
{
    protected BoardUnit _unit => GetParent() as BoardUnit;
    [Export] CollisionObject3D dragBox;
    protected bool _mouse_entered {get; private set;}= false;
    protected bool _pressed {get; private set;}= false;

    public override void _Ready()
    {
        base._Ready();
        dragBox.Connect("mouse_entered", new Callable(this, nameof(_onMouseEntered)));
        dragBox.Connect("mouse_exited", new Callable(this, nameof(_onMouseExited)));
        _unit.AbilityTargetLocationSet += _setVisual;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        base._UnhandledInput(@event);
        if (!active) return;
        if (_activeDragHandler != null) return;
        if (!_mouse_entered) return;
        if (@event is InputEventMouseButton mb_event) //Handle all mouse inputs
        {
            if (mb_event.ButtonIndex == dragMouseButton) // Left click
            {
                if (mb_event.Pressed) //just pressed
                {
                    _pressed = true;
                } else if (!mb_event.Pressed) //just released
                {
                    if (_mouse_entered && _pressed)
                    {
                        _cancel();
                        _unit.FlipAbilityTap();
                    }
                    _pressed = false;
                }
            }
        }
    }

    protected virtual void _onMouseEntered()
    {
        _mouse_entered = true;
        _pressed = false;
    }
    
    protected virtual void _onMouseExited()
    {
        _mouse_entered = false;
        if (_pressed)
        {
            _beginDragging();
            _pressed = false;
        }
    }

    protected override void _beginDragging()
    {
        base._beginDragging();
        _unit.SetAbilityTap(false);
    }

    protected abstract void _setVisual(Vector3? loc);
}
