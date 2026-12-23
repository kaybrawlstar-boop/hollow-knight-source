// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayContains
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[Tooltip("Check if an Array contains a value. Optionally get its index.")]
public class ArrayContains : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array Variable to use.")]
  public FsmArray array;
  [RequiredField]
  [MatchElementType("array")]
  [Tooltip("The value to check against in the array.")]
  public FsmVar value;
  [ActionSection("Result")]
  [Tooltip("The index of the value in the array.")]
  [UIHint(UIHint.Variable)]
  public FsmInt index;
  [Tooltip("Store in a bool whether it contains that element or not (described below)")]
  [UIHint(UIHint.Variable)]
  public FsmBool isContained;
  [Tooltip("Event sent if the array contains that element (described below)")]
  public FsmEvent isContainedEvent;
  [Tooltip("Event sent if the array does not contains that element (described below)")]
  public FsmEvent isNotContainedEvent;

  public override void Reset()
  {
    this.array = (FsmArray) null;
    this.value = (FsmVar) null;
    this.index = (FsmInt) null;
    this.isContained = (FsmBool) null;
    this.isContainedEvent = (FsmEvent) null;
    this.isNotContainedEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this.DoCheckContainsValue();
    this.Finish();
  }

  private void DoCheckContainsValue()
  {
    this.value.UpdateValue();
    int num = Array.IndexOf<object>(this.array.Values, this.value.GetValue());
    bool flag = num != -1;
    this.isContained.Value = flag;
    this.index.Value = num;
    if (flag)
      this.Fsm.Event(this.isContainedEvent);
    else
      this.Fsm.Event(this.isNotContainedEvent);
  }
}
