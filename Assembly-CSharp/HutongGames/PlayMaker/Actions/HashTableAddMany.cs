// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableAddMany
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Add key/value pairs to a PlayMaker HashTable Proxy component (PlayMakerHashTableProxy).")]
public class HashTableAddMany : HashTableActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
  [CheckForComponent(typeof (PlayMakerHashTableProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker HashTable Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("Data")]
  [CompoundArray("Count", "Key", "Value")]
  [RequiredField]
  [UIHint(UIHint.FsmString)]
  [Tooltip("The Key")]
  public FsmString[] keys;
  [RequiredField]
  [Tooltip("The value for that key")]
  public FsmVar[] variables;
  [ActionSection("Result")]
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when elements are added")]
  public FsmEvent successEvent;
  [UIHint(UIHint.FsmEvent)]
  [Tooltip("The event to trigger when elements exists already")]
  public FsmEvent keyExistsAlreadyEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.keys = (FsmString[]) null;
    this.variables = (FsmVar[]) null;
    this.successEvent = (FsmEvent) null;
    this.keyExistsAlreadyEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
    {
      if (this.keyExistsAlreadyEvent != null)
      {
        foreach (FsmString key in this.keys)
        {
          if (this.proxy.hashTable.ContainsKey((object) key.Value))
          {
            this.Fsm.Event(this.keyExistsAlreadyEvent);
            this.Finish();
          }
        }
      }
      this.AddToHashTable();
      this.Fsm.Event(this.successEvent);
    }
    this.Finish();
  }

  public void AddToHashTable()
  {
    if (!this.isProxyValid())
      return;
    for (int index = 0; index < this.keys.Length; ++index)
      this.proxy.hashTable.Add((object) this.keys[index].Value, PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variables[index]));
  }
}
