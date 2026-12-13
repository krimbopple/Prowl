using System;
using System.IO;

using Prowl.PaperUI;
using Prowl.Runtime.Resources;
using Prowl.Scribe;
using Prowl.Vector;

namespace Prowl.Runtime.GUI;

public sealed class SplashScreen
{
    public float HoldSeconds = 1.6f;
    public float FadeInSeconds = 0.35f;
    public float FadeOutSeconds = 0.7f;

    public float Elapsed { get; private set; }
    public bool Dismissed { get; private set; }
    public bool Finished => Dismissed || Elapsed >= FadeInSeconds + HoldSeconds + FadeOutSeconds;

    private Texture2D _logo = null!;
    private FontFile _font = null!;

    public void Draw(Paper paper)
    {
        LoadOnce();

        float delta = Maths.Min(paper.DeltaTime, 0.1f);
        Elapsed += delta;

        if (Elapsed > 0.25f && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Enter) || Input.GetKeyDown(KeyCode.Escape)))
            Dismissed = true;

        float content = 1f;
        if (Elapsed < FadeInSeconds) content = Elapsed / FadeInSeconds;
        float backdropAlpha = 1f;
        float fadeOutStart = FadeInSeconds + HoldSeconds;
        if (Elapsed > fadeOutStart)
        {
            float gone = Maths.Clamp((Elapsed - fadeOutStart) / FadeOutSeconds, 0f, 1f);
            backdropAlpha = 1f - gone;
            content = Maths.Min(content, 1f - gone);
        }
        content = Maths.Clamp(content, 0f, 1f);
        backdropAlpha = Maths.Clamp(backdropAlpha, 0f, 1f);

        float w = paper.Width;
        float h = paper.Height;

        float logoSize = Maths.Clamp(Maths.Min(w, h) * 0.32f, 96f, 384f);
        float textSize = Maths.Clamp(logoSize * 0.11f, 16f, 44f);
        float textHeight = textSize * 1.6f;
        float gap = logoSize * 0.18f;
        float blockHeight = textHeight + gap + logoSize;
        float top = (h - blockHeight) * 0.5f;
        float logoLeft = (w - logoSize) * 0.5f;

        byte a = (byte)(255 * content);
        Color32 backdrop = new(0, 0, 0, (byte)(255 * backdropAlpha));
        Color32 words = new(206, 201, 222, a);

        using (paper.Box("prowl-splash-backdrop").PositionType(PositionType.SelfDirected)
                   .Position(0, 0).Size(w, h).BackgroundColor(backdrop).Layer(Layer.Topmost))
        { }

        using (paper.Box("prowl-splash-words").PositionType(PositionType.SelfDirected)
                   .Position(0, top).Size(w, textHeight).Text("Made with", _font)
                   .FontSize(textSize).Alignment(Prowl.PaperUI.TextAlignment.MiddleCenter).TextColor(words)
                   .Layer(Layer.Topmost + 1))
        { }

        using (paper.Box("prowl-splash-logo").PositionType(PositionType.SelfDirected)
                   .Position(logoLeft, top + textHeight + gap).Size(logoSize, logoSize)
                   .Image(_logo, (Color32)new Color(1f, 1f, 1f, content)).Layer(Layer.Topmost + 1))
        { }
    }

    private void LoadOnce()
    {
        if (_font != null) return;

        using Stream stream = EmbeddedResources.GetStream("Assets/Defaults/prowl-logo.png");
        _logo = Texture2D.FromStream(stream, mipmaps: true, srgb: true);

        _font = FontAsset.LoadDefault(DefaultFont.Default).FontFile;
    }
}
