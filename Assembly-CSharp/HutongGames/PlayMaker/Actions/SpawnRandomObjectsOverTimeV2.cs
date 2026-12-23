// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SpawnRandomObjectsOverTimeV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Spawns a random amount of chosen GameObject over time and fires them off in random directions.")]
public class SpawnRandomObjectsOverTimeV2 : RigidBody2dActionBase
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject to create.")]
  public FsmGameObject gameObject;
  [HutongGames.PlayMaker.Tooltip("GameObject to spawn at (optional).")]
  public FsmGameObject spawnPoint;
  [HutongGames.PlayMaker.Tooltip("Position. If a Spawn Point is defined, this is used as a local offset from the Spawn Point position.")]
  public FsmVector3 position;
  [HutongGames.PlayMaker.Tooltip("How often, in seconds, spawn occurs.")]
  public FsmFloat frequency;
  [HutongGames.PlayMaker.Tooltip("Minimum amount of clones to be spawned.")]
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
  [HutongGames.PlayMaker.Tooltip("Randomises spawn points of objects within this range. Leave as 0 and all objects will spawn at same point.")]
  public FsmFloat originVariationX;
  public FsmFloat originVariationY;
  [HutongGames.PlayMaker.Tooltip("Minimum scale of clone.")]
  public FsmFloat scaleMin = (FsmFloat) 1f;
  [HutongGames.PlayMaker.Tooltip("Maximum scale of clone.")]
  public FsmFloat scaleMax = (FsmFloat) 1f;
  private float vectorX;
  private float vectorY;
  private float timer;
  private bool originAdjusted;

  public override void OnEnter()
  {
  }

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.spawnPoint = (FsmGameObject) null;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.position = fsmVector3;
    this.spawnMin = (FsmInt) null;
    this.frequency = (FsmFloat) null;
    this.spawnMax = (FsmInt) null;
    this.speedMin = (FsmFloat) null;
    this.speedMax = (FsmFloat) null;
    this.angleMin = (FsmFloat) null;
    this.angleMax = (FsmFloat) null;
    this.originVariationX = (FsmFloat) null;
    this.originVariationY = (FsmFloat) null;
    this.scaleMin = (FsmFloat) 1f;
    this.scaleMax = (FsmFloat) 1f;
  }

  public override void OnUpdate() => this.DoSpawn();

  private void DoSpawn()
  {
    this.timer += Time.deltaTime;
    if ((double) this.timer < (double) this.frequency.Value)
      return;
    this.timer = 0.0f;
    GameObject original = this.gameObject.Value;
    if (!((UnityEngine.Object) original != (UnityEngine.Object) null))
      return;
    Vector3 position = Vector3.zero;
    Vector3 zero = Vector3.zero;
    if ((UnityEngine.Object) this.spawnPoint.Value != (UnityEngine.Object) null)
    {
      position = this.spawnPoint.Value.transform.position;
      if (!this.position.IsNone)
        position += this.position.Value;
    }
    else if (!this.position.IsNone)
      position = this.position.Value;
    int num1 = UnityEngine.Random.Range(this.spawnMin.Value, this.spawnMax.Value + 1);
    for (int index = 1; index <= num1; ++index)
    {
      GameObject go = UnityEngine.Object.Instantiate<GameObject>(original, position, Quaternion.Euler(zero));
      float x = go.transform.position.x;
      float y = go.transform.position.y;
      float z = go.transform.position.z;
      if (this.originVariationX != null)
      {
        x = go.transform.position.x + UnityEngine.Random.Range(-this.originVariationX.Value, this.originVariationX.Value);
        this.originAdjusted = true;
      }
      if (this.originVariationY != null)
      {
        y = go.transform.position.y + UnityEngine.Random.Range(-this.originVariationY.Value, this.originVariationY.Value);
        this.originAdjusted = true;
      }
      if (this.originAdjusted)
        go.transform.position = new Vector3(x, y, z);
      if ((UnityEngine.Object) go.GetComponent<Rigidbody2D>() != (UnityEngine.Object) null)
      {
        this.CacheRigidBody2d(go);
        float num2 = UnityEngine.Random.Range(this.speedMin.Value, this.speedMax.Value);
        float num3 = UnityEngine.Random.Range(this.angleMin.Value, this.angleMax.Value);
        this.vectorX = num2 * Mathf.Cos(num3 * ((float) Math.PI / 180f));
        this.vectorY = num2 * Mathf.Sin(num3 * ((float) Math.PI / 180f));
        Vector2 vector2;
        vector2.x = this.vectorX;
        vector2.y = this.vectorY;
        this.rb2d.velocity = vector2;
      }
      if (this.scaleMin != null && this.scaleMax != null)
      {
        float num4 = UnityEngine.Random.Range(this.scaleMin.Value, this.scaleMax.Value);
        if ((double) num4 != 1.0)
          go.transform.localScale = new Vector3(num4, num4, num4);
      }
    }
  }
}
