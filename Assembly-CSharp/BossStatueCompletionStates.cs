// Decompiled with JetBrains decompiler
// Type: BossStatueCompletionStates
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class BossStatueCompletionStates : MonoBehaviour
{
  public BossSummaryBoard bossListSource;
  public BossStatueCompletionStates.State defaultState;
  [ArrayForEnum(typeof (BossStatueCompletionStates.Tiers))]
  public BossStatueCompletionStates.State[] tierStates;
  public bool checkTiersAdditive = true;

  private void OnValidate()
  {
    ArrayForEnumAttribute.EnsureArraySize<BossStatueCompletionStates.State>(ref this.tierStates, typeof (BossStatueCompletionStates.Tiers));
  }

  private void Start()
  {
    BossStatueCompletionStates.Tiers? highestCompletedTier = this.GetHighestCompletedTier();
    if (!highestCompletedTier.HasValue)
    {
      this.defaultState.SetActive(true);
    }
    else
    {
      for (int index = 0; index < this.tierStates.Length; ++index)
        this.tierStates[index].SetActive(false);
      for (int index = 0; index < this.tierStates.Length; ++index)
      {
        if ((BossStatueCompletionStates.Tiers) index == highestCompletedTier.Value)
          this.tierStates[index].SetActive(true);
      }
    }
  }

  public BossStatueCompletionStates.Tiers? GetHighestCompletedTier()
  {
    for (int tier = Enum.GetNames(typeof (BossStatueCompletionStates.Tiers)).Length - 1; tier >= 0; --tier)
    {
      if (this.GetIsTierCompleted((BossStatueCompletionStates.Tiers) tier))
        return new BossStatueCompletionStates.Tiers?((BossStatueCompletionStates.Tiers) tier);
    }
    return new BossStatueCompletionStates.Tiers?();
  }

  public bool GetIsTierCompleted(BossStatueCompletionStates.Tiers tier)
  {
    int completed = 0;
    int total = 0;
    this.CountCompletion(tier, out completed, out total);
    Debug.Log((object) $"Counted completion for {this.gameObject.name}, Total: {total}, Completed: {completed}, Tier: {tier.ToString()}");
    return completed >= total;
  }

  public void CountCompletion(
    BossStatueCompletionStates.Tiers tier,
    out int completed,
    out int total)
  {
    completed = 0;
    total = 0;
    foreach (BossStatue bossStatue in (bool) (UnityEngine.Object) this.bossListSource ? this.bossListSource.bossStatues.ToArray() : new BossStatue[0])
    {
      if (bossStatue.gameObject.activeInHierarchy && !bossStatue.hasNoTiers && !bossStatue.dontCountCompletion)
      {
        if (bossStatue.HasRegularVersion)
        {
          ++total;
          if (this.HasCompletedTier(bossStatue.StatueState, tier))
            ++completed;
        }
        if (bossStatue.HasDreamVersion)
        {
          ++total;
          if (this.HasCompletedTier(bossStatue.DreamStatueState, tier))
            ++completed;
        }
      }
    }
  }

  private bool HasCompletedTier(
    BossStatue.Completion completion,
    BossStatueCompletionStates.Tiers tier)
  {
    switch (tier)
    {
      case BossStatueCompletionStates.Tiers.Tier1:
        if (completion.completedTier1)
          return true;
        break;
      case BossStatueCompletionStates.Tiers.Tier2:
        if (completion.completedTier2)
          return true;
        break;
      case BossStatueCompletionStates.Tiers.Tier3:
        if (completion.completedTier3)
          return true;
        break;
    }
    return this.checkTiersAdditive && tier < (BossStatueCompletionStates.Tiers) (Enum.GetNames(typeof (BossStatueCompletionStates.Tiers)).Length - 1) && this.HasCompletedTier(completion, tier + 1);
  }

  public enum Tiers
  {
    Tier1,
    Tier2,
    Tier3,
  }

  [Serializable]
  public struct State
  {
    [SerializeField]
    private GameObject gameObject;
    [SerializeField]
    private string playmakerEvent;

    public void SetActive(bool value)
    {
      if (!(bool) (UnityEngine.Object) this.gameObject)
        return;
      this.gameObject.SetActive(value);
      if (!value || string.IsNullOrEmpty(this.playmakerEvent))
        return;
      FSMUtility.SendEventToGameObject(this.gameObject, this.playmakerEvent);
    }
  }
}
