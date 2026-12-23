// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAnimatorHumanScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Returns the scale of the current Avatar for a humanoid rig, (1 by default if the rig is generic).\n The scale is relative to Unity's Default Avatar")]
public class GetAnimatorHumanScale : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The Target. An Animator component is required")]
  public FsmOwnerDefault gameObject;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("the scale of the current Avatar")]
  public FsmFloat humanScale;
  private Animator _animator;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.humanScale = (FsmFloat) null;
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
        this.DoGetHumanScale();
        this.Finish();
      }
    }
  }

  private void DoGetHumanScale()
  {
    if ((Object) this._animator == (Object) null)
      return;
    this.humanScale.Value = this._animator.humanScale;
  }
}
