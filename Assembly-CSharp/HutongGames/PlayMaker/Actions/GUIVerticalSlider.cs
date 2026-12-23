// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GUIVerticalSlider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GUI)]
[HutongGames.PlayMaker.Tooltip("GUI Vertical Slider connected to a Float Variable.")]
public class GUIVerticalSlider : GUIAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat floatVariable;
  [RequiredField]
  public FsmFloat topValue;
  [RequiredField]
  public FsmFloat bottomValue;
  public FsmString sliderStyle;
  public FsmString thumbStyle;

  public override void Reset()
  {
    base.Reset();
    this.floatVariable = (FsmFloat) null;
    this.topValue = (FsmFloat) 100f;
    this.bottomValue = (FsmFloat) 0.0f;
    this.sliderStyle = (FsmString) "verticalslider";
    this.thumbStyle = (FsmString) "verticalsliderthumb";
    this.width = (FsmFloat) 0.1f;
  }

  public override void OnGUI()
  {
    base.OnGUI();
    if (this.floatVariable == null)
      return;
    this.floatVariable.Value = GUI.VerticalSlider(this.rect, this.floatVariable.Value, this.topValue.Value, this.bottomValue.Value, (GUIStyle) (this.sliderStyle.Value != "" ? this.sliderStyle.Value : "verticalslider"), (GUIStyle) (this.thumbStyle.Value != "" ? this.thumbStyle.Value : "verticalsliderthumb"));
  }
}
