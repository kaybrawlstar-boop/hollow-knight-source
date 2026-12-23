// Decompiled with JetBrains decompiler
// Type: MapMarkerButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class MapMarkerButton : MonoBehaviour
{
  public int neededMarkerTypes = 2;
  public MapMarkerButton.DisableType disable;
  public bool keepDisabled;
  private bool shouldDisable;
  private SpriteRenderer spriteRenderer;

  private void Awake() => this.spriteRenderer = this.GetComponent<SpriteRenderer>();

  private void OnEnable()
  {
    PlayerData playerData = GameManager.instance.playerData;
    if (playerData == null)
      return;
    if ((playerData.GetBool("hasMarker_b") ? 1 : 0) + (playerData.GetBool("hasMarker_r") ? 1 : 0) + (playerData.GetBool("hasMarker_w") ? 1 : 0) + (playerData.GetBool("hasMarker_y") ? 1 : 0) < this.neededMarkerTypes)
    {
      this.DoDisable();
      this.shouldDisable = true;
    }
    else
      this.shouldDisable = false;
  }

  private void Update()
  {
    if (!this.keepDisabled || !this.shouldDisable)
      return;
    this.DoDisable();
  }

  private void DoDisable()
  {
    switch (this.disable)
    {
      case MapMarkerButton.DisableType.GameObject:
        if (!this.gameObject.activeSelf)
          break;
        this.gameObject.SetActive(false);
        break;
      case MapMarkerButton.DisableType.SpriteRenderer:
        if (!(bool) (Object) this.spriteRenderer || !this.spriteRenderer.enabled)
          break;
        this.spriteRenderer.enabled = false;
        break;
    }
  }

  public enum DisableType
  {
    GameObject,
    SpriteRenderer,
  }
}
