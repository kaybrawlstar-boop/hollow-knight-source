// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.IntClamp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[HutongGames.PlayMaker.Tooltip("Clamp the value of an Integer Variable to a Min/Max range.")]
public class IntClamp : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmInt intVariable;
  [RequiredField]
  public FsmInt minValue;
  [RequiredField]
  public FsmInt maxValue;
  public bool everyFrame;

  public override void Reset()
  {
    this.intVariable = (FsmInt) null;
    this.minValue = (FsmInt) null;
    this.maxValue = (FsmInt) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoClamp();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoClamp();

  private void DoClamp()
  {
    this.intVariable.Value = Mathf.Clamp(this.intVariable.Value, this.minValue.Value, this.maxValue.Value);
  }
}
