// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FlingObjects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Sets the velocity of all children of chosen GameObject")]
public class FlingObjects : RigidBody2dActionBase
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Object containing the objects to be flung.")]
  public FsmGameObject containerObject;
  public FsmVector3 adjustPosition;
  public FsmBool randomisePosition;
  [HutongGames.PlayMaker.Tooltip("Minimum speed clones are fired at.")]
  public FsmFloat speedMin;
  [HutongGames.PlayMaker.Tooltip("Maximum speed clones are fired at.")]
  public FsmFloat speedMax;
  [HutongGames.PlayMaker.Tooltip("Minimum angle clones are fired at.")]
  public FsmFloat angleMin;
  [HutongGames.PlayMaker.Tooltip("Maximum angle clones are fired at.")]
  public FsmFloat angleMax;
  private float vectorX;
  private float vectorY;
  private bool originAdjusted;

  public override void Reset()
  {
    this.containerObject = (FsmGameObject) null;
    this.adjustPosition = (FsmVector3) null;
    this.speedMin = (FsmFloat) null;
    this.speedMax = (FsmFloat) null;
    this.angleMin = (FsmFloat) null;
    this.angleMax = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    GameObject gameObject1 = this.containerObject.Value;
    if ((UnityEngine.Object) gameObject1 != (UnityEngine.Object) null)
    {
      int childCount = gameObject1.transform.childCount;
      for (int index = 1; index <= childCount; ++index)
      {
        GameObject gameObject2 = gameObject1.transform.GetChild(index - 1).gameObject;
        this.CacheRigidBody2d(gameObject2);
        if ((UnityEngine.Object) this.rb2d != (UnityEngine.Object) null)
        {
          float num1 = UnityEngine.Random.Range(this.speedMin.Value, this.speedMax.Value);
          float num2 = UnityEngine.Random.Range(this.angleMin.Value, this.angleMax.Value);
          this.vectorX = num1 * Mathf.Cos(num2 * ((float) Math.PI / 180f));
          this.vectorY = num1 * Mathf.Sin(num2 * ((float) Math.PI / 180f));
          Vector2 vector2;
          vector2.x = this.vectorX;
          vector2.y = this.vectorY;
          this.rb2d.velocity = vector2;
          if (!this.adjustPosition.IsNone)
          {
            if (this.randomisePosition.Value)
              gameObject2.transform.position = new Vector3(gameObject2.transform.position.x + UnityEngine.Random.Range(-this.adjustPosition.Value.x, this.adjustPosition.Value.x), gameObject2.transform.position.y + UnityEngine.Random.Range(-this.adjustPosition.Value.y, this.adjustPosition.Value.y), gameObject2.transform.position.z);
            else
              gameObject2.transform.position += this.adjustPosition.Value;
          }
        }
      }
    }
    this.Finish();
  }
}
