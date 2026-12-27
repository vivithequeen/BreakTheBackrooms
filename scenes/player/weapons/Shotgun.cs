using Godot;
using System;

public partial class Shotgun : Gun
{
    public override void FireWeapon(Vector3 firePos, Vector3 bulletHit, Vector3 bulletHitNormal){
        base.FireWeapon(firePos, bulletHit, bulletHitNormal);
        shootAnimation();
    }
}
