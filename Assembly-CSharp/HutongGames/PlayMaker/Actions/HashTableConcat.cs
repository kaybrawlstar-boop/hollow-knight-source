// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableConcat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Concat joins two or more hashTable proxy components. if a target is specified, the method use the target store the concatenation, else the ")]
public class HashTableConcat : HashTableActions
{
  [ActionSection("Storage")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
  [CheckForComponent(typeof (PlayMakerHashTableProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker HashTable Proxy component to store the concatenation ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("HashTables to concatenate")]
  [CompoundArray("HashTables", "HashTable GameObject", "Reference")]
  [RequiredField]
  [Tooltip("The GameObject with the PlayMaker HashTable Proxy component to copy to")]
  [ObjectType(typeof (PlayMakerHashTableProxy))]
  public FsmOwnerDefault[] hashTableGameObjectTargets;
  [Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component to copy to ( necessary if several component coexists on the same GameObject")]
  public FsmString[] referenceTargets;
  [Tooltip("Overwrite existing key with new values")]
  [UIHint(UIHint.FsmBool)]
  public FsmBool overwriteExistingKey;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.hashTableGameObjectTargets = (FsmOwnerDefault[]) null;
    this.referenceTargets = (FsmString[]) null;
    this.overwriteExistingKey = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoHashTableConcat(this.proxy.hashTable);
    this.Finish();
  }

  public void DoHashTableConcat(Hashtable source)
  {
    if (!this.isProxyValid())
      return;
    for (int index = 0; index < this.hashTableGameObjectTargets.Length; ++index)
    {
      if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.hashTableGameObjectTargets[index]), this.referenceTargets[index].Value) && this.isProxyValid())
      {
        foreach (object key in (IEnumerable) this.proxy.hashTable.Keys)
        {
          if (source.ContainsKey(key))
          {
            if (this.overwriteExistingKey.Value)
              source[key] = this.proxy.hashTable[key];
          }
          else
            source[key] = this.proxy.hashTable[key];
        }
      }
    }
  }
}
