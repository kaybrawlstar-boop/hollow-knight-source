// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableValues
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[HutongGames.PlayMaker.Tooltip("Store all the values of a PlayMaker HashTable Proxy component (PlayMakerHashTableProxy) into a PlayMaker arrayList Proxy component (PlayMakerArrayListProxy).")]
public class HashTableValues : HashTableActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
  [CheckForComponent(typeof (PlayMakerHashTableProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker HashTable Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("Result")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component that will store the values")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault arrayListGameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component that will store the values ( necessary if several component coexists on the same GameObject")]
  public FsmString arrayListReference;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.arrayListGameObject = (FsmOwnerDefault) null;
    this.arrayListReference = (FsmString) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpHashTableProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.doHashTableValues();
    this.Finish();
  }

  public void doHashTableValues()
  {
    if (!this.isProxyValid())
      return;
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.arrayListGameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    PlayMakerArrayListProxy listProxyPointer = this.GetArrayListProxyPointer(ownerDefaultTarget, this.arrayListReference.Value, false);
    if (!((Object) listProxyPointer != (Object) null))
      return;
    listProxyPointer.arrayList.AddRange(this.proxy.hashTable.Values);
  }
}
