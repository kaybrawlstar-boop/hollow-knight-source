// Decompiled with JetBrains decompiler
// Type: EnemyDeathEffectsBlackKnight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyDeathEffectsBlackKnight : EnemyDeathEffects
{
  protected override void EmitEffects()
  {
    if ((Object) this.corpse != (Object) null)
    {
      SpriteFlash component = this.corpse.GetComponent<SpriteFlash>();
      if ((Object) component != (Object) null)
        component.flashFocusHeal();
    }
    this.deathPuffLargePrefab.Spawn(this.transform.position + this.effectOrigin);
    this.EmitSound();
    this.ShakeCameraIfVisible("AverageShake");
    Object.Instantiate<GameObject>(this.deathWaveInfectedPrefab, this.transform.position + this.effectOrigin, Quaternion.identity).transform.localScale = new Vector3(2f, 2f, 2f);
  }
}
