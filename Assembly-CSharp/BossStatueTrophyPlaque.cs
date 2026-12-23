// Decompiled with JetBrains decompiler
// Type: BossStatueTrophyPlaque
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BossStatueTrophyPlaque : MonoBehaviour
{
  [ArrayForEnum(typeof (BossStatueTrophyPlaque.DisplayType))]
  public GameObject[] displayObjects;
  [Space]
  public Transform tierCompleteEffectPoint;
  public float tierCompleteEffectDelay = 1f;
  [ArrayForEnum(typeof (BossStatueTrophyPlaque.DisplayType))]
  public GameObject[] tierCompleteEffectPrefabs;
  private GameObject spawnedCompleteEffect;

  public void SetDisplay(BossStatueTrophyPlaque.DisplayType type) => this.SetDisplayObject(type);

  public void DoTierCompleteEffect(BossStatueTrophyPlaque.DisplayType type)
  {
    if (type < BossStatueTrophyPlaque.DisplayType.Tier1)
      return;
    GameObject completeEffectPrefab = this.tierCompleteEffectPrefabs[(int) type];
    if (!(bool) (Object) completeEffectPrefab)
      return;
    this.spawnedCompleteEffect = Object.Instantiate<GameObject>(completeEffectPrefab, this.tierCompleteEffectPoint.position, completeEffectPrefab.transform.rotation);
    this.spawnedCompleteEffect.SetActive(false);
    this.StartCoroutine((IEnumerator) this.TierCompleteEffectDelayed());
  }

  private IEnumerator TierCompleteEffectDelayed()
  {
    yield return (object) new WaitForSeconds(this.tierCompleteEffectDelay);
    this.spawnedCompleteEffect.SetActive(true);
  }

  private void SetDisplayObject(BossStatueTrophyPlaque.DisplayType type)
  {
    foreach (GameObject displayObject in this.displayObjects)
      displayObject.SetActive(false);
    if (type < BossStatueTrophyPlaque.DisplayType.Tier1)
      return;
    this.displayObjects[(int) type].SetActive(true);
  }

  public static BossStatueTrophyPlaque.DisplayType GetDisplayType(BossStatue.Completion completion)
  {
    BossStatueTrophyPlaque.DisplayType displayType = BossStatueTrophyPlaque.DisplayType.None;
    if (completion.completedTier3)
      displayType = BossStatueTrophyPlaque.DisplayType.Tier3;
    else if (completion.completedTier2)
      displayType = BossStatueTrophyPlaque.DisplayType.Tier2;
    else if (completion.completedTier1)
      displayType = BossStatueTrophyPlaque.DisplayType.Tier1;
    return displayType;
  }

  public enum DisplayType
  {
    None = -1, // 0xFFFFFFFF
    Tier1 = 0,
    Tier2 = 1,
    Tier3 = 2,
  }
}
