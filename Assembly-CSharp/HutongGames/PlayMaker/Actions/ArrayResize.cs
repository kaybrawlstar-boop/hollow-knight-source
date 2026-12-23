// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayResize
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[Tooltip("Resize an array.")]
public class ArrayResize : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array Variable to resize")]
  public FsmArray array;
  [Tooltip("The new size of the array.")]
  public FsmInt newSize;
  [Tooltip("The event to trigger if the new size is out of range")]
  public FsmEvent sizeOutOfRangeEvent;

  public override void OnEnter()
  {
    if (this.newSize.Value >= 0)
    {
      this.array.Resize(this.newSize.Value);
    }
    else
    {
      this.LogError("Size out of range: " + this.newSize.Value.ToString());
      this.Fsm.Event(this.sizeOutOfRangeEvent);
    }
    this.Finish();
  }
}
