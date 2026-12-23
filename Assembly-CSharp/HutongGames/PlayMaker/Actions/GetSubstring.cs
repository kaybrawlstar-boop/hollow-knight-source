// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetSubstring
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[Tooltip("Gets a sub-string from a String Variable.")]
public class GetSubstring : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString stringVariable;
  [RequiredField]
  public FsmInt startIndex;
  [RequiredField]
  public FsmInt length;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.stringVariable = (FsmString) null;
    this.startIndex = (FsmInt) 0;
    this.length = (FsmInt) 1;
    this.storeResult = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetSubstring();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetSubstring();

  private void DoGetSubstring()
  {
    if (this.stringVariable == null || this.storeResult == null)
      return;
    this.storeResult.Value = this.stringVariable.Value.Substring(this.startIndex.Value, this.length.Value);
  }
}
