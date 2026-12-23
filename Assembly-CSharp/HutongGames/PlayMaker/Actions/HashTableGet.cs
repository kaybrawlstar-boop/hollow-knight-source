// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableGet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Gets an item from a PlayMaker HashTable Proxy component")]
public class HashTableGet : HashTableActions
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
  [Tooltip("The Key value for that hash set")]
  public FsmString key;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  public FsmVar result;
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when key is found")]
  public FsmEvent KeyFoundEvent;
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when key is not found")]
  public FsmEvent KeyNotFoundEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.key = (FsmString) null;
    this.KeyFoundEvent = (FsmEvent) null;
    this.KeyNotFoundEvent = (FsmEvent) null;
    this.result = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.Get();
    this.Finish();
  }

  public void Get()
  {
    if (!this.isProxyValid())
      return;
    if (!this.proxy.hashTable.ContainsKey((object) this.key.Value))
    {
      this.Fsm.Event(this.KeyNotFoundEvent);
    }
    else
    {
      PlayMakerUtils.ApplyValueToFsmVar(this.Fsm, this.result, this.proxy.hashTable[(object) this.key.Value]);
      this.Fsm.Event(this.KeyFoundEvent);
    }
  }
}
