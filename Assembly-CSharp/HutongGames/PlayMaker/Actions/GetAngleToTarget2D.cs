// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetAngleToTarget2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Get the angle from Game Object to the target. 0 is right, 90 is up etc.")]
public class GetAngleToTarget2D : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmGameObject target;
  public FsmFloat offsetX;
  public FsmFloat offsetY;
  [RequiredField]
  public FsmFloat storeAngle;
  private FsmGameObject self;
  private FsmFloat x;
  private FsmFloat y;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.target = (FsmGameObject) null;
    this.offsetX = (FsmFloat) null;
    this.offsetY = (FsmFloat) null;
    this.storeAngle = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.self = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (this.offsetX.IsNone)
      this.offsetX.Value = 0.0f;
    if (this.offsetY.IsNone)
      this.offsetY.Value = 0.0f;
    this.DoGetAngle();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    this.DoGetAngle();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  private void DoGetAngle()
  {
    float num = Mathf.Atan2(this.target.Value.transform.position.y + this.offsetY.Value - this.self.Value.transform.position.y, this.target.Value.transform.position.x + this.offsetX.Value - this.self.Value.transform.position.x) * 57.2957764f;
    while ((double) num < 0.0)
      num += 360f;
    this.storeAngle.Value = num;
  }
}
