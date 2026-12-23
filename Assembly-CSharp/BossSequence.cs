// Decompiled with JetBrains decompiler
// Type: BossSequence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "New Boss Sequence", menuName = "Hollow Knight/Boss Sequence List")]
public class BossSequence : ScriptableObject
{
  [SerializeField]
  private BossScene[] bossScenes;
  public bool useSceneUnlocks = true;
  public BossScene.BossTest[] tests;
  [Space]
  public string achievementKey;
  [Space]
  public string customEndScene;
  public string customEndScenePlayerData;
  [Header("Bindings")]
  public int nailDamage = 5;
  [Tooltip("If nail damage is already at or below the above nailDamage value, use a percentage instead.")]
  [Range(0.0f, 1f)]
  public float lowerNailDamagePercentage = 0.8f;
  public int maxHealth = 5;

  public int Count => this.bossScenes.Length;

  public string GetSceneAt(int index) => this.GetBossScene(index).sceneName;

  public string GetSceneObjectName(int index) => this.GetBossScene(index).name;

  public bool CanLoad(int index)
  {
    return !this.GetBossScene(index).isHidden || this.GetBossScene(index).IsUnlocked(BossSceneCheckSource.Sequence);
  }

  public BossScene GetBossScene(int index)
  {
    BossScene bossScene = this.bossScenes[index];
    if (!bossScene.IsUnlockedSelf(BossSceneCheckSource.Sequence) && (bool) (Object) bossScene.baseBoss && bossScene.substituteBoss)
      bossScene = bossScene.baseBoss;
    return bossScene;
  }

  public bool IsUnlocked()
  {
    if (this.useSceneUnlocks)
    {
      foreach (BossScene bossScene in this.bossScenes)
      {
        if (!bossScene.isHidden && !bossScene.IsUnlocked(BossSceneCheckSource.Sequence))
          return false;
      }
    }
    if (this.tests == null || this.tests.Length == 0)
      return true;
    foreach (BossScene.BossTest test in this.tests)
    {
      if (test.IsUnlocked())
        return true;
    }
    return false;
  }

  public bool IsSceneHidden(int index) => this.GetBossScene(index).isHidden;
}
