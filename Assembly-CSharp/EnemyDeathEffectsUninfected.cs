// Decompiled with JetBrains decompiler
// Type: EnemyDeathEffectsUninfected
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyDeathEffectsUninfected : EnemyDeathEffects
{
  [Header("Uninfected Variables")]
  public GameObject uninfectedDeathPt;
  public GameObject slashEffectGhost1;
  public GameObject slashEffectGhost2;
  public GameObject whiteWave;

  protected override void EmitEffects()
  {
    if ((Object) this.corpse != (Object) null)
    {
      SpriteFlash component = this.corpse.GetComponent<SpriteFlash>();
      if ((Object) component != (Object) null)
        component.flashFocusHeal();
    }
    this.uninfectedDeathPt.Spawn(this.transform.position + this.effectOrigin);
    FlingUtils.Config config = new FlingUtils.Config();
    config.Prefab = this.slashEffectGhost1;
    config.AmountMin = 8;
    config.AmountMax = 8;
    config.SpeedMin = 2f;
    config.SpeedMax = 35f;
    config.AngleMin = 0.0f;
    config.AngleMax = 360f;
    config.OriginVariationX = 0.0f;
    config.OriginVariationY = 0.0f;
    FlingUtils.SpawnAndFling(config, this.transform, this.effectOrigin);
    config = new FlingUtils.Config();
    config.Prefab = this.slashEffectGhost2;
    config.AmountMin = 2;
    config.AmountMax = 3;
    config.SpeedMin = 2f;
    config.SpeedMax = 35f;
    config.AngleMin = 0.0f;
    config.AngleMax = 360f;
    config.OriginVariationX = 0.0f;
    config.OriginVariationY = 0.0f;
    FlingUtils.SpawnAndFling(config, this.transform, this.effectOrigin);
    this.EmitSound();
    this.ShakeCameraIfVisible("EnemyKillShake");
    Object.Instantiate<GameObject>(this.whiteWave, this.transform.position + this.effectOrigin, Quaternion.identity);
  }
}
