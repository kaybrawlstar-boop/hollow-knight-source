// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUIHorizontalSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUI)]
[HutongGames.PlayMaker.Tooltip("GUI Horizontal Slider connected to a Float Variable.")]
public class GUIHorizontalSlider : GUIAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat floatVariable;
  [RequiredField]
  public FsmFloat leftValue;
  [RequiredField]
  public FsmFloat rightValue;
  public FsmString sliderStyle;
  public FsmString thumbStyle;

  public override void Reset()
  {
    base.Reset();
    this.floatVariable = (FsmFloat) null;
    this.leftValue = (FsmFloat) 0.0f;
    this.rightValue = (FsmFloat) 100f;
    this.sliderStyle = (FsmString) "horizontalslider";
    this.thumbStyle = (FsmString) "horizontalsliderthumb";
  }

  public override void OnGUI()
  {
    base.OnGUI();
    if (this.floatVariable == null)
      return;
    this.floatVariable.Value = GUI.HorizontalSlider(this.rect, this.floatVariable.Value, this.leftValue.Value, this.rightValue.Value, (GUIStyle) (this.sliderStyle.Value != "" ? this.sliderStyle.Value : "horizontalslider"), (GUIStyle) (this.thumbStyle.Value != "" ? this.thumbStyle.Value : "horizontalsliderthumb"));
  }
}
