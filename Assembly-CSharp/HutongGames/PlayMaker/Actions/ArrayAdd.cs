// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayAdd
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[Tooltip("Add an item to the end of an Array.")]
public class ArrayAdd : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array Variable to use.")]
  public FsmArray array;
  [RequiredField]
  [MatchElementType("array")]
  [Tooltip("Item to add.")]
  public FsmVar value;

  public override void Reset()
  {
    this.array = (FsmArray) null;
    this.value = (FsmVar) null;
  }

  public override void OnEnter()
  {
    this.DoAddValue();
    this.Finish();
  }

  private void DoAddValue()
  {
    this.array.Resize(this.array.Length + 1);
    this.value.UpdateValue();
    this.array.Set(this.array.Length - 1, this.value.GetValue());
  }
}
