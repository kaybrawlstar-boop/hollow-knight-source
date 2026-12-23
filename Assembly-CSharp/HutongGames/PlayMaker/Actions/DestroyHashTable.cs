// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DestroyHashTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[HutongGames.PlayMaker.Tooltip("Destroys a PlayMakerHashTableProxy Component of a Game Object.")]
public class DestroyHashTable : HashTableActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker HashTable Proxy component")]
  [CheckForComponent(typeof (PlayMakerHashTableProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker HashTable proxy component ( necessary if several component coexists on the same GameObject")]
  [UIHint(UIHint.FsmString)]
  public FsmString reference;
  [ActionSection("Result")]
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the HashTable proxy component is destroyed")]
  public FsmEvent successEvent;
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the HashTable proxy component was not found")]
  public FsmEvent notFoundEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.successEvent = (FsmEvent) null;
    this.notFoundEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (this.SetUpHashTableProxyPointer(ownerDefaultTarget, this.reference.Value))
      this.DoDestroyHashTable(ownerDefaultTarget);
    else
      this.Fsm.Event(this.notFoundEvent);
    this.Finish();
  }

  private void DoDestroyHashTable(GameObject go)
  {
    foreach (PlayMakerHashTableProxy component in this.proxy.GetComponents<PlayMakerHashTableProxy>())
    {
      if (component.referenceName == this.reference.Value)
      {
        Object.Destroy((Object) component);
        this.Fsm.Event(this.successEvent);
        return;
      }
    }
    this.Fsm.Event(this.notFoundEvent);
  }
}
