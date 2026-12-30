using Godot;
using System;
using Godot.Collections;

public partial class GunView : Node3D
{
    [Export] private Array<Gun> _equipedGuns;

    [Export] public int equipedGunIndex;

    [Export] public AnimationPlayer anim;
    public Gun GetCurrentGun()
    {
        return _equipedGuns[equipedGunIndex];
    }

    public void SwapWeaponsVisible()
    {
        for (int i = 0; i < _equipedGuns.Count; i++)
        {
            _equipedGuns[i].Visible = equipedGunIndex == i;
        }

    }
    public void SwapWeapons(){
        anim.Play("swapweapons");
        Global.Instance.gameUi.CrossHair.Texture  = _equipedGuns[equipedGunIndex].crossHairTexture;
    }
}
