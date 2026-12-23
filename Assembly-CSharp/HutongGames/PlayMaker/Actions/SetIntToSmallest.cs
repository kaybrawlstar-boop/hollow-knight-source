// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetIntToSmallest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Math)]
[Tooltip("Sets the value of an Int Variable to the smallest of two values.")]
public class SetIntToSmallest : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmInt intVariable;
  [RequiredField]
  public FsmInt value1;
  [RequiredField]
  public FsmInt value2;
  public bool everyFrame;

  public override void Reset()
  {
    this.intVariable = (FsmInt) null;
    this.value1 = (FsmInt) null;
    this.value2 = (FsmInt) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.intVariable.Value = this.value1.Value >= this.value2.Value ? this.value2.Value : this.value1.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    if (this.value1.Value < this.value2.Value)
      this.intVariable.Value = this.value1.Value;
    else
      this.intVariable.Value = this.value2.Value;
  }
}
