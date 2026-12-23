using Godot;
using System;

public partial class NavigationCheck : RayCast3D
{
    public override void _Ready()
    {
        Global.Instance.navCheck = this;
    }

    public Vector3 Navcheck(Vector3 pos){
        GlobalPosition = pos;

        if (IsColliding())
        {
            return GetCollisionPoint();
        }

        return Vector3.Zero;
    }
}
