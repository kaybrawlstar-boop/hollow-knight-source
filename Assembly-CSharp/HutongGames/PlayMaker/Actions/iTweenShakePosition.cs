// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.iTweenShakePosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("iTween")]
[HutongGames.PlayMaker.Tooltip("Randomly shakes a GameObject's position by a diminishing amount over time.")]
public class iTweenShakePosition : iTweenFsmAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("iTween ID. If set you can use iTween Stop action to stop it by its id.")]
  public FsmString id;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("A vector shake range.")]
  public FsmVector3 vector;
  [HutongGames.PlayMaker.Tooltip("The time in seconds the animation will take to complete.")]
  public FsmFloat time;
  [HutongGames.PlayMaker.Tooltip("The time in seconds the animation will wait before beginning.")]
  public FsmFloat delay;
  [HutongGames.PlayMaker.Tooltip("The type of loop to apply once the animation has completed.")]
  public iTween.LoopType loopType;
  public Space space;
  [HutongGames.PlayMaker.Tooltip("Restricts rotation to the supplied axis only. Just put there strinc like 'x' or 'xz'")]
  public iTweenFsmAction.AxisRestriction axis;

  public override void Reset()
  {
    base.Reset();
    FsmString fsmString = new FsmString();
    fsmString.UseVariable = true;
    this.id = fsmString;
    this.time = (FsmFloat) 1f;
    this.delay = (FsmFloat) 0.0f;
    this.loopType = iTween.LoopType.none;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.vector = fsmVector3;
    this.space = Space.World;
    this.axis = iTweenFsmAction.AxisRestriction.none;
  }

  public override void OnEnter()
  {
    this.OnEnteriTween(this.gameObject);
    if (this.loopType != iTween.LoopType.none)
      this.IsLoop(true);
    this.DoiTween();
  }

  public override void OnExit() => this.OnExitiTween(this.gameObject);

  private void DoiTween()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((UnityEngine.Object) ownerDefaultTarget == (UnityEngine.Object) null)
      return;
    Vector3 zero = Vector3.zero;
    if (!this.vector.IsNone)
      zero = this.vector.Value;
    this.itweenType = "shake";
    iTween.ShakePosition(ownerDefaultTarget, iTween.Hash((object) "amount", (object) zero, (object) "name", this.id.IsNone ? (object) "" : (object) this.id.Value, (object) "time", (object) (float) (this.time.IsNone ? 1.0 : (double) this.time.Value), (object) "delay", (object) (float) (this.delay.IsNone ? 0.0 : (double) this.delay.Value), (object) "looptype", (object) this.loopType, (object) "oncomplete", (object) "iTweenOnComplete", (object) "oncompleteparams", (object) this.itweenID, (object) "onstart", (object) "iTweenOnStart", (object) "onstartparams", (object) this.itweenID, (object) "ignoretimescale", (object) (bool) (this.realTime.IsNone ? 0 : (this.realTime.Value ? 1 : 0)), (object) "space", (object) this.space, (object) "axis", this.axis == iTweenFsmAction.AxisRestriction.none ? (object) "" : (object) Enum.GetName(typeof (iTweenFsmAction.AxisRestriction), (object) this.axis)));
  }
}
