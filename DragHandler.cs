using Godot;
using System;
using KyleGodotMath.CameraUtils;
using HeroBobbleLeague.Hover;

public partial class DragHandler : Node
{
    [Export] private Camera3D camera;
    private IHover _hover;
    private Node3D _hoverSprite => _hover as Node3D;
    [Export] private Control _drag_ui;
    [Export] private Control _hand_ui;
    private bool _nudge_mode = false;
    const float NUDGE_SENSITIVITY = 0.25f;

    private bool _hovering;
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("cancel"))
        {
            _clearHover();
        }
        
        for (int i = 0; i < 10; i++)
        {
            if (_hand_ui.GetChildCount() <= i)
            {
                break;
            }
            if (@event.IsActionPressed("select unit " + (i+1)))
            {
                if (_hand_ui.GetChild(i) is DragButton button)
                {
                    button.Select();
                } else
                {
                    GD.Print("There's a non-DragButton in your hand for some reason, error!");
                }
                break;
            }
        }

        if (@event is InputEventMouseButton mb_event) //Handle all mouse inputs
        {
            if (mb_event.ButtonIndex == MouseButton.Left) // Left click
            {
                if (!mb_event.Pressed) //just released
                {
                    if (_hovering)
                    {
                        TryPlaceUnit();
                    }
                }

            }
        }
    }

    Vector3? _nudge_prev;
    public override void _Process(double delta)
    {
        if (_hover == null) return;

        if (_nudge_mode)
        {
            if (Input.IsMouseButtonPressed(MouseButton.Left)){
                Vector3? nudge_new = CameraUtils.GetMousePositionOnPlane(camera, 0);
                if (_nudge_prev is Vector3 n_prev)
                {
                    if (nudge_new is Vector3 n_new){
                        Vector3 distance = n_new-n_prev;
                        _hoverSprite.Position += distance * NUDGE_SENSITIVITY;
                    }
                }
                
                _nudge_prev = nudge_new;
            } else
            {
                _nudge_prev = null;
            }
        }
        else if (_hovering)
        {
            if (CameraUtils.GetMousePositionOnPlane(camera, 0) is Vector3 pos)
            {
                _hoverSprite.Position = pos;
            }
        }

        if (_hover.CanPlace())
        {
            _hover.SetValidLocationVisual();
        } 
        else
        {
            _hover.SetInvalidLocationVisual();
        }
    }


    public void Hover()
    {
        if (_hoverSprite != null)
        {
            AddChild(_hoverSprite);
            _hovering = true;
		    _drag_ui.Show();
        }
    }

    public void TryPlaceUnit()
    {
        if (_hoverSprite == null) return;
        if (!_hoverSprite.IsInsideTree()) return;
        if ((bool)_drag_ui.Get("hovering_trash")) { _clearHover(); return; }

        if (_hover.CanPlace())
        {
            _placeUnit();
        } else
        {
            _nudge_mode = true;
        }
    }

    private void _placeUnit()
    {
        _hover.Place(_hoverSprite.Position);
        _clearHover();
    }


    public void SetSpawn(PackedScene spawn)
    {
        _clearHover();
        _hover = (IHover)spawn.Instantiate();
    }

    private void _clearHover()
    {
        if (_hover != null)
        {
            _hoverSprite.QueueFree();
            _hover = null;
            _hovering = false;
            _nudge_mode = false;
            _nudge_prev = null;
            _drag_ui.Hide();
        }
    }
    
    // This is the public version of _clearHover.
    public void CancelHover()
    {
        _clearHover();
    }
}
