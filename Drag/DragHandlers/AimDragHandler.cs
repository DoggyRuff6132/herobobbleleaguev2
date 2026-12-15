using Godot;
using System;

namespace HeroBobbleLeague.Drag;

public partial class AimDragHandler : BaseDragHandler
{
    private BoardUnit _unit => GetParent() as BoardUnit;
    [Export] Node3D arrow;
    [Export] CollisionObject3D dragBox;
    [Export] float radius = 1.5f;
    bool mouse_entered = false;

    public override void _Ready()
    {
        dragBox.Connect("mouse_entered", new Callable(this, nameof(_onMouseEntered)));
        dragBox.Connect("mouse_exited", new Callable(this, nameof(_onMouseExited)));
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        base._UnhandledInput(@event);
        if (!active) return;
        if (_activeDragHandler != null) return;

        if (!mouse_entered) return;
        if (@event is InputEventMouseButton mb_event) //Handle all mouse inputs
        {
            if (mb_event.ButtonIndex == dragMouseButton)
            {
                if (mb_event.Pressed) //just pressed
                {
                    _beginDragging();
                } else
                {
                    _unit.FlipAbilityTap();
                }
            }
        }
    }

    private void _onMouseEntered()
    {
        mouse_entered = true;
    }
    
    private void _onMouseExited()
    {
        mouse_entered = false;
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (_activeDragHandler == this)
        {
            Vector3 loc = Vector3.Zero;
            _setArrowVisual(ref loc);
        }
    }

    protected override void _beginDragging()
    {
        base._beginDragging();
        if (_dragObject != null)
        {
            _unit.SetAbilityTap(false);
        }
    }


    protected override void _completeDrag()
    {
        Vector3 dir = Vector3.Zero;
        _setArrowVisual(ref dir);
        _unit.SetAbilityTargetLocation(dir);
    }

    private void _setArrowVisual(ref Vector3 loc)
    {
        arrow.Show();
        arrow.LookAt(_dragObject.GlobalPosition);
        loc = _dragObject.GlobalPosition;
    }
}
