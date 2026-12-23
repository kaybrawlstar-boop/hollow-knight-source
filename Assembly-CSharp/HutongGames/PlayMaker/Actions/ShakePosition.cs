// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ShakePosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Hollow Knight")]
[HutongGames.PlayMaker.Tooltip("Randomly shakes a GameObject's position by a diminishing amount over time.")]
public class ShakePosition : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmVector3 extents;
  public FsmFloat duration;
  public FsmBool isLooping;
  public FsmEvent stopEvent;
  private float timer;
  private Transform target;
  private Vector3 startingWorldPosition;

  public override void Reset()
  {
    base.Reset();
    this.gameObject = new FsmOwnerDefault()
    {
      OwnerOption = OwnerDefaultOption.UseOwner
    };
    this.duration = (FsmFloat) 1f;
    this.isLooping = (FsmBool) false;
    this.stopEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    this.timer = 0.0f;
    GameObject safe = this.gameObject.GetSafe((FsmStateAction) this);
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
      bool flag = this.isLooping.Value;
      float num = Mathf.Clamp01((float) (1.0 - (double) this.timer / (double) this.duration.Value));
      this.target.position = this.startingWorldPosition + Vector3.Scale(this.extents.Value, new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f))) * (flag ? 1f : num);
      this.timer += Time.deltaTime;
      if (flag || (double) this.timer <= (double) this.duration.Value)
        return;
      this.StopAndReset();
      this.Fsm.Event(this.stopEvent);
      this.Finish();
    }
    else
    {
      this.StopAndReset();
      this.Fsm.Event(this.stopEvent);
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
