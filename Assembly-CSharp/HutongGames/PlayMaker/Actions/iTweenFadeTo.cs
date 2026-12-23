// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.iTweenFadeTo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("iTween")]
[HutongGames.PlayMaker.Tooltip("Changes a GameObject's opacity over time.")]
public class iTweenFadeTo : iTweenFsmAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("iTween ID. If set you can use iTween Stop action to stop it by its id.")]
  public FsmString id;
  [HutongGames.PlayMaker.Tooltip("The end alpha value of the animation.")]
  public FsmFloat alpha;
  [HutongGames.PlayMaker.Tooltip("Whether or not to include children of this GameObject. True by default.")]
  public FsmBool includeChildren;
  [HutongGames.PlayMaker.Tooltip("Which color of a shader to use. Uses '_Color' by default.")]
  public FsmString namedValueColor;
  [HutongGames.PlayMaker.Tooltip("The time in seconds the animation will take to complete.")]
  public FsmFloat time;
  [HutongGames.PlayMaker.Tooltip("The time in seconds the animation will wait before beginning.")]
  public FsmFloat delay;
  [HutongGames.PlayMaker.Tooltip("The shape of the easing curve applied to the animation.")]
  public iTween.EaseType easeType = iTween.EaseType.linear;
  [HutongGames.PlayMaker.Tooltip("The type of loop to apply once the animation has completed.")]
  public iTween.LoopType loopType;

  public override void Reset()
  {
    base.Reset();
    FsmString fsmString = new FsmString();
    fsmString.UseVariable = true;
    this.id = fsmString;
    this.alpha = (FsmFloat) 0.0f;
    this.includeChildren = (FsmBool) true;
    this.namedValueColor = (FsmString) "_Color";
    this.time = (FsmFloat) 1f;
    this.delay = (FsmFloat) 0.0f;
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
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    this.itweenType = "fade";
    iTween.FadeTo(ownerDefaultTarget, iTween.Hash((object) "name", this.id.IsNone ? (object) "" : (object) this.id.Value, (object) "alpha", (object) this.alpha.Value, (object) "includechildren", (object) (bool) (this.includeChildren.IsNone ? 1 : (this.includeChildren.Value ? 1 : 0)), (object) "NamedValueColor", (object) this.namedValueColor.Value, (object) "time", (object) this.time.Value, (object) "delay", (object) (float) (this.delay.IsNone ? 0.0 : (double) this.delay.Value), (object) "easetype", (object) this.easeType, (object) "looptype", (object) this.loopType, (object) "oncomplete", (object) "iTweenOnComplete", (object) "oncompleteparams", (object) this.itweenID, (object) "onstart", (object) "iTweenOnStart", (object) "onstartparams", (object) this.itweenID, (object) "ignoretimescale", (object) (bool) (this.realTime.IsNone ? 0 : (this.realTime.Value ? 1 : 0))));
  }
}
