extends Control
class_name DraggingUI

var hovering_trash : bool = false

func _on_trash_mouse_entered():
	hovering_trash = true


func _on_trash_mouse_exited():
	hovering_trash = false
