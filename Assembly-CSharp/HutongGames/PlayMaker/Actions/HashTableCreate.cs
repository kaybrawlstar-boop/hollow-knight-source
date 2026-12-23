// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.HashTableCreate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/HashTable")]
[HutongGames.PlayMaker.Tooltip("Adds a PlayMakerHashTableProxy Component to a Game Object. Use this to create arrayList on the fly instead of during authoring.\n Optionally remove the HashTable component on exiting the state.\n Simply point to existing if the reference exists already.")]
public class HashTableCreate : HashTableActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to add the Hashtable Component to.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker arrayList proxy component ( necessary if several component coexists on the same GameObject")]
  [UIHint(UIHint.FsmString)]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("Remove the Component when this State is exited.")]
  public FsmBool removeOnExit;
  [ActionSection("Result")]
  [UIHint(UIHint.FsmEvent)]
  [HutongGames.PlayMaker.Tooltip("The event to trigger if the hashtable exists already")]
  public FsmEvent alreadyExistsEvent;
  private PlayMakerHashTableProxy addedComponent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.alreadyExistsEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    this.DoAddPlayMakerHashTable();
    this.Finish();
  }

  public override void OnExit()
  {
    if (!this.removeOnExit.Value || !((Object) this.addedComponent != (Object) null))
      return;
    Object.Destroy((Object) this.addedComponent);
  }

  private void DoAddPlayMakerHashTable()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) this.GetHashTableProxyPointer(ownerDefaultTarget, this.reference.Value, true) != (Object) null)
    {
      this.Fsm.Event(this.alreadyExistsEvent);
    }
    else
    {
      this.addedComponent = ownerDefaultTarget.AddComponent<PlayMakerHashTableProxy>();
      if ((Object) this.addedComponent == (Object) null)
        Debug.LogError((object) "Can't add PlayMakerHashTableProxy");
      else
        this.addedComponent.referenceName = this.reference.Value;
    }
  }
}
