
using Godot;
using System;
using System.Collections.Generic;

public partial class Player : CharacterBody3D
{
    public const float Speed = 7.5f;
    public const float MaxSpeed = 8.6f; // hard ceiling on horizontal air speed
    public const float JumpVelocity = 4.5f;
    public const float Friction = 6.0f;
    public const float AirAccel = 150.0f;
    public const float AirFriction = 2.0f;

    [Export] public float MouseSensitivity = 0.004f;
    public float accel = 10.0f;
    private Node3D _head;
    private Camera3D _camera;
    private float _rotationX = 0f;
    private Vector3 _headBasePos;

    private float _bobTimer = 0f;
    private const float BobFrequency = 9f;
    private const float BobAmplitude = 0.035f;

    private float _landingDipOffset = 0f;
    private float _landingDipVelocity = 0f;
    private const float DipStiffness = 125f;
    private const float DipDamping = 14f;
    private const float DipImpactScale = 0.045f;
    private const float DipImpactThreshold = 1.5f;
    private const float DipImpactMax = 15f;
    private Vector3 _smoothedBobPos;

    private bool shouldJump = false;
    private const float JumpDebounceTimeout = 0.1f; // time u got to

    private const float CoyoteDebounceTimeout = 0.2f;
    private float _coyoteTimer = 0f;

    private bool _detachGliding = false;            // true from a fast bhop launch until you next touch ground: air friction stays off so the momentum carries

    private Gun EquipedWeapon; //temporary


    private const float SwayAmount = 0.06f;
    private const float SwayTiltDegrees = 15f;
    private const float SwaySmoothing = 10f;
    private float _sway = 0f;
    private Node3D _gunHolder;
    private Vector3 _gunBasePos;
    private Vector3 _gunBaseRot;

    [Export] RayCast3D GunRaycast;

    [Export] RayCast3D InteractRaycast;

    [Export] Node3D backupGunRaycast;

    [Export] Camera3D GunCamera;
    [Export] GunView _GunView;

    [Export] Node3D tip;
    private bool paused = false;
    // ok like wishspeed and stuff thats how it works yay!
    //
    //
    enum PlayerStates
    {
        Idle, // not moving ;)
        Walk, // walking!
        Air, // in air
        Slide, // slide..? not sure if i want...
    }



    public override void _Ready()
    {
        _head = GetNode<Node3D>("Head");
        _camera = GetNode<Camera3D>("Head/Camera3D");

        _headBasePos = _head.Position;
        _smoothedBobPos = _headBasePos;
        Input.MouseMode = Input.MouseModeEnum.Captured;

        Global.Instance.player = this;
        EquipedWeapon = _GunView.GetCurrentGun();

        _gunHolder = _GunView.GetNode<Node3D>("mother");
        _gunBasePos = _gunHolder.Position;
        _gunBaseRot = _gunHolder.Rotation;
        _GunView.SwapWeaponsVisible();

    }
    public override void _PhysicsProcess(double delta)
    {


        if (gunTimer > 0)
        {
            gunTimer -= (float)delta;
        }

        GunCamera.Fov = _camera.Fov;

        Vector3 velocity = Velocity;

        // Add the gravity.
        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }

        // Coyote time: refresh on floor, count down off floor.
        if (IsOnFloor())
        {
            _coyoteTimer = CoyoteDebounceTimeout;
        }
        else
        {
            _coyoteTimer = Mathf.Max(0f, _coyoteTimer - (float)delta);
        }

        // Handle Jump.
        bool jumpedThisFrame = false;
        if (Input.IsActionJustPressed("ui_accept"))
        {
            if (IsOnFloor() || _coyoteTimer > 0f)
            {
                velocity.Y = JumpVelocity;
                _coyoteTimer = 0f;
                jumpedThisFrame = true;
            }
            else
            {
                shouldJump = true;
                GetTree().CreateTimer(JumpDebounceTimeout).Timeout += JumpDebounce;
            }
        }
        if (shouldJump && IsOnFloor())
        {
            shouldJump = false;
            velocity.Y = JumpVelocity;
            jumpedThisFrame = true;
        }
        Vector2 inputDir = Input.GetVector("left", "right", "up", "down");

        if (IsOnFloor())
        {
            _detachGliding = false;
            // Skip friction on a jump frame so landing speed carries straight into
            // the air — bhop launches hold their momentum naturally.
            if (!jumpedThisFrame)
            {
                velocity = FrictionPlayer(velocity, delta);
            }
            else if (new Vector2(velocity.X, velocity.Z).Length() > MaxSpeed)
            {
                // Jumped with above-normal speed: open the glide window so AirMove
                // doesn't immediately friction the momentum away in the air.
                _detachGliding = true;
            }
            velocity += AcceleratePlayer(delta, accel, 0, inputDir);
        }
        else
        {
            velocity = AirMove(velocity, delta);
        }
        bool wasOnFloor = IsOnFloor();
        float preImpactY = velocity.Y;
        PlayerJuice(inputDir, delta);
        Velocity = velocity;

        MoveAndSlide();
        UpdateGunView(delta);

        if (!wasOnFloor && IsOnFloor() && -preImpactY > DipImpactThreshold)
        {
            float impact = Mathf.Min(-preImpactY, DipImpactMax);
            _landingDipVelocity -= impact * impact * DipImpactScale;
        }

        InteractLogic();
        GunLogic();

    }
    private void UpdateGunView(double delta)
    {
        // Follow the player, so the gun gets the lighting where you're standing
        _GunView.GlobalPosition = _camera.GlobalPosition;
        _GunView.GlobalRotation = _camera.GlobalRotation;

        // Sway only the guns, relative to GunView
        float side = Mathf.Clamp(Velocity.Dot(Transform.Basis.X) / Speed, -1f, 1f);
        _sway = Mathf.Lerp(_sway, side, 1f - Mathf.Exp(-SwaySmoothing * (float)delta));

        _gunHolder.Position = _gunBasePos + new Vector3(-_sway * SwayAmount, 0f, 0f);
        _gunHolder.Rotation = _gunBaseRot + new Vector3(0f, 0f, _sway * Mathf.DegToRad(SwayTiltDegrees));
    }
    public void InteractLogic()
    {
        Node3D collider = (Node3D)InteractRaycast.GetCollider();

        if (collider == null)
        {
            return;
        }
        if (collider.GetParent() is Interactable)
        {
            Interactable c = (Interactable)collider.GetParent();
            if (Input.IsActionJustPressed("interact"))
            {


                c.Interact();
            }

            Global.Instance.gameUi.SetInteractLabel($"[E] {c.GetText()}");
        }
        else
        {
            Global.Instance.gameUi.SetInteractLabel(""); // this is evil and terrible i hate this

        }


    }

    float gunTimer;

    public void GunLogic()
    {
        bool wantsToFire = EquipedWeapon.automatic
            ? Input.IsActionPressed("fire")
            : Input.IsActionJustPressed("fire");
        if (wantsToFire && gunTimer <= 0)
        {
            Vector3 a;
            gunTimer = EquipedWeapon.debounceTime;
            if (GunRaycast.IsColliding())
            {
                if (GunRaycast.GetCollider() is BaseEntity)
                {
                    BaseEntity ent = (BaseEntity)GunRaycast.GetCollider();
                    ent.Health -= EquipedWeapon.BulletDamage;
                    GD.Print($"{ent}'s health: {ent.Health}");
                }


                a = GunRaycast.GetCollisionPoint();
            }
            else
            {
                a = backupGunRaycast.GlobalPosition;
            }
            EquipedWeapon.FireWeapon(tip.GlobalPosition, a, GunRaycast.GetCollisionNormal());

        }

        if (Input.IsActionJustPressed("1"))
        {
            SwapWeapon(0);
        }
        if (Input.IsActionJustPressed("2"))
        {
            SwapWeapon(1);
        }
        if (Input.IsActionJustPressed("3"))
        {
            SwapWeapon(2);
        }
    }

    public void SwapWeapon(int newIndex){
        _GunView.equipedGunIndex = newIndex;
        _GunView.SwapWeapons();
        EquipedWeapon = _GunView.GetCurrentGun();
    }


    public void JumpDebounce()
    {
        shouldJump = false;
    }

    public void PlayerJuice(Vector2 inputDir, double delta)
    {
        float targetTilt = Mathf.DegToRad(3.5f) * -inputDir.X;
        _head.Rotation = new Vector3(
            _head.Rotation.X,
            _head.Rotation.Y,
            Mathf.Lerp(_head.Rotation.Z, targetTilt, (float)delta * 10f)
        );

        float horizSpeed = new Vector2(Velocity.X, Velocity.Z).Length();
        float speedRatio = horizSpeed / Speed;
        float targetFov = Mathf.Lerp(75f, 90f, Mathf.Clamp(speedRatio, 0f, 1f));
        // Above run speed (bhop launches / glides) keep widening past 90 so the
        // extra momentum actually shows on screen. Capped so it never goes fisheye.
        if (speedRatio > 1f)
        {
            targetFov += Mathf.Min((speedRatio - 1f) * 7.5f, 18f);
        }
        _camera.Fov = Mathf.Lerp(_camera.Fov, targetFov, (float)delta * 8f);

        float bobAmount = IsOnFloor() ? Mathf.Clamp(horizSpeed / Speed, 0f, 1f) : 0f;
        _bobTimer += (float)delta * BobFrequency * bobAmount;
        float bobY = Mathf.Sin(_bobTimer) * BobAmplitude * bobAmount;
        float bobX = Mathf.Sin(_bobTimer * 0.5f) * BobAmplitude * 0.5f * bobAmount;

        _landingDipVelocity += (-_landingDipOffset * DipStiffness - _landingDipVelocity * DipDamping) * (float)delta;
        _landingDipOffset += _landingDipVelocity * (float)delta;

        Vector3 bobTarget = _headBasePos + new Vector3(bobX, bobY, 0);
        _smoothedBobPos = _smoothedBobPos.Lerp(bobTarget, (float)delta * 12f);
        _head.Position = _smoothedBobPos + new Vector3(0, _landingDipOffset, 0);
    }

    public Vector3 AcceleratePlayer(double delta, float accelValue, float wishSpeedCap, Vector2 inputDir)
    {


        Vector3 wishDirection = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

        float wishSpeed = (wishDirection * Speed).Length();

        if (wishSpeedCap > 0 && wishSpeed > wishSpeedCap)
            wishSpeed = wishSpeedCap;

        float currentSpeed = Velocity.Dot(wishDirection);
        float addSpeed = wishSpeed - currentSpeed;
        if (addSpeed <= 0)
        {
            return Vector3.Zero;
        }
        float accelSpeed = accelValue * (float)delta * wishSpeed;

        if (accelSpeed > addSpeed)
        {
            accelSpeed = addSpeed;
        }

        return accelSpeed * wishDirection;
    }
    public Vector3 AirMove(Vector3 velocity, double delta)
    {
        float horizSpeed = new Vector2(velocity.X, velocity.Z).Length();
        if (horizSpeed > 0.01f)
        {
            // While gliding off a fast launch, friction is fully off so the speed
            // holds all the way to the ground; otherwise normal air friction.
            float frictionScale = _detachGliding ? 0f : 1f;
            float drop = horizSpeed * AirFriction * frictionScale * (float)delta;
            float scale = Mathf.Max(horizSpeed - drop, 0) / horizSpeed;
            velocity.X *= scale;
            velocity.Z *= scale;
        }

        // Speed after friction. Air accel may never push us past MaxSpeed, but
        // momentum we already carry above it (e.g. from a bhop launch) is kept
        // and left to bleed off through air friction instead of a hard clamp.
        float carriedSpeed = new Vector2(velocity.X, velocity.Z).Length();
        float speedCap = Mathf.Max(MaxSpeed, carriedSpeed);

        Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
        Vector3 wishDirection = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

        velocity.X += wishDirection.X * AirAccel * (float)delta;
        velocity.Z += wishDirection.Z * AirAccel * (float)delta;

        Vector2 horiz = new Vector2(velocity.X, velocity.Z);
        if (horiz.Length() > speedCap)
        {
            horiz = horiz.Normalized() * speedCap;
            velocity.X = horiz.X;
            velocity.Z = horiz.Y;
        }

        return velocity;
    }

    public Vector3 FrictionPlayer(Vector3 velocity, double delta)
    {
        float speed = new Vector2(velocity.X, velocity.Z).Length();

        if (speed < 0.01f)
        {
            velocity.X = 0;
            velocity.Z = 0;
            return velocity;
        }

        float drop = speed * Friction * (float)delta;
        float scale = Mathf.Max(speed - drop, 0) / speed;

        velocity.X *= scale;
        velocity.Z *= scale;
        return velocity;
    }

    public override void _Input(InputEvent @event)
    {
        // 🔄 Handle mouse movement for looking around
        if (@event is InputEventMouseMotion mouseMotion && !paused)
        {

            // Rotate the player body left/right (Yaw)
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            // Calculate vertical rotation (Pitch)
            _rotationX -= mouseMotion.Relative.Y * MouseSensitivity;

            // 🛑 Clamp vertical look to 90 degrees up/down to prevent flipping
            _rotationX = Mathf.Clamp(_rotationX, Mathf.DegToRad(-90), Mathf.DegToRad(90));

            _head.Rotation = new Vector3(_rotationX, _head.Rotation.Y, _head.Rotation.Z);
        }

        // 🔓 Toggle mouse capture with 'Escape'
        if (@event.IsActionPressed("ui_cancel"))
        {
            paused = !paused;
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured ?
                Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
        }
    }

}
