// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetCameraPixelDimensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Camera)]
[Tooltip("Sets the value of a Float Variable.")]
public class GetCameraPixelDimensions : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmFloat cameraWidth;
  [UIHint(UIHint.Variable)]
  public FsmFloat cameraHeight;
  public bool everyFrame;

  public override void Reset()
  {
    this.cameraWidth = (FsmFloat) null;
    this.cameraHeight = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetCamera();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetCamera();

  private void DoGetCamera()
  {
  }
}
