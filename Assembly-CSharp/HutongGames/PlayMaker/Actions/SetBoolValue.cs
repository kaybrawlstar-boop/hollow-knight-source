// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetBoolValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Sets the value of a Bool Variable.")]
public class SetBoolValue : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmBool boolVariable;
  [RequiredField]
  public FsmBool boolValue;
  public bool everyFrame;

  public override void Reset()
  {
    this.boolVariable = (FsmBool) null;
    this.boolValue = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.boolVariable.Value = this.boolValue.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.boolVariable.Value = this.boolValue.Value;
}
