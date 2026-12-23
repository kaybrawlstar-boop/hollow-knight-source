// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FlingObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Fling")]
public class FlingObject : RigidBody2dActionBase
{
  [RequiredField]
  public FsmOwnerDefault flungObject;
  public FsmFloat speedMin;
  public FsmFloat speedMax;
  public FsmFloat angleMin;
  public FsmFloat angleMax;
  private float vectorX;
  private float vectorY;
  private bool originAdjusted;

  public override void Reset()
  {
    this.flungObject = (FsmOwnerDefault) null;
    this.speedMin = (FsmFloat) null;
    this.speedMax = (FsmFloat) null;
    this.angleMin = (FsmFloat) null;
    this.angleMax = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    if (this.flungObject != null)
    {
      GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.flungObject);
      if ((UnityEngine.Object) ownerDefaultTarget != (UnityEngine.Object) null)
      {
        float num1 = UnityEngine.Random.Range(this.speedMin.Value, this.speedMax.Value);
        float num2 = UnityEngine.Random.Range(this.angleMin.Value, this.angleMax.Value);
        this.vectorX = num1 * Mathf.Cos(num2 * ((float) Math.PI / 180f));
        this.vectorY = num1 * Mathf.Sin(num2 * ((float) Math.PI / 180f));
        Vector2 vector2;
        vector2.x = this.vectorX;
        vector2.y = this.vectorY;
        this.CacheRigidBody2d(ownerDefaultTarget);
        this.rb2d.velocity = vector2;
      }
    }
    this.Finish();
  }
}
