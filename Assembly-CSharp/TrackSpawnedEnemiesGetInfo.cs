// Decompiled with JetBrains decompiler
// Type: TrackSpawnedEnemiesGetInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class TrackSpawnedEnemiesGetInfo : FsmStateAction
{
  public FsmOwnerDefault Target;
  [UIHint(UIHint.Variable)]
  public FsmInt TotalTracked;
  [UIHint(UIHint.Variable)]
  public FsmInt TotalAlive;

  public override void Reset()
  {
    this.Target = (FsmOwnerDefault) null;
    this.TotalTracked = (FsmInt) null;
    this.TotalAlive = (FsmInt) null;
  }

  public override void OnEnter()
  {
    GameObject safe = this.Target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
    {
      TrackSpawnedEnemies component = safe.GetComponent<TrackSpawnedEnemies>();
      if ((bool) (Object) component)
      {
        if (!this.TotalTracked.IsNone)
          this.TotalTracked.Value = component.TotalTracked;
        if (!this.TotalAlive.IsNone)
          this.TotalAlive.Value = component.TotalAlive;
      }
    }
    this.Finish();
  }
}
