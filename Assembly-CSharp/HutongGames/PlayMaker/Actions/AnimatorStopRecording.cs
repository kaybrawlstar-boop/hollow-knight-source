// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AnimatorStopRecording
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Animator)]
[HutongGames.PlayMaker.Tooltip("Stops the animator record mode. It will lock the recording buffer's contents in its current state. The data get saved for subsequent playback with StartPlayback.")]
public class AnimatorStopRecording : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Animator))]
  [HutongGames.PlayMaker.Tooltip("The target. An Animator component and a PlayMakerAnimatorProxy component are required")]
  public FsmOwnerDefault gameObject;
  [ActionSection("Results")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The recorder StartTime")]
  public FsmFloat recorderStartTime;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The recorder StopTime")]
  public FsmFloat recorderStopTime;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.recorderStartTime = (FsmFloat) null;
    this.recorderStopTime = (FsmFloat) null;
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
      {
        component.StopRecording();
        this.recorderStartTime.Value = component.recorderStartTime;
        this.recorderStopTime.Value = component.recorderStopTime;
      }
      this.Finish();
    }
  }
}
