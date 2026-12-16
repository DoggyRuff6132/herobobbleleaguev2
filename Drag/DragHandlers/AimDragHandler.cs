using Godot;
using System;

namespace HeroBobbleLeague.Drag;

public partial class AimDragHandler : AreaDragHandler
{
    [Export] private Node3D arrow;
    [Export] private float radius = 1.5f;

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (_activeDragHandler == this)
        {
            Vector3 loc = Vector3.Zero;
            _setArrowVisual(ref loc);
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

    protected override void _cancel()
    {
        base._cancel();
        arrow.Hide();
        _unit.SetAbilityTargetLocation(null);
    }

    protected override void _setVisual(Vector3? loc)
    {
        if (loc is Vector3 l)
        {
            arrow.Show();
            arrow.LookAt(l);
        } else
        {
            arrow.Hide();
        }
    }
}
