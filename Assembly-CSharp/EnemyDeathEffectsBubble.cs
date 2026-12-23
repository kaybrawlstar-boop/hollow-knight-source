// Decompiled with JetBrains decompiler
// Type: EnemyDeathEffectsBubble
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class EnemyDeathEffectsBubble : EnemyDeathEffects
{
  [Header("Bubble Effects")]
  public GameObject bubblePopPrefab;

  protected override void EmitEffects()
  {
    if ((Object) this.corpse != (Object) null)
    {
      SpriteFlash component = this.corpse.GetComponent<SpriteFlash>();
      if ((Object) component != (Object) null)
        component.flashFocusHeal();
    }
    this.ShakeCameraIfVisible("EnemyKillShake");
    GameManager.instance.FreezeMoment(1);
    Object.Instantiate<GameObject>(this.bubblePopPrefab, this.transform.position + this.effectOrigin, Quaternion.identity);
  }
}
