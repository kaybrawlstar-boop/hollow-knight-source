// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SpawnRandomObjectsVelocity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Spawns a random amount of chosen GameObject and fires them off in random directions.")]
public class SpawnRandomObjectsVelocity : RigidBody2dActionBase
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject to create.")]
  public FsmGameObject gameObject;
  [HutongGames.PlayMaker.Tooltip("GameObject to spawn at (optional).")]
  public FsmGameObject spawnPoint;
  [HutongGames.PlayMaker.Tooltip("Position. If a Spawn Point is defined, this is used as a local offset from the Spawn Point position.")]
  public FsmVector3 position;
  [HutongGames.PlayMaker.Tooltip("Minimum amount of clones to be spawned.")]
  public FsmInt spawnMin;
  [HutongGames.PlayMaker.Tooltip("Maximum amount of clones to be spawned.")]
  public FsmInt spawnMax;
  public FsmFloat speedMinX;
  public FsmFloat speedMaxX;
  public FsmFloat speedMinY;
  public FsmFloat speedMaxY;
  [HutongGames.PlayMaker.Tooltip("Randomises spawn points of objects within this range. Leave as 0 and all objects will spawn at same point.")]
  public FsmFloat originVariationX;
  public FsmFloat originVariationY;
  private float vectorX;
  private float vectorY;
  private bool originAdjusted;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.spawnPoint = (FsmGameObject) null;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.position = fsmVector3;
    this.spawnMin = (FsmInt) null;
    this.spawnMax = (FsmInt) null;
    this.speedMinX = (FsmFloat) null;
    this.speedMaxX = (FsmFloat) null;
    this.speedMinY = (FsmFloat) null;
    this.speedMaxY = (FsmFloat) null;
    this.originVariationX = (FsmFloat) null;
    this.originVariationY = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    GameObject original = this.gameObject.Value;
    if ((Object) original != (Object) null)
    {
      Vector3 position = Vector3.zero;
      Vector3 zero = Vector3.zero;
      if ((Object) this.spawnPoint.Value != (Object) null)
      {
        position = this.spawnPoint.Value.transform.position;
        if (!this.position.IsNone)
          position += this.position.Value;
      }
      else if (!this.position.IsNone)
        position = this.position.Value;
      int num = Random.Range(this.spawnMin.Value, this.spawnMax.Value + 1);
      for (int index = 1; index <= num; ++index)
      {
        GameObject go = Object.Instantiate<GameObject>(original, position, Quaternion.Euler(zero));
        float x = go.transform.position.x;
        float y = go.transform.position.y;
        float z = go.transform.position.z;
        if (this.originVariationX != null)
        {
          x = go.transform.position.x + Random.Range(-this.originVariationX.Value, this.originVariationX.Value);
          this.originAdjusted = true;
        }
        if (this.originVariationY != null)
        {
          y = go.transform.position.y + Random.Range(-this.originVariationY.Value, this.originVariationY.Value);
          this.originAdjusted = true;
        }
        if (this.originAdjusted)
          go.transform.position = new Vector3(x, y, z);
        this.CacheRigidBody2d(go);
        this.rb2d.velocity = new Vector2(Random.Range(this.speedMinX.Value, this.speedMaxX.Value), Random.Range(this.speedMinY.Value, this.speedMaxY.Value));
      }
    }
    this.Finish();
  }
}
