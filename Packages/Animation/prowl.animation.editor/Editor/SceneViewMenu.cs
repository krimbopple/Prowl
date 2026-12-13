using Prowl.Editor.GUI;
using Prowl.OrigamiUI;
using Prowl.Rosetta;
using Prowl.Runtime;

namespace Prowl.Editor.Animation;

internal static class SceneViewAnimationMenu
{
    [ContextMenuItems]
    private static void AddItems(ContextBuilder b, SceneViewSettingsTarget _)
    {
        b.Toggle(Loc.Get("scene.preview_animations"),
            () => Animator.PreviewInEditor = !Animator.PreviewInEditor,
            () => Animator.PreviewInEditor);
    }
}
