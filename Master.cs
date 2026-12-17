using Godot;
using System;

public partial class Master : Control
{
    private static readonly Vector2I BaseRes = new(240, 135);

    private SubViewport sub;
    private SubViewportContainer subContainer;

    public override void _Ready()
    {
        sub = GetNode<SubViewport>("SubViewportContainer/SubViewport");
        subContainer = GetNode<SubViewportContainer>("SubViewportContainer");

        subContainer.Stretch = false;
        sub.Size = BaseRes;

        GetViewport().SizeChanged += OnViewportSizeChanged;
        OnViewportSizeChanged();
    }

    private void OnViewportSizeChanged()
    {
        Vector2I window = GetWindow().Size;

        // Integer division rounds down, so the image always fits
        int scale = Math.Max(1, Math.Min(window.X / BaseRes.X, window.Y / BaseRes.Y));

        subContainer.Scale = Vector2.One * scale;
        subContainer.Position = (window - BaseRes * scale) / 2;
    }
}
