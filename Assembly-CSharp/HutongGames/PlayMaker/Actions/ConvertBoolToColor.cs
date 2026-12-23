// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ConvertBoolToColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Convert)]
[HutongGames.PlayMaker.Tooltip("Converts a Bool value to a Color.")]
public class ConvertBoolToColor : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The Bool variable to test.")]
  public FsmBool boolVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The Color variable to set based on the bool variable value.")]
  public FsmColor colorVariable;
  [HutongGames.PlayMaker.Tooltip("Color if Bool variable is false.")]
  public FsmColor falseColor;
  [HutongGames.PlayMaker.Tooltip("Color if Bool variable is true.")]
  public FsmColor trueColor;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if the Bool variable is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.boolVariable = (FsmBool) null;
    this.colorVariable = (FsmColor) null;
    this.falseColor = (FsmColor) Color.black;
    this.trueColor = (FsmColor) Color.white;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoConvertBoolToColor();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoConvertBoolToColor();

  private void DoConvertBoolToColor()
  {
    this.colorVariable.Value = this.boolVariable.Value ? this.trueColor.Value : this.falseColor.Value;
  }
}
