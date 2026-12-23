// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAnimatorCurrentStateInfoIsTag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Does tag match the tag of the active state in the statemachine")]
public class GetAnimatorCurrentStateInfoIsTag : FsmStateActionAnimatorBase
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The target. An Animator component is required")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The layer's index")]
  public FsmInt layerIndex;
  [HutongGames.PlayMaker.Tooltip("The tag to check the layer against.")]
  public FsmString tag;
  [ActionSection("Results")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("True if tag matches")]
  public FsmBool tagMatch;
  [HutongGames.PlayMaker.Tooltip("Event send if tag matches")]
  public FsmEvent tagMatchEvent;
  [HutongGames.PlayMaker.Tooltip("Event send if tag matches")]
  public FsmEvent tagDoNotMatchEvent;
  private Animator _animator;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = (FsmOwnerDefault) null;
    this.layerIndex = (FsmInt) null;
    this.tag = (FsmString) null;
    this.tagMatch = (FsmBool) null;
    this.tagMatchEvent = (FsmEvent) null;
    this.tagDoNotMatchEvent = (FsmEvent) null;
    this.everyFrame = false;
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
        this.IsTag();
        if (this.everyFrame)
          return;
        this.Finish();
      }
    }
  }

  public override void OnActionUpdate() => this.IsTag();

  private void IsTag()
  {
    if (!((Object) this._animator != (Object) null))
      return;
    if (this._animator.GetCurrentAnimatorStateInfo(this.layerIndex.Value).IsTag(this.tag.Value))
    {
      this.tagMatch.Value = true;
      this.Fsm.Event(this.tagMatchEvent);
    }
    else
    {
      this.tagMatch.Value = false;
      this.Fsm.Event(this.tagDoNotMatchEvent);
    }
  }
}
