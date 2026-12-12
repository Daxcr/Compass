using Compass.UI;

namespace Compass;

public class BlankScene : Scene
{
    public BlankScene(Tab tab) : base(tab) { }

    public override void Render()
    {
        SetUniformsToDefault();
        DrawDefaultBG();
    }
    public override void Update() { }
    public override void SetTabLabel() { }
    public override void Destroy() { }
}
