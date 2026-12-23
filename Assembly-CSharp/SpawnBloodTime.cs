// Decompiled with JetBrains decompiler
// Type: SpawnBloodTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class SpawnBloodTime : SpawnBlood
{
  public FsmFloat delay;
  private float nextSpawnTime;

  public override void Reset()
  {
    base.Reset();
    this.delay = new FsmFloat((FsmFloat) 0.1f);
  }

  public override void OnEnter()
  {
  }

  public override void OnUpdate()
  {
    base.OnUpdate();
    if ((double) Time.time <= (double) this.nextSpawnTime)
      return;
    this.nextSpawnTime = Time.time + this.delay.Value;
    this.Spawn();
  }
}
