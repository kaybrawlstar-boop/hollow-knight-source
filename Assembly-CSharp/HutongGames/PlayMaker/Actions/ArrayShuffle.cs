// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayShuffle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[HutongGames.PlayMaker.Tooltip("Shuffle values in an array. Optionally set a start index and range to shuffle only part of the array.")]
public class ArrayShuffle : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The Array to shuffle.")]
  public FsmArray array;
  [HutongGames.PlayMaker.Tooltip("Optional start Index for the shuffling. Leave it to none or 0 for no effect")]
  public FsmInt startIndex;
  [HutongGames.PlayMaker.Tooltip("Optional range for the shuffling, starting at the start index if greater than 0. Leave it to none or 0 for no effect, it will shuffle the whole array")]
  public FsmInt shufflingRange;

  public override void Reset()
  {
    this.array = (FsmArray) null;
    FsmInt fsmInt1 = new FsmInt();
    fsmInt1.UseVariable = true;
    this.startIndex = fsmInt1;
    FsmInt fsmInt2 = new FsmInt();
    fsmInt2.UseVariable = true;
    this.shufflingRange = fsmInt2;
  }

  public override void OnEnter()
  {
    List<object> objectList = new List<object>((IEnumerable<object>) this.array.Values);
    int minInclusive = 0;
    int b = objectList.Count - 1;
    if (this.startIndex.Value > 0)
      minInclusive = Mathf.Min(this.startIndex.Value, b);
    if (this.shufflingRange.Value > 0)
      b = Mathf.Min(objectList.Count - 1, minInclusive + this.shufflingRange.Value);
    for (int index1 = b; index1 > minInclusive; --index1)
    {
      int index2 = Random.Range(minInclusive, index1 + 1);
      object obj = objectList[index1];
      objectList[index1] = objectList[index2];
      objectList[index2] = obj;
    }
    this.array.Values = objectList.ToArray();
    this.Finish();
  }
}
