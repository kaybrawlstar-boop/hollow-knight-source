// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableEditKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Edit a key from a PlayMaker HashTable Proxy component (PlayMakerHashTableProxy)")]
public class HashTableEditKey : HashTableActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
  [CheckForComponent(typeof (PlayMakerHashTableProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker HashTable Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [RequiredField]
  [UIHint(UIHint.FsmString)]
  [Tooltip("The Key value to edit")]
  public FsmString key;
  [RequiredField]
  [UIHint(UIHint.FsmString)]
  [Tooltip("The Key value to edit")]
  public FsmString newKey;
  [ActionSection("Result")]
  [Tooltip("Event sent if this HashTable key does not exists")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent keyNotFoundEvent;
  [Tooltip("Event sent if this HashTable already contains the new key")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent newKeyExistsAlreadyEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.key = (FsmString) null;
    this.newKey = (FsmString) null;
    this.keyNotFoundEvent = (FsmEvent) null;
    this.newKeyExistsAlreadyEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.EditHashTableKey();
    this.Finish();
  }

  public void EditHashTableKey()
  {
    if (!this.isProxyValid())
      return;
    if (!this.proxy.hashTable.ContainsKey((object) this.key.Value))
      this.Fsm.Event(this.keyNotFoundEvent);
    else if (this.proxy.hashTable.ContainsKey((object) this.newKey.Value))
    {
      this.Fsm.Event(this.newKeyExistsAlreadyEvent);
    }
    else
    {
      this.proxy.hashTable[(object) this.newKey.Value] = this.proxy.hashTable[(object) this.key.Value];
      this.proxy.hashTable.Remove((object) this.key.Value);
    }
  }
}
