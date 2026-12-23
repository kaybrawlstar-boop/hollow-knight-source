// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetColorRGBA
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Color)]
[HutongGames.PlayMaker.Tooltip("Sets the RGBA channels of a Color Variable. To leave any channel unchanged, set variable to 'None'.")]
public class SetColorRGBA : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmColor colorVariable;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat red;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat green;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat blue;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat alpha;
  public bool everyFrame;

  public override void Reset()
  {
    this.colorVariable = (FsmColor) null;
    this.red = (FsmFloat) 0.0f;
    this.green = (FsmFloat) 0.0f;
    this.blue = (FsmFloat) 0.0f;
    this.alpha = (FsmFloat) 1f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetColorRGBA();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetColorRGBA();

  private void DoSetColorRGBA()
  {
    if (this.colorVariable == null)
      return;
    Color color = this.colorVariable.Value;
    if (!this.red.IsNone)
      color.r = this.red.Value;
    if (!this.green.IsNone)
      color.g = this.green.Value;
    if (!this.blue.IsNone)
      color.b = this.blue.Value;
    if (!this.alpha.IsNone)
      color.a = this.alpha.Value;
    this.colorVariable.Value = color;
  }
}
