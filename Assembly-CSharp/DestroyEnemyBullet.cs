// Decompiled with JetBrains decompiler
// Type: DestroyEnemyBullet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class DestroyEnemyBullet : FsmStateAction
{
  public FsmOwnerDefault target;

  public override void Reset() => this.target = (FsmOwnerDefault) null;

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
    {
      EnemyBullet component = safe.GetComponent<EnemyBullet>();
      if ((bool) (Object) component)
        component.OrbitShieldHit(this.Owner.transform);
    }
    this.Finish();
  }
}
