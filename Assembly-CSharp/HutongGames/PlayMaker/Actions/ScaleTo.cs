// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ScaleTo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Hollow Knight")]
[HutongGames.PlayMaker.Tooltip("Scales a transform to a level.")]
public class ScaleTo : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmVector3 target;
  public FsmFloat duration;
  public FsmFloat delay;
  public ScaleToCurves curve;
  private float timer;
  private Transform transform;
  private Vector3 startScale;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = new FsmOwnerDefault()
    {
      OwnerOption = OwnerDefaultOption.UseOwner
    };
    this.target = (FsmVector3) null;
    this.duration = (FsmFloat) 1f;
    this.delay = (FsmFloat) 0.0f;
    this.curve = ScaleToCurves.Linear;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    this.timer = 0.0f;
    GameObject safe = this.gameObject.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
    {
      this.transform = safe.transform;
      this.startScale = this.transform.localScale;
    }
    else
      this.transform = (Transform) null;
    this.UpdateScaling();
  }

  public override void OnUpdate()
  {
    base.OnUpdate();
    this.UpdateScaling();
  }

  private void UpdateScaling()
  {
    if ((Object) this.transform != (Object) null)
    {
      this.timer += Time.deltaTime;
      this.transform.localScale = Vector3.Lerp(this.startScale, this.target.Value, ScaleTo.GetCurved(Mathf.Clamp01((this.timer - this.delay.Value) / this.duration.Value), this.curve));
      if ((double) this.timer <= (double) this.duration.Value + (double) this.delay.Value)
        return;
      this.transform.localScale = this.target.Value;
      this.Finish();
    }
    else
      this.Finish();
  }

  private static float GetCurved(float val, ScaleToCurves curve)
  {
    switch (curve)
    {
      case ScaleToCurves.QuadraticOut:
        return ScaleTo.QuadraticOut(val);
      case ScaleToCurves.SinusoidalOut:
        return ScaleTo.SinusoidalOut(val);
      default:
        return ScaleTo.Linear(val);
    }
  }

  private static float Linear(float val) => val;

  private static float QuadraticOut(float val) => val * (2f - val);

  private static float SinusoidalOut(float val)
  {
    return Mathf.Sin((float) ((double) val * 3.1415927410125732 * 0.5));
  }
}
