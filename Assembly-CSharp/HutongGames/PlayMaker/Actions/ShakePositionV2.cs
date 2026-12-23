// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ShakePositionV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Hollow Knight")]
[HutongGames.PlayMaker.Tooltip("Randomly shakes a GameObject's position by a diminishing amount over time.")]
public class ShakePositionV2 : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault Target;
  [RequiredField]
  public FsmVector3 Extents;
  public FsmFloat Duration;
  public FsmBool IsLooping;
  public FsmEvent StopEvent;
  public FsmFloat FpsLimit;
  public FsmBool IsCameraShake;
  private float timer;
  private float nextUpdateTime;
  private Transform target;
  private Vector3 startingWorldPosition;

  public override void Reset()
  {
    base.Reset();
    this.Target = new FsmOwnerDefault()
    {
      OwnerOption = OwnerDefaultOption.UseOwner
    };
    this.Extents = (FsmVector3) null;
    this.Duration = (FsmFloat) 1f;
    this.IsLooping = (FsmBool) false;
    this.StopEvent = (FsmEvent) null;
    this.FpsLimit = (FsmFloat) null;
    this.IsCameraShake = (FsmBool) null;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    this.timer = 0.0f;
    GameObject safe = this.Target.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
    {
      this.target = safe.transform;
      this.startingWorldPosition = this.target.position;
    }
    else
      this.target = (Transform) null;
    this.UpdateShaking();
  }

  public override void OnUpdate()
  {
    base.OnUpdate();
    this.UpdateShaking();
  }

  public override void OnExit()
  {
    this.StopAndReset();
    base.OnExit();
  }

  private void UpdateShaking()
  {
    if ((Object) this.target != (Object) null)
    {
      this.timer += Time.deltaTime;
      if ((double) this.FpsLimit.Value > 0.0)
      {
        if ((double) Time.unscaledTime < (double) this.nextUpdateTime)
          return;
        this.nextUpdateTime = Time.unscaledTime + 1f / this.FpsLimit.Value;
      }
      int num1 = this.IsLooping.Value ? 1 : 0;
      float num2 = num1 != 0 ? 1f : Mathf.Clamp01((float) (1.0 - (double) this.timer / (double) this.Duration.Value));
      if (this.IsCameraShake.Value)
        num2 *= ConfigManager.CameraShakeMultiplier;
      this.target.position = this.startingWorldPosition + Vector3.Scale(this.Extents.Value, new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f))) * num2;
      if (num1 != 0 || (double) this.timer <= (double) this.Duration.Value)
        return;
      this.StopAndReset();
      this.Fsm.Event(this.StopEvent);
      this.Finish();
    }
    else
    {
      this.StopAndReset();
      this.Fsm.Event(this.StopEvent);
      this.Finish();
    }
  }

  private void StopAndReset()
  {
    if (!((Object) this.target != (Object) null))
      return;
    this.target.position = this.startingWorldPosition;
    this.target = (Transform) null;
  }
}
