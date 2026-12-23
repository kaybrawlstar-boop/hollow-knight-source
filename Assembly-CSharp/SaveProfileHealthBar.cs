// Decompiled with JetBrains decompiler
// Type: SaveProfileHealthBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class SaveProfileHealthBar : MonoBehaviour
{
  private int buttonsToShow;
  private Image[] healthUnits;
  public Sprite normalHealth;
  public Sprite steelHealth;

  public void Awake() => this.healthUnits = this.GetComponentsInChildren<Image>(true);

  public void showHealth(int numberToShow, bool steelsoulMode)
  {
    if (this.healthUnits == null)
      this.Awake();
    if (numberToShow <= 0)
      return;
    this.buttonsToShow = numberToShow;
    for (int index = 0; index < this.healthUnits.Length; ++index)
    {
      if (index < this.buttonsToShow)
        this.healthUnits[index].gameObject.SetActive(true);
      else
        this.healthUnits[index].gameObject.SetActive(false);
      this.healthUnits[index].sprite = !steelsoulMode ? this.normalHealth : this.steelHealth;
    }
  }
}
