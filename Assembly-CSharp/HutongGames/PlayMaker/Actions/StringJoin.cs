// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.StringJoin
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[Tooltip("Join an array of strings into a single string.")]
public class StringJoin : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [ArrayEditor(VariableType.String, "", 0, 0, 65536 /*0x010000*/)]
  [Tooltip("Array of string to join into a single string.")]
  public FsmArray stringArray;
  [Tooltip("Seperator to add between each string.")]
  public FsmString separator;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the joined string in string variable.")]
  public FsmString storeResult;

  public override void OnEnter()
  {
    if (!this.stringArray.IsNone && !this.storeResult.IsNone)
      this.storeResult.Value = string.Join(this.separator.Value, this.stringArray.stringValues);
    this.Finish();
  }
}
