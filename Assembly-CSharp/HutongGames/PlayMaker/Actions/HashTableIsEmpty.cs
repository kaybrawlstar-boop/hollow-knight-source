// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableIsEmpty
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Check if an HashTable Proxy component is empty.")]
public class HashTableIsEmpty : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker HashTable Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("Result")]
  [Tooltip("Store in a bool wether it is empty or not")]
  [UIHint(UIHint.Variable)]
  public FsmBool isEmpty;
  [Tooltip("Event sent if this HashTable is empty ")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent isEmptyEvent;
  [Tooltip("Event sent if this HashTable is not empty")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent isNotEmptyEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.isEmpty = (FsmBool) null;
    this.isEmptyEvent = (FsmEvent) null;
    this.isNotEmptyEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    bool flag = this.GetHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value, true).hashTable.Count == 0;
    this.isEmpty.Value = flag;
    if (flag)
      this.Fsm.Event(this.isEmptyEvent);
    else
      this.Fsm.Event(this.isNotEmptyEvent);
    this.Finish();
  }
}
