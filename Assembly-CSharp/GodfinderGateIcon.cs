// Decompiled with JetBrains decompiler
// Type: GodfinderGateIcon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class GodfinderGateIcon : MonoBehaviour
{
  [ArrayForEnum(typeof (GodfinderGateIcon.IconType))]
  public GameObject[] icons;
  public string completionPD;
  [Tooltip("If assigned, icon will show unlocked when tier CAN be unlocked, rather than when the lock has been broken.")]
  public BossSequence unlockedSequence;
  public string requiredPDBool;

  private void Reset() => this.OnValidate();

  private void OnValidate()
  {
    int length = Enum.GetNames(typeof (GodfinderGateIcon.IconType)).Length;
    if (this.icons.Length == length)
      return;
    GameObject[] icons = this.icons;
    this.icons = new GameObject[length];
    for (int index = 0; index < icons.Length; ++index)
      this.icons[index] = icons[index];
  }

  private void SetIcon(GodfinderGateIcon.IconType type)
  {
    for (int index = 0; index < this.icons.Length; ++index)
    {
      if ((bool) (UnityEngine.Object) this.icons[index])
        this.icons[index].SetActive((GodfinderGateIcon.IconType) index == type);
    }
  }

  public void Evaluate()
  {
    if (!string.IsNullOrEmpty(this.requiredPDBool) && !GameManager.instance.GetPlayerDataBool(this.requiredPDBool))
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      BossSequenceDoor.Completion playerDataVariable = GameManager.instance.GetPlayerDataVariable<BossSequenceDoor.Completion>(this.completionPD);
      if (playerDataVariable.allBindings)
        this.SetIcon(GodfinderGateIcon.IconType.CompleteRadiant);
      else if (playerDataVariable.completed)
        this.SetIcon(GodfinderGateIcon.IconType.Complete);
      else if (playerDataVariable.unlocked || playerDataVariable.canUnlock || (bool) (UnityEngine.Object) this.unlockedSequence && this.unlockedSequence.IsUnlocked())
        this.SetIcon(GodfinderGateIcon.IconType.Unbound);
      else
        this.SetIcon(GodfinderGateIcon.IconType.Bound);
      this.gameObject.SetActive(true);
    }
  }

  public enum IconType
  {
    Bound,
    Unbound,
    Complete,
    CompleteRadiant,
  }
}
