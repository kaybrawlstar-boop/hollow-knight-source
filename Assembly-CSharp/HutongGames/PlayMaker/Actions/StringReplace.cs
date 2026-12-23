// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.StringReplace
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[Tooltip("Replace a substring with a new String.")]
public class StringReplace : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString stringVariable;
  public FsmString replace;
  public FsmString with;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.stringVariable = (FsmString) null;
    this.replace = (FsmString) "";
    this.with = (FsmString) "";
    this.storeResult = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoReplace();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoReplace();

  private void DoReplace()
  {
    if (this.stringVariable == null || this.storeResult == null)
      return;
    this.storeResult.Value = this.stringVariable.Value.Replace(this.replace.Value, this.with.Value);
  }
}
