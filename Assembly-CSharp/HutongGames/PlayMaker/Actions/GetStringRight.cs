// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetStringRight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[HutongGames.PlayMaker.Tooltip("Gets the Right n characters from a String.")]
public class GetStringRight : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString stringVariable;
  [HutongGames.PlayMaker.Tooltip("Number of characters to get.")]
  public FsmInt charCount;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmString storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.stringVariable = (FsmString) null;
    this.charCount = (FsmInt) 0;
    this.storeResult = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetStringRight();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetStringRight();

  private void DoGetStringRight()
  {
    if (this.stringVariable.IsNone || this.storeResult.IsNone)
      return;
    string str = this.stringVariable.Value;
    int length = Mathf.Clamp(this.charCount.Value, 0, str.Length);
    this.storeResult.Value = str.Substring(str.Length - length, length);
  }
}
