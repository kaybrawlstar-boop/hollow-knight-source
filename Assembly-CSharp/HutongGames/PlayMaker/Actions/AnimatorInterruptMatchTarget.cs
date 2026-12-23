// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AnimatorInterruptMatchTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Interrupts the automatic target matching. CompleteMatch will make the gameobject match the target completely at the next frame.")]
public class AnimatorInterruptMatchTarget : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The target. An Animator component is required")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Will make the gameobject match the target completely at the next frame")]
  public FsmBool completeMatch;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.completeMatch = (FsmBool) true;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
    {
      this.Finish();
    }
    else
    {
      Animator component = ownerDefaultTarget.GetComponent<Animator>();
      if ((Object) component != (Object) null)
        component.InterruptMatchTarget(this.completeMatch.Value);
      this.Finish();
    }
  }
}
