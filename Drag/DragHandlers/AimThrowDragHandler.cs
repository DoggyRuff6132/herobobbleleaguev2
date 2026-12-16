using Godot;
using System;

namespace HeroBobbleLeague.Drag;

public partial class AimThrowDragHandler : AreaDragHandler
{
    [Export] Path3D path;
    [Export] Node3D pathHolder;
    [Export] private float radius = 1;
    [Export] public DragRadius radiusObject;

    public override void _Ready()
    {
        base._Ready();
        
        Curve3D curve = new Curve3D();
        curve.AddPoint(Vector3.Zero);
        curve.AddPoint(Vector3.Up);
        path.Curve = curve;
    }
    
    protected override void _onMouseExited()
    {
        base._onMouseExited();

        if (_pressed)
        {
            _unit.SetAbilityTap(false);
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
    protected override void _cancel()
    {
        base._cancel();
        pathHolder.Hide();
    }

    protected override void _setVisual(Vector3? loc)
    {
        if (loc is Vector3 l)
        {
            pathHolder.Show();
            float dist = path.GlobalPosition.DistanceTo(l);
            path.Curve.SetPointPosition(1, new Vector3(dist, 0, 0));
            path.Curve.SetPointOut(0, new Vector3(0, dist, 0));
            path.Curve.SetPointIn(1, new Vector3(0, dist, 0));
            pathHolder.LookAt(l);
            pathHolder.Rotate(Vector3.Up, Mathf.Pi/2f);
        } else
        {
            pathHolder.Hide();
        }
    }

}
