// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.IntCompareToBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Logic)]
[Tooltip("Compares two ints and sets a bool value depending on result")]
public class IntCompareToBool : FsmStateAction
{
  [RequiredField]
  public FsmInt integer1;
  [RequiredField]
  public FsmInt integer2;
  [Tooltip("Bool set if Int 1 equals Int 2")]
  [UIHint(UIHint.Variable)]
  public FsmBool equalBool;
  [Tooltip("Bool set if Int 1 is less than Int 2")]
  [UIHint(UIHint.Variable)]
  public FsmBool lessThanBool;
  [Tooltip("Bool set if Int 1 is greater than Int 2")]
  [UIHint(UIHint.Variable)]
  public FsmBool greaterThanBool;
  public bool everyFrame;

  public override void Reset()
  {
    this.integer1 = (FsmInt) 0;
    this.integer2 = (FsmInt) 0;
    this.equalBool = (FsmBool) null;
    this.lessThanBool = (FsmBool) null;
    this.greaterThanBool = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoIntCompare();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoIntCompare();

  private void DoIntCompare()
  {
    if (!this.equalBool.IsNone)
      this.equalBool.Value = this.integer1.Value == this.integer2.Value;
    if (!this.lessThanBool.IsNone)
      this.lessThanBool.Value = this.integer1.Value < this.integer2.Value;
    if (this.greaterThanBool.IsNone)
      return;
    if (this.integer1.Value > this.integer2.Value)
      this.greaterThanBool.Value = true;
    else
      this.greaterThanBool.Value = false;
  }
}
