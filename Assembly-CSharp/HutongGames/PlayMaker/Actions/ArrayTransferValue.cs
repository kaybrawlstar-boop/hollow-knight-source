// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayTransferValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[NoActionTargets]
[ActionCategory(ActionCategory.Array)]
[Tooltip("Transfer a value from one array to another, basically a copy/cut paste action on steroids.")]
public class ArrayTransferValue : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array Variable source.")]
  public FsmArray arraySource;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [Tooltip("The Array Variable target.")]
  public FsmArray arrayTarget;
  [MatchFieldType("array")]
  [Tooltip("The index to transfer.")]
  public FsmInt indexToTransfer;
  [ActionSection("Transfer Options")]
  [ObjectType(typeof (ArrayTransferValue.ArrayTransferType))]
  public FsmEnum copyType;
  [ObjectType(typeof (ArrayTransferValue.ArrayPasteType))]
  public FsmEnum pasteType;
  [ActionSection("Result")]
  [Tooltip("Event sent if this array source does not contains that element (described below)")]
  public FsmEvent indexOutOfRange;

  public override void Reset()
  {
    this.arraySource = (FsmArray) null;
    this.arrayTarget = (FsmArray) null;
    this.indexToTransfer = (FsmInt) null;
    this.copyType = (FsmEnum) (Enum) (Enum) ArrayTransferValue.ArrayTransferType.Copy;
    this.pasteType = (FsmEnum) (Enum) (Enum) ArrayTransferValue.ArrayPasteType.AsLastItem;
  }

  public override void OnEnter()
  {
    this.DoTransferValue();
    this.Finish();
  }

  private void DoTransferValue()
  {
    if (this.arraySource.IsNone || this.arrayTarget.IsNone)
      return;
    int index = this.indexToTransfer.Value;
    if (index < 0 || index >= this.arraySource.Length)
    {
      this.Fsm.Event(this.indexOutOfRange);
    }
    else
    {
      object obj = this.arraySource.Values[index];
      if ((ArrayTransferValue.ArrayTransferType) this.copyType.Value == ArrayTransferValue.ArrayTransferType.Cut)
      {
        List<object> objectList = new List<object>((IEnumerable<object>) this.arraySource.Values);
        objectList.RemoveAt(index);
        this.arraySource.Values = objectList.ToArray();
      }
      else if ((ArrayTransferValue.ArrayTransferType) this.copyType.Value == ArrayTransferValue.ArrayTransferType.nullify)
        this.arraySource.Values.SetValue((object) null, index);
      if ((ArrayTransferValue.ArrayPasteType) this.pasteType.Value == ArrayTransferValue.ArrayPasteType.AsFirstItem)
      {
        List<object> objectList = new List<object>((IEnumerable<object>) this.arrayTarget.Values);
        objectList.Insert(0, obj);
        this.arrayTarget.Values = objectList.ToArray();
      }
      else if ((ArrayTransferValue.ArrayPasteType) this.pasteType.Value == ArrayTransferValue.ArrayPasteType.AsLastItem)
      {
        this.arrayTarget.Resize(this.arrayTarget.Length + 1);
        this.arrayTarget.Set(this.arrayTarget.Length - 1, obj);
      }
      else if ((ArrayTransferValue.ArrayPasteType) this.pasteType.Value == ArrayTransferValue.ArrayPasteType.InsertAtSameIndex)
      {
        if (index >= this.arrayTarget.Length)
          this.Fsm.Event(this.indexOutOfRange);
        List<object> objectList = new List<object>((IEnumerable<object>) this.arrayTarget.Values);
        objectList.Insert(index, obj);
        this.arrayTarget.Values = objectList.ToArray();
      }
      else
      {
        if ((ArrayTransferValue.ArrayPasteType) this.pasteType.Value != ArrayTransferValue.ArrayPasteType.ReplaceAtSameIndex)
          return;
        if (index >= this.arrayTarget.Length)
          this.Fsm.Event(this.indexOutOfRange);
        else
          this.arrayTarget.Set(index, obj);
      }
    }
  }

  public enum ArrayTransferType
  {
    Copy,
    Cut,
    nullify,
  }

  public enum ArrayPasteType
  {
    AsFirstItem,
    AsLastItem,
    InsertAtSameIndex,
    ReplaceAtSameIndex,
  }
}
