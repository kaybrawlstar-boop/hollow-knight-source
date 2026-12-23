// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CreatePoolObjects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Spawns a random amount of chosen GameObject and fires them off in random directions.")]
public class CreatePoolObjects : RigidBody2dActionBase
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject to create.")]
  public FsmGameObject gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject which will be used as pool (spawned objects will be parented to this).")]
  public FsmGameObject pool;
  [HutongGames.PlayMaker.Tooltip("Position. If a Spawn Point is defined, this is used as a local offset from the Spawn Point position.")]
  public FsmVector3 position;
  [HutongGames.PlayMaker.Tooltip("Amount of clones to be spawned.")]
  public FsmInt amount;
  [HutongGames.PlayMaker.Tooltip("Randomises spawn points of objects within this range. Leave as 0 and all objects will spawn at same point.")]
  public FsmFloat originVariationX;
  public FsmFloat originVariationY;
  [HutongGames.PlayMaker.Tooltip("Deactivate the pool objects after creating. Use if the objects don't deactivate themselves.")]
  public bool deactivate;
  private float vectorX;
  private float vectorY;
  private bool originAdjusted;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    FsmVector3 fsmVector3 = new FsmVector3();
    fsmVector3.UseVariable = true;
    this.position = fsmVector3;
    this.amount = (FsmInt) null;
    this.originVariationX = (FsmFloat) null;
    this.originVariationY = (FsmFloat) null;
    this.deactivate = false;
  }

  public override void OnEnter()
  {
    GameObject original = this.gameObject.Value;
    if ((Object) original != (Object) null)
    {
      Vector3 position = this.pool.Value.transform.position;
      Vector3 zero = Vector3.zero;
      if (!this.position.IsNone)
        position = this.position.Value + position;
      int num = this.amount.Value;
      for (int index = 1; index <= num; ++index)
      {
        GameObject gameObject = Object.Instantiate<GameObject>(original, position, Quaternion.Euler(zero));
        float x = gameObject.transform.position.x;
        float y = gameObject.transform.position.y;
        float z = gameObject.transform.position.z;
        if (this.originVariationX != null)
        {
          x = gameObject.transform.position.x + Random.Range(-this.originVariationX.Value, this.originVariationX.Value);
          this.originAdjusted = true;
        }
        if (this.originVariationY != null)
        {
          y = gameObject.transform.position.y + Random.Range(-this.originVariationY.Value, this.originVariationY.Value);
          this.originAdjusted = true;
        }
        if (this.originAdjusted)
          gameObject.transform.position = new Vector3(x, y, z);
        gameObject.transform.parent = this.pool.Value.transform;
        if (this.deactivate)
          gameObject.SetActive(false);
      }
    }
    this.Finish();
  }
}
