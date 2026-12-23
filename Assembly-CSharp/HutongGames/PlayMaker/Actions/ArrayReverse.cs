// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayReverse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[Tooltip("Reverse the order of items in an Array.")]
public class ArrayReverse : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array to reverse.")]
  public FsmArray array;

  public override void Reset() => this.array = (FsmArray) null;

  public override void OnEnter()
  {
    List<object> objectList = new List<object>((IEnumerable<object>) this.array.Values);
    objectList.Reverse();
    this.array.Values = objectList.ToArray();
    this.Finish();
  }
}
