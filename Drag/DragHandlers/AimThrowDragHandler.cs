using Godot;
using System;

namespace HeroBobbleLeague.Drag;

public partial class AimThrowDragHandler : BaseDragHandler
{
    private BoardUnit _unit => GetParent() as BoardUnit;
    [Export] Path3D path;
    [Export] Node3D pathHolder;
    [Export] CollisionObject3D dragBox;
    bool _mouse_entered = false;
    bool _pressed = false;
    [Export] private float radius = 1;
    [Export] public DragRadius radiusObject;

    public override void _Ready()
    {
        dragBox.Connect("mouse_entered", new Callable(this, nameof(_onMouseEntered)));
        dragBox.Connect("mouse_exited", new Callable(this, nameof(_onMouseExited)));
        
        Curve3D curve = new Curve3D();
        curve.AddPoint(Vector3.Zero);
        curve.AddPoint(Vector3.Up);
        path.Curve = curve;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        base._UnhandledInput(@event);
        if (!active) return;
        if (_activeDragHandler != null) return;
        if (@event.IsActionPressed("cancel"))
        {
            _resetVisual();
        }  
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
                        _unit.FlipAbilityTap();
                        _resetVisual();
                    }
                    _pressed = false;
                }
            }
        }
    }

    private void _onMouseEntered()
    {
        _mouse_entered = true;
        _pressed = false;
    }
    
    private void _onMouseExited()
    {
        _mouse_entered = false;
        if (_pressed)
        {
            _beginDragging();
            _unit.SetAbilityTap(false);
            _pressed = false;
        }
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (_activeDragHandler == this)
        {
            Vector3 loc = Vector3.Zero;
            _setVisual(ref loc);
        }
        if (_unit.m_isAbilityTapped)
        {
            radiusObject.Hide();
        }
    }

    protected override void _beginDragging()
    {
        base._beginDragging();
        radiusObject.Hide();
        _dragObject.Call("SetRadius", [radius]);
    }


    protected override void _completeDrag()
    {
        Vector3 loc = Vector3.Zero;
        _setVisual(ref loc);
        _unit.SetAbilityTargetLocation(loc);
        radiusObject.SetRadius(radius);
        radiusObject.Show();
        radiusObject.GlobalPosition = loc;
        _drag.Place(loc);
    }

    private void _setVisual(ref Vector3 loc)
    {
        pathHolder.Show();
        loc = _dragObject.GlobalPosition;
        float dist = path.GlobalPosition.DistanceTo(loc);
        path.Curve.SetPointPosition(1, new Vector3(dist, 0, 0));
        path.Curve.SetPointOut(0, new Vector3(0, dist, 0));
        path.Curve.SetPointIn(1, new Vector3(0, dist, 0));
        pathHolder.LookAt(loc);
        pathHolder.Rotate(Vector3.Up, Mathf.Pi/2f);
    }
    private void _resetVisual()
    {
        pathHolder.Hide();
    }
}
