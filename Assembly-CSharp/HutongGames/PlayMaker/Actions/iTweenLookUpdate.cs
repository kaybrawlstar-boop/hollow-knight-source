// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.iTweenLookUpdate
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
[HutongGames.PlayMaker.Tooltip("Rotates a GameObject to look at a supplied Transform or Vector3 over time.")]
public class iTweenLookUpdate : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Look at a transform position.")]
  public FsmGameObject transformTarget;
  [HutongGames.PlayMaker.Tooltip("A target position the GameObject will look at. If Transform Target is defined this is used as a look offset.")]
  public FsmVector3 vectorTarget;
  [HutongGames.PlayMaker.Tooltip("The time in seconds the animation will take to complete.")]
  public FsmFloat time;
  [HutongGames.PlayMaker.Tooltip("Restricts rotation to the supplied axis only. Just put there strinc like 'x' or 'xz'")]
  public iTweenFsmAction.AxisRestriction axis;
  private Hashtable hash;
  private GameObject go;

  public override void Reset()
  {
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.transformTarget = fsmGameObject;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.vectorTarget = fsmVector3;
    this.time = (FsmFloat) 1f;
    this.axis = iTweenFsmAction.AxisRestriction.none;
  }

  public override void OnEnter()
  {
    this.hash = new Hashtable();
    this.go = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((UnityEngine.Object) this.go == (UnityEngine.Object) null)
    {
      this.Finish();
    }
    else
    {
      if (this.transformTarget.IsNone)
        this.hash.Add((object) "looktarget", (object) (this.vectorTarget.IsNone ? Vector3.zero : this.vectorTarget.Value));
      else if (this.vectorTarget.IsNone)
        this.hash.Add((object) "looktarget", (object) this.transformTarget.Value.transform);
      else
        this.hash.Add((object) "looktarget", (object) (this.transformTarget.Value.transform.position + this.vectorTarget.Value));
      this.hash.Add((object) "time", (object) (float) (this.time.IsNone ? 1.0 : (double) this.time.Value));
      this.hash.Add((object) "axis", this.axis == iTweenFsmAction.AxisRestriction.none ? (object) "" : (object) Enum.GetName(typeof (iTweenFsmAction.AxisRestriction), (object) this.axis));
      this.DoiTween();
    }
  }

  public override void OnExit()
  {
  }

  public override void OnUpdate()
  {
    this.hash.Remove((object) "looktarget");
    if (this.transformTarget.IsNone)
      this.hash.Add((object) "looktarget", (object) (this.vectorTarget.IsNone ? Vector3.zero : this.vectorTarget.Value));
    else if (this.vectorTarget.IsNone)
      this.hash.Add((object) "looktarget", (object) this.transformTarget.Value.transform);
    else
      this.hash.Add((object) "looktarget", (object) (this.transformTarget.Value.transform.position + this.vectorTarget.Value));
    this.DoiTween();
  }

  private void DoiTween() => iTween.LookUpdate(this.go, this.hash);
}
