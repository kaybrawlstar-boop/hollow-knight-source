// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAnimatorIsHuman
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Returns true if the current rig is humanoid, false if it is generic. Can also sends events")]
public class GetAnimatorIsHuman : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The Target. An Animator component is required")]
  public FsmOwnerDefault gameObject;
  [ActionSection("Results")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("True if the current rig is humanoid, False if it is generic")]
  public FsmBool isHuman;
  [HutongGames.PlayMaker.Tooltip("Event send if rig is humanoid")]
  public FsmEvent isHumanEvent;
  [HutongGames.PlayMaker.Tooltip("Event send if rig is generic")]
  public FsmEvent isGenericEvent;
  private Animator _animator;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.isHuman = (FsmBool) null;
    this.isHumanEvent = (FsmEvent) null;
    this.isGenericEvent = (FsmEvent) null;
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
      this._animator = ownerDefaultTarget.GetComponent<Animator>();
      if ((Object) this._animator == (Object) null)
      {
        this.Finish();
      }
      else
      {
        this.DoCheckIsHuman();
        this.Finish();
      }
    }
  }

  private void DoCheckIsHuman()
  {
    if ((Object) this._animator == (Object) null)
      return;
    bool isHuman = this._animator.isHuman;
    if (!this.isHuman.IsNone)
      this.isHuman.Value = isHuman;
    if (isHuman)
      this.Fsm.Event(this.isHumanEvent);
    else
      this.Fsm.Event(this.isGenericEvent);
  }
}
