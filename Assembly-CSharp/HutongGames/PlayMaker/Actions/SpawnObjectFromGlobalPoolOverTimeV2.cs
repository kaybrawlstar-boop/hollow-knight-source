// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SpawnObjectFromGlobalPoolOverTimeV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Spawns a prefab Game Object from the Global Object Pool on the Game Manager.")]
public class SpawnObjectFromGlobalPoolOverTimeV2 : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject to create. Usually a Prefab.")]
  public FsmGameObject gameObject;
  [HutongGames.PlayMaker.Tooltip("Optional Spawn Point.")]
  public FsmGameObject spawnPoint;
  [HutongGames.PlayMaker.Tooltip("Position. If a Spawn Point is defined, this is used as a local offset from the Spawn Point position.")]
  public FsmVector3 position;
  [HutongGames.PlayMaker.Tooltip("Rotation. NOTE: Overrides the rotation of the Spawn Point.")]
  public FsmVector3 rotation;
  [HutongGames.PlayMaker.Tooltip("How often, in seconds, spawn occurs.")]
  public FsmFloat frequency;
  [HutongGames.PlayMaker.Tooltip("Minimum scale of clone.")]
  public FsmFloat scaleMin = (FsmFloat) 1f;
  [HutongGames.PlayMaker.Tooltip("Maximum scale of clone.")]
  public FsmFloat scaleMax = (FsmFloat) 1f;
  private float timer;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.spawnPoint = (FsmGameObject) null;
    FsmVector3 fsmVector3_1 = new FsmVector3();
    fsmVector3_1.UseVariable = true;
    this.position = fsmVector3_1;
    FsmVector3 fsmVector3_2 = new FsmVector3();
    fsmVector3_2.UseVariable = true;
    this.rotation = fsmVector3_2;
    this.frequency = (FsmFloat) null;
  }

  public override void OnUpdate()
  {
    this.timer += Time.deltaTime;
    if ((double) this.timer < (double) this.frequency.Value)
      return;
    this.timer = 0.0f;
    if (!((Object) this.gameObject.Value != (Object) null))
      return;
    Vector3 position = Vector3.zero;
    Vector3 euler = Vector3.up;
    if ((Object) this.spawnPoint.Value != (Object) null)
    {
      position = this.spawnPoint.Value.transform.position;
      if (!this.position.IsNone)
        position += this.position.Value;
      euler = !this.rotation.IsNone ? this.rotation.Value : this.spawnPoint.Value.transform.eulerAngles;
    }
    else
    {
      if (!this.position.IsNone)
        position = this.position.Value;
      if (!this.rotation.IsNone)
        euler = this.rotation.Value;
    }
    if (this.gameObject == null)
      return;
    GameObject gameObject = this.gameObject.Value.Spawn(position, Quaternion.Euler(euler));
    if (this.scaleMin == null || this.scaleMax == null)
      return;
    float num = Random.Range(this.scaleMin.Value, this.scaleMax.Value);
    if ((double) num == 1.0)
      return;
    gameObject.transform.localScale = new Vector3(num, num, num);
  }
}
