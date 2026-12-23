// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.iTweenMoveAdd
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("iTween")]
[HutongGames.PlayMaker.Tooltip("Translates a GameObject's position over time.")]
public class iTweenMoveAdd : iTweenFsmAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("iTween ID. If set you can use iTween Stop action to stop it by its id.")]
  public FsmString id;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("A vector that will be added to a GameObjects position.")]
  public FsmVector3 vector;
  [HutongGames.PlayMaker.Tooltip("For the time in seconds the animation will take to complete.")]
  public FsmFloat time;
  [HutongGames.PlayMaker.Tooltip("For the time in seconds the animation will wait before beginning.")]
  public FsmFloat delay;
  [HutongGames.PlayMaker.Tooltip("Can be used instead of time to allow animation based on speed. When you define speed the time variable is ignored.")]
  public FsmFloat speed;
  [HutongGames.PlayMaker.Tooltip("For the shape of the easing curve applied to the animation.")]
  public iTween.EaseType easeType = iTween.EaseType.linear;
  [HutongGames.PlayMaker.Tooltip("For the type of loop to apply once the animation has completed.")]
  public iTween.LoopType loopType;
  public Space space;
  [ActionSection("LookAt")]
  [HutongGames.PlayMaker.Tooltip("For whether or not the GameObject will orient to its direction of travel. False by default.")]
  public FsmBool orientToPath;
  [HutongGames.PlayMaker.Tooltip("A target object the GameObject will look at.")]
  public FsmGameObject lookAtObject;
  [HutongGames.PlayMaker.Tooltip("A target position the GameObject will look at.")]
  public FsmVector3 lookAtVector;
  [HutongGames.PlayMaker.Tooltip("The time in seconds the object will take to look at either the Look At Target or Orient To Path. 0 by default")]
  public FsmFloat lookTime;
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
    FsmVector3 fsmVector3_1 = new FsmVector3();
    fsmVector3_1.UseVariable = true;
    this.vector = fsmVector3_1;
    FsmFloat fsmFloat = new FsmFloat();
    fsmFloat.UseVariable = true;
    this.speed = fsmFloat;
    this.space = Space.World;
    this.orientToPath = (FsmBool) false;
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.lookAtObject = fsmGameObject;
    FsmVector3 fsmVector3_2 = new FsmVector3();
    fsmVector3_2.UseVariable = true;
    this.lookAtVector = fsmVector3_2;
    this.lookTime = (FsmFloat) 0.0f;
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
    Hashtable args = new Hashtable();
    args.Add((object) "amount", (object) (this.vector.IsNone ? Vector3.zero : this.vector.Value));
    args.Add(this.speed.IsNone ? (object) "time" : (object) "speed", (object) (float) (this.speed.IsNone ? (this.time.IsNone ? 1.0 : (double) this.time.Value) : (double) this.speed.Value));
    args.Add((object) "delay", (object) (float) (this.delay.IsNone ? 0.0 : (double) this.delay.Value));
    args.Add((object) "easetype", (object) this.easeType);
    args.Add((object) "looptype", (object) this.loopType);
    args.Add((object) "oncomplete", (object) "iTweenOnComplete");
    args.Add((object) "oncompleteparams", (object) this.itweenID);
    args.Add((object) "onstart", (object) "iTweenOnStart");
    args.Add((object) "onstartparams", (object) this.itweenID);
    args.Add((object) "ignoretimescale", (object) (bool) (this.realTime.IsNone ? 0 : (this.realTime.Value ? 1 : 0)));
    args.Add((object) "space", (object) this.space);
    args.Add((object) "name", this.id.IsNone ? (object) "" : (object) this.id.Value);
    args.Add((object) "axis", this.axis == iTweenFsmAction.AxisRestriction.none ? (object) "" : (object) Enum.GetName(typeof (iTweenFsmAction.AxisRestriction), (object) this.axis));
    if (!this.orientToPath.IsNone)
      args.Add((object) "orienttopath", (object) this.orientToPath.Value);
    if (!this.lookAtObject.IsNone)
      args.Add((object) "looktarget", (object) (this.lookAtVector.IsNone ? this.lookAtObject.Value.transform.position : this.lookAtObject.Value.transform.position + this.lookAtVector.Value));
    else if (!this.lookAtVector.IsNone)
      args.Add((object) "looktarget", (object) this.lookAtVector.Value);
    if (!this.lookAtObject.IsNone || !this.lookAtVector.IsNone)
      args.Add((object) "looktime", (object) (float) (this.lookTime.IsNone ? 0.0 : (double) this.lookTime.Value));
    this.itweenType = "move";
    iTween.MoveAdd(ownerDefaultTarget, args);
  }
}
