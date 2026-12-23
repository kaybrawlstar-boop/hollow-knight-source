// Decompiled with JetBrains decompiler
// Type: SaveProfileMPSlots
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class SaveProfileMPSlots : MonoBehaviour
{
  private int slotsToShow;
  private Image[] mpUnits;
  public Sprite normalSoulOrb;
  public Sprite steelSoulOrb;

  private void Awake() => this.mpUnits = this.GetComponentsInChildren<Image>(true);

  public void showMPSlots(int slotsToShow, bool steelsoulMode)
  {
    if (this.mpUnits == null)
      this.Awake();
    if (slotsToShow < 0)
      return;
    this.slotsToShow = slotsToShow;
    for (int index = 0; index < this.mpUnits.Length; ++index)
    {
      if (index < slotsToShow)
        this.mpUnits[index].gameObject.SetActive(true);
      else
        this.mpUnits[index].gameObject.SetActive(false);
      this.mpUnits[index].sprite = !steelsoulMode ? this.normalSoulOrb : this.steelSoulOrb;
    }
  }
}
