// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiCanvasEnableRaycastFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Enable or disable the raycasting of events via PlayMakerUGuiCanvasRaycastFilterEventsProxy component. Optionally reset on state exit")]
public class uGuiCanvasEnableRaycastFilter : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (PlayMakerUGuiCanvasRaycastFilterEventsProxy))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the PlayMakerUGuiCanvasRaycastFilterEventsProxy component.")]
  public FsmOwnerDefault gameObject;
  public FsmBool enableRaycasting;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  public bool everyFrame;
  private PlayMakerUGuiCanvasRaycastFilterEventsProxy _comp;
  private bool _originalValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.enableRaycasting = (FsmBool) false;
    this.resetOnExit = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
    {
      this._comp = ownerDefaultTarget.GetComponent<PlayMakerUGuiCanvasRaycastFilterEventsProxy>();
      this._originalValue = this._comp.RayCastingEnabled;
    }
    this.DoAction();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoAction();

  private void DoAction()
  {
    if (!((Object) this._comp != (Object) null))
      return;
    this._comp.RayCastingEnabled = this.enableRaycasting.Value;
  }

  public override void OnExit()
  {
    if ((Object) this._comp == (Object) null || !this.resetOnExit.Value)
      return;
    this._comp.RayCastingEnabled = this._originalValue;
  }
}
