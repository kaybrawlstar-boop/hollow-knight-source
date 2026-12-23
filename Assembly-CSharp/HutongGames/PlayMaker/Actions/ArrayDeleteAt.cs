// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayDeleteAt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[Tooltip("Delete the item at an index. Index must be between 0 and the number of items -1. First item is index 0.")]
public class ArrayDeleteAt : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array Variable to use.")]
  public FsmArray array;
  [Tooltip("The index into the array.")]
  public FsmInt index;
  [ActionSection("Result")]
  [Tooltip("The event to trigger if the index is out of range")]
  public FsmEvent indexOutOfRangeEvent;

  public override void Reset()
  {
    this.array = (FsmArray) null;
    this.index = (FsmInt) null;
    this.indexOutOfRangeEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this.DoDeleteAt();
    this.Finish();
  }

  private void DoDeleteAt()
  {
    if (this.index.Value >= 0 && this.index.Value < this.array.Length)
    {
      List<object> objectList = new List<object>((IEnumerable<object>) this.array.Values);
      objectList.RemoveAt(this.index.Value);
      this.array.Values = objectList.ToArray();
    }
    else
      this.Fsm.Event(this.indexOutOfRangeEvent);
  }
}
