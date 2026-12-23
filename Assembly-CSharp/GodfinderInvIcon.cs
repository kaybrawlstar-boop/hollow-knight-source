// Decompiled with JetBrains decompiler
// Type: GodfinderInvIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class GodfinderInvIcon : MonoBehaviour
{
  public Sprite normalSprite;
  public Sprite newBossSprite;
  public Sprite allBossesSprite;
  [Tooltip("Once all listed bosses are unlocked, godfinder is in complete state.")]
  public BossScene[] bosses;
  [Tooltip("Boss scenes with conditions as to whether they are counted or not.")]
  public GodfinderInvIcon.BossSceneExtra[] extraBosses;
  private SpriteRenderer spriteRenderer;

  private void Awake() => this.spriteRenderer = this.GetComponent<SpriteRenderer>();

  private void OnEnable()
  {
    if (!(bool) (UnityEngine.Object) this.spriteRenderer)
      return;
    if (!GameManager.instance.playerData.GetBool("bossRushMode"))
    {
      this.spriteRenderer.sprite = GameManager.instance.playerData.GetBool("unlockedNewBossStatue") ? this.newBossSprite : this.normalSprite;
      foreach (BossScene boss in this.bosses)
      {
        if (!boss.IsUnlocked(BossSceneCheckSource.Godfinder))
          return;
      }
      foreach (GodfinderInvIcon.BossSceneExtra extraBoss in this.extraBosses)
      {
        if (!extraBoss.IsUnlocked())
          return;
      }
    }
    this.spriteRenderer.sprite = this.allBossesSprite;
  }

  [Serializable]
  public class BossSceneExtra
  {
    public BossScene bossScene;
    [Tooltip("If any of these tests fail the boss scene will be skipped.")]
    public BossScene.BossTest[] extraTests;

    public bool IsUnlocked()
    {
      if (this.extraTests != null)
      {
        foreach (BossScene.BossTest extraTest in this.extraTests)
        {
          if (!extraTest.IsUnlocked())
            return true;
        }
      }
      return (bool) (UnityEngine.Object) this.bossScene && this.bossScene.IsUnlocked(BossSceneCheckSource.Godfinder);
    }
  }
}
