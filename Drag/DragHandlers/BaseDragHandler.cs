using Godot;
using System;
using KyleGodotMath.CameraUtils;
using HeroBobbleLeague.Drag;

namespace HeroBobbleLeague.Drag;

public abstract partial class BaseDragHandler : Node
{
    [Export] public bool active = true;
    private Camera3D camera => (Camera3D)GetTree().GetFirstNodeInGroup("Camera");
    protected IDraggable _drag;
    protected Node3D _dragObject => _drag as Node3D; //we have 2 drag references so we can treat one as a movable object
    [Export] private Control _show_when_dragging;
    [Export] private Control _hide_when_dragging;
    [Export] private StringName hotkey;
    [Export(PropertyHint.Flags, "None,Left,Right,Middle")] protected MouseButton dragMouseButton = MouseButton.Left;
    [Export] PackedScene dragPrefab;

    private static bool _nudge_mode = false;
    private const float NUDGE_SENSITIVITY = 0.25f;
#nullable enable
    protected static BaseDragHandler? _activeDragHandler = null;
#nullable disable

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!active) return;
        if (hotkey != null && @event.IsActionPressed(hotkey) && _activeDragHandler != this)
        {
            _beginDragging();
        }
        
        if (_activeDragHandler != this) return;
        
        if (@event.IsActionPressed("cancel"))
        {
            _cancel();
        }        

        if (@event is InputEventMouseButton mb_event) //Handle all mouse inputs
        {
            if (mb_event.ButtonIndex == dragMouseButton) // Left click
            {
                if (!mb_event.Pressed) //just released
                {
                    _tryCompleteDrag();
                }

            }
        }
    }

    Vector3? _nudge_prev;
    public override void _Process(double delta)
    {
        if (!active) return;
        if (_drag == null) return;

        if (_nudge_mode)
        {
            if (Input.IsMouseButtonPressed(dragMouseButton)){
                Vector3? nudge_new = CameraUtils.GetMousePositionOnPlane(camera, 0);
                if (_nudge_prev is Vector3 n_prev)
                {
                    if (nudge_new is Vector3 n_new){
                        Vector3 distance = n_new-n_prev;
                        _dragObject.Position += distance * NUDGE_SENSITIVITY;
                    }
                }
                
                _nudge_prev = nudge_new;
            } else
            {
                _nudge_prev = null;
            }
        }
        else if (CameraUtils.GetMousePositionOnPlane(camera, 0) is Vector3 pos)
        {
                _dragObject.Position = pos;
        }

        if (_drag.HasValidLocation())
        {
            _drag.SetValidLocationVisual();
        } 
        else
        {
            _drag.SetInvalidLocationVisual();
        }
    }

    protected virtual void _beginDragging()
    {
        if (!active) return;
        _drag = (IDraggable)dragPrefab.Instantiate();
        if (_dragObject != null)
        {
            GetTree().Root.AddChild(_dragObject);
            _activeDragHandler = this;
		    if (_show_when_dragging != null) _show_when_dragging.Show();
            if (_hide_when_dragging != null) _hide_when_dragging.Hide();
        }
    }

    protected void _tryCompleteDrag()
    {
        if (!active) return;
        if (_dragObject == null) return;
        if (!_dragObject.IsInsideTree()) return;

        if (_drag.HasValidLocation())
        {
            _completeDrag();
            _clearDragVars();
        } else
        {
            _nudge_mode = true;
        }
    }

    protected abstract void _completeDrag();

    protected virtual void _cancel()
    {
        _clearDragVars();
    }

    private void _clearDragVars()
    {
        if (!active) return;
        if (_drag != null)
        {
            _dragObject.QueueFree();
            _drag = null;
            _activeDragHandler = null;
            _nudge_mode = false;
            _nudge_prev = null;
            if (_show_when_dragging != null) _show_when_dragging.Hide();
            if (_hide_when_dragging != null) _hide_when_dragging.Show();
        }
    }
}
