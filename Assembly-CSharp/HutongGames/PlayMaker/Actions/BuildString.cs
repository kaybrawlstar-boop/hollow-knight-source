// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.BuildString
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.String)]
[Tooltip("Builds a String from other Strings.")]
public class BuildString : FsmStateAction
{
  [RequiredField]
  [Tooltip("Array of Strings to combine.")]
  public FsmString[] stringParts;
  [Tooltip("Separator to insert between each String. E.g. space character.")]
  public FsmString separator;
  [Tooltip("Add Separator to end of built string.")]
  public FsmBool addToEnd;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the final String in a variable.")]
  public FsmString storeResult;
  [Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;
  private string result;

  public override void Reset()
  {
    this.stringParts = new FsmString[3];
    this.separator = (FsmString) null;
    this.addToEnd = (FsmBool) true;
    this.storeResult = (FsmString) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoBuildString();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoBuildString();

  private void DoBuildString()
  {
    if (this.storeResult == null)
      return;
    this.result = "";
    for (int index = 0; index < this.stringParts.Length - 1; ++index)
    {
      this.result += this.stringParts[index].Value.Replace("\\n", "\n");
      this.result += this.separator.Value;
    }
    this.result += ((object) this.stringParts[this.stringParts.Length - 1])?.ToString();
    if (this.addToEnd.Value)
      this.result += this.separator.Value;
    this.storeResult.Value = this.result;
  }
}
