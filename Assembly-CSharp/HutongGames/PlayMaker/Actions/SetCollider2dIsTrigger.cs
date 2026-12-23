// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetCollider2dIsTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics2D)]
[HutongGames.PlayMaker.Tooltip("Set the isTrigger option of a Collider2D. Optionally set all collider2D found on the gameobject Target.")]
public class SetCollider2dIsTrigger : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Collider2D))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Collider2D attached")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The flag value")]
  public FsmBool isTrigger;
  [HutongGames.PlayMaker.Tooltip("Set all Colliders on the GameObject target")]
  public bool setAllColliders;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isTrigger = (FsmBool) false;
    this.setAllColliders = false;
  }

  public override void OnEnter()
  {
    this.DoSetIsTrigger();
    this.Finish();
  }

  private void DoSetIsTrigger()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    if (this.setAllColliders)
    {
      foreach (Collider2D component in ownerDefaultTarget.GetComponents<Collider2D>())
        component.isTrigger = this.isTrigger.Value;
    }
    else
    {
      if (!((Object) ownerDefaultTarget.GetComponent<Collider2D>() != (Object) null))
        return;
      ownerDefaultTarget.GetComponent<Collider2D>().isTrigger = this.isTrigger.Value;
    }
  }
}
