// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetStringLength
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[Tooltip("Gets the Length of a String.")]
public class GetStringLength : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString stringVariable;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmInt storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.stringVariable = (FsmString) null;
    this.storeResult = (FsmInt) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetStringLength();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetStringLength();

  private void DoGetStringLength()
  {
    if (this.stringVariable == null || this.storeResult == null)
      return;
    this.storeResult.Value = this.stringVariable.Value.Length;
  }
}
