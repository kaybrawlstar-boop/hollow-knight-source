// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableGetMany
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Gets items from a PlayMaker HashTable Proxy component")]
public class HashTableGetMany : HashTableActions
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
  [Tooltip("The Key value for that hash set")]
  public FsmString[] keys;
  [Tooltip("The value for that key")]
  [UIHint(UIHint.Variable)]
  public FsmVar[] results;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.keys = (FsmString[]) null;
    this.results = (FsmVar[]) null;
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
    for (int index = 0; index < this.keys.Length; ++index)
    {
      if (this.proxy.hashTable.ContainsKey((object) this.keys[index].Value))
        PlayMakerUtils.ApplyValueToFsmVar(this.Fsm, this.results[index], this.proxy.hashTable[(object) this.keys[index].Value]);
    }
  }
}
