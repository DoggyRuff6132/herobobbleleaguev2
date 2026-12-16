using Godot;
using System;

namespace HeroBobbleLeague.Drag;

public partial class MoveDragHandler : BaseDragHandler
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
        _unit.MovementSet += _setVisual;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        base._UnhandledInput(@event);
        if (!active) return;
        if (_activeDragHandler != null) return;

        if (!mouse_entered) return;
        if (@event is InputEventMouseButton mb_event) //Handle all mouse inputs
        {
            if (mb_event.ButtonIndex == dragMouseButton) // Left click
            {
                if (mb_event.Pressed) //just released
                {
                    _beginDragging();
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
            float fp = 0; Vector3 dir = Vector3.Zero;
            _setDragVisual(ref fp, ref dir);
        }
    }


    protected override void _completeDrag()
    {
        float forceProportion = 0; Vector3 dir = Vector3.Zero;
        _setDragVisual(ref forceProportion, ref dir);
        _unit.SetMovement(forceProportion, dir);
    }

    private void _setDragVisual(ref float fp, ref Vector3 dir)
    {
        arrow.Show();
        arrow.LookAt(_dragObject.GlobalPosition);
        fp = Math.Min(arrow.GlobalPosition.DistanceTo(_dragObject.GlobalPosition), radius) / radius;
        dir = arrow.GlobalPosition.DirectionTo(_dragObject.GlobalPosition);
        arrow.Scale = new Vector3(fp, fp, fp);
    }

    private void _setVisual(float fp, Vector3 dir)
    {
        arrow.Show();
        arrow.LookAt(_unit.GlobalPosition+dir);
        arrow.Scale = new Vector3(fp, fp, fp);
    }

    protected override void _cancel()
    {
        base._cancel();
        arrow.Hide();
        _unit.SetMovement(0, Vector3.Zero);
    }

}
