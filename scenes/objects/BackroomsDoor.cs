using Godot;
using System;

public partial class BackroomsDoor : Node3D
{
    [Export] AnimationPlayer anim;
    [Export] CollisionShape3D col;
    public void OpenDoor()
    {
        col.Disabled = true;
        anim.Play("toggle_door");
    }
    public void CloseDoor(){
        col.Disabled = false;
        anim.PlayBackwards("toggle_door");
    }
}
