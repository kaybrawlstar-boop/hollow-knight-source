// Decompiled with JetBrains decompiler
// Type: SpawnBlood
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class SpawnBlood : FsmStateAction
{
  public FsmGameObject spawnPoint;
  public FsmVector3 position;
  public FsmInt spawnMin;
  public FsmInt spawnMax;
  public FsmFloat speedMin;
  public FsmFloat speedMax;
  public FsmFloat angleMin;
  public FsmFloat angleMax;
  public FsmColor colorOverride;

  public override void Reset()
  {
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.spawnPoint = fsmGameObject;
    this.position = new FsmVector3();
    this.spawnMin = (FsmInt) null;
    this.spawnMax = (FsmInt) null;
    this.speedMin = (FsmFloat) null;
    this.speedMax = (FsmFloat) null;
    this.angleMin = (FsmFloat) null;
    this.angleMax = (FsmFloat) null;
    FsmColor fsmColor = new FsmColor();
    fsmColor.UseVariable = true;
    this.colorOverride = fsmColor;
  }

  public override void OnEnter()
  {
    this.Spawn();
    this.Finish();
  }

  protected void Spawn()
  {
    if (!(bool) (Object) GlobalPrefabDefaults.Instance)
      return;
    Vector3 position = this.position.Value;
    if ((bool) (Object) this.spawnPoint.Value)
      position += this.spawnPoint.Value.transform.position;
    GlobalPrefabDefaults.Instance.SpawnBlood(position, (short) this.spawnMin.Value, (short) this.spawnMax.Value, this.speedMin.Value, this.speedMax.Value, this.angleMin.Value, this.angleMax.Value, this.colorOverride.IsNone ? new Color?() : new Color?(this.colorOverride.Value));
  }
}
