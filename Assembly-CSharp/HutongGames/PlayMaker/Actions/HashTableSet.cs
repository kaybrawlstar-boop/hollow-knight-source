// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[Tooltip("Set an key/value pair to a PlayMaker HashTable Proxy component (PlayMakerHashTableProxy)")]
public class HashTableSet : HashTableActions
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
  [Tooltip("The variable to set.")]
  public FsmVar variable;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.key = (FsmString) null;
    this.variable = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.SetHashTable();
    this.Finish();
  }

  public void SetHashTable()
  {
    if (!this.isProxyValid())
      return;
    this.proxy.hashTable[(object) this.key.Value] = PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.variable);
  }
}
