// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableContainsKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Check if a key exists in a PlayMaker HashTable Proxy component (PlayMakerHashTablePRoxy)")]
public class HashTableContainsKey : HashTableActions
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
  [Tooltip("The Key value to check for")]
  public FsmString key;
  [UIHint(UIHint.FsmBool)]
  [Tooltip("Store the result of the test")]
  public FsmBool containsKey;
  [ActionSection("Result")]
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when key is found")]
  public FsmEvent keyFoundEvent;
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when key is not found")]
  public FsmEvent keyNotFoundEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.key = (FsmString) null;
    this.containsKey = (FsmBool) null;
    this.keyFoundEvent = (FsmEvent) null;
    this.keyNotFoundEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.checkIfContainsKey();
    this.Finish();
  }

  public void checkIfContainsKey()
  {
    if (!this.isProxyValid())
      return;
    this.containsKey.Value = this.proxy.hashTable.ContainsKey((object) this.key.Value);
    if (this.containsKey.Value)
      this.Fsm.Event(this.keyFoundEvent);
    else
      this.Fsm.Event(this.keyNotFoundEvent);
  }
}
