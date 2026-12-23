// Decompiled with JetBrains decompiler
// Type: TrackSpawnedEnemiesAdd
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class TrackSpawnedEnemiesAdd : FsmStateAction
{
  public FsmOwnerDefault Target;
  public FsmGameObject SpawnedEnemy;
  public FsmBool UsesEnemySpawner;

  public override void Reset()
  {
    this.Target = (FsmOwnerDefault) null;
    this.SpawnedEnemy = (FsmGameObject) null;
    this.UsesEnemySpawner = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject safe = this.Target.GetSafe((FsmStateAction) this);
    if ((bool) (UnityEngine.Object) safe && (bool) (UnityEngine.Object) this.SpawnedEnemy.Value)
    {
      TrackSpawnedEnemies track = safe.GetComponent<TrackSpawnedEnemies>() ?? safe.AddComponent<TrackSpawnedEnemies>();
      if (this.UsesEnemySpawner.Value)
      {
        EnemySpawner component = this.SpawnedEnemy.Value.GetComponent<EnemySpawner>();
        if ((bool) (UnityEngine.Object) component)
          component.OnEnemySpawned += (Action<GameObject>) (enemy => this.AddTracked(track, enemy));
      }
      else
        this.AddTracked(track, this.SpawnedEnemy.Value);
    }
    this.Finish();
  }

  private void AddTracked(TrackSpawnedEnemies tracker, GameObject obj)
  {
    HealthManager component = obj.GetComponent<HealthManager>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    tracker.Add(component);
  }
}
