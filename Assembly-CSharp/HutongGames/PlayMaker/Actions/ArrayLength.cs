// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayLength
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[Tooltip("Gets the number of items in an Array.")]
public class ArrayLength : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array Variable.")]
  public FsmArray array;
  [UIHint(UIHint.Variable)]
  [Tooltip("Store the length in an Int Variable.")]
  public FsmInt length;
  [Tooltip("Repeat every frame. Useful if the array is changing and you're waiting for a particular length.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.array = (FsmArray) null;
    this.length = (FsmInt) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.length.Value = this.array.Length;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.length.Value = this.array.Length;
}
