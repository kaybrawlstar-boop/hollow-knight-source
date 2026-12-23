// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableAdd
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Add an key/value pair to a PlayMaker HashTable Proxy component (PlayMakerHashTableProxy).")]
public class HashTableAdd : HashTableActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
  [CheckForComponent(typeof (PlayMakerHashTableProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker HashTable Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("Data")]
  [RequiredField]
  [UIHint(UIHint.FsmString)]
  [Tooltip("The Key value for that hash set")]
  public FsmString key;
  [RequiredField]
  [Tooltip("The variable to add.")]
  public FsmVar variable;
  [ActionSection("Result")]
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when element is added")]
  public FsmEvent successEvent;
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when element exists already")]
  public FsmEvent keyExistsAlreadyEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.key = (FsmString) null;
    this.variable = (FsmVar) null;
    this.successEvent = (FsmEvent) null;
    this.keyExistsAlreadyEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
    {
      if (this.proxy.hashTable.ContainsKey((object) this.key.Value))
      {
        this.Fsm.Event(this.keyExistsAlreadyEvent);
      }
      else
      {
        this.AddToHashTable();
        this.Fsm.Event(this.successEvent);
      }
    }
    this.Finish();
  }

  public void AddToHashTable()
  {
    if (!this.isProxyValid())
      return;
    this.proxy.hashTable.Add((object) this.key.Value, PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variable));
  }
}
