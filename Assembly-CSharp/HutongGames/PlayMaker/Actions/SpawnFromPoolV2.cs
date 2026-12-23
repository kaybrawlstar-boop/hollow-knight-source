// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SpawnFromPoolV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Activates a certain amount of objects held in designated Object Pool and fires them off")]
public class SpawnFromPoolV2 : RigidBody2dActionBase
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Pool object to draw from.")]
  public FsmGameObject pool;
  public FsmVector3 setPosition;
  [HutongGames.PlayMaker.Tooltip("Minimum amount of objects to be spawned.")]
  public FsmInt spawnMin;
  [HutongGames.PlayMaker.Tooltip("Maximum amount of clones to be spawned.")]
  public FsmInt spawnMax;
  [HutongGames.PlayMaker.Tooltip("Minimum speed clones are fired at.")]
  public FsmFloat speedMin;
  [HutongGames.PlayMaker.Tooltip("Maximum speed clones are fired at.")]
  public FsmFloat speedMax;
  [HutongGames.PlayMaker.Tooltip("Minimum angle clones are fired at.")]
  public FsmFloat angleMin;
  [HutongGames.PlayMaker.Tooltip("Maximum angle clones are fired at.")]
  public FsmFloat angleMax;
  [HutongGames.PlayMaker.Tooltip("Optional: Name of FSM on object you want to send an event to after spawn")]
  public FsmString FSM;
  [HutongGames.PlayMaker.Tooltip("Optional: Event you want to send to object after spawn")]
  public FsmString FSMEvent;
  private float vectorX;
  private float vectorY;
  private bool originAdjusted;

  public override void Reset()
  {
    this.pool = (FsmGameObject) null;
    this.setPosition = (FsmVector3) null;
    this.spawnMin = (FsmInt) null;
    this.spawnMax = (FsmInt) null;
    this.speedMin = (FsmFloat) null;
    this.speedMax = (FsmFloat) null;
    this.angleMin = (FsmFloat) null;
    this.angleMax = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    GameObject gameObject1 = this.pool.Value;
    if ((UnityEngine.Object) gameObject1 != (UnityEngine.Object) null)
    {
      int num1 = UnityEngine.Random.Range(this.spawnMin.Value, this.spawnMax.Value + 1);
      for (int index = 1; index <= num1; ++index)
      {
        int childCount = gameObject1.transform.childCount;
        if (childCount <= 0)
          this.Finish();
        if (childCount == 0)
          return;
        GameObject gameObject2 = gameObject1.transform.GetChild(UnityEngine.Random.Range(0, childCount)).gameObject;
        gameObject2.SetActive(true);
        this.CacheRigidBody2d(gameObject2);
        float num2 = UnityEngine.Random.Range(this.speedMin.Value, this.speedMax.Value);
        float num3 = UnityEngine.Random.Range(this.angleMin.Value, this.angleMax.Value);
        this.vectorX = num2 * Mathf.Cos(num3 * ((float) Math.PI / 180f));
        this.vectorY = num2 * Mathf.Sin(num3 * ((float) Math.PI / 180f));
        Vector2 vector2;
        vector2.x = this.vectorX;
        vector2.y = this.vectorY;
        this.rb2d.velocity = vector2;
        if (!this.FSM.IsNone)
          FSMUtility.LocateFSM(gameObject2, this.FSM.Value).SendEvent(this.FSMEvent.Value);
        if (!this.setPosition.IsNone)
          gameObject2.transform.position = this.setPosition.Value;
        gameObject2.transform.parent = (Transform) null;
      }
    }
    this.Finish();
  }
}
