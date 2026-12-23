// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetColorRGBA
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Color)]
[Tooltip("Get the RGBA channels of a Color Variable and store them in Float Variables.")]
public class GetColorRGBA : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Color variable.")]
  public FsmColor color;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the red channel in a float variable.")]
  public FsmFloat storeRed;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the green channel in a float variable.")]
  public FsmFloat storeGreen;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the blue channel in a float variable.")]
  public FsmFloat storeBlue;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the alpha channel in a float variable.")]
  public FsmFloat storeAlpha;
  [Tooltip("Repeat every frame. Useful if the color variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.color = (FsmColor) null;
    this.storeRed = (FsmFloat) null;
    this.storeGreen = (FsmFloat) null;
    this.storeBlue = (FsmFloat) null;
    this.storeAlpha = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetColorRGBA();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetColorRGBA();

  private void DoGetColorRGBA()
  {
    if (this.color.IsNone)
      return;
    this.storeRed.Value = this.color.Value.r;
    this.storeGreen.Value = this.color.Value.g;
    this.storeBlue.Value = this.color.Value.b;
    this.storeAlpha.Value = this.color.Value.a;
  }
}
