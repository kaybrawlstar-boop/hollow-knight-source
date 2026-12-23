// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayAddRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[Tooltip("Add values to an array.")]
public class ArrayAddRange : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array Variable to use.")]
  public FsmArray array;
  [RequiredField]
  [MatchElementType("array")]
  [Tooltip("The variables to add.")]
  public FsmVar[] variables;

  public override void Reset()
  {
    this.array = (FsmArray) null;
    this.variables = new FsmVar[2];
  }

  public override void OnEnter()
  {
    this.DoAddRange();
    this.Finish();
  }

  private void DoAddRange()
  {
    int length = this.variables.Length;
    if (length <= 0)
      return;
    this.array.Resize(this.array.Length + length);
    foreach (FsmVar variable in this.variables)
    {
      variable.UpdateValue();
      this.array.Set(this.array.Length - length, variable.GetValue());
      --length;
    }
  }
}
