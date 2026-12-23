// Decompiled with JetBrains decompiler
// Type: RoughMapRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class RoughMapRoom : MonoBehaviour
{
  public Sprite fullSprite;
  public PlayerData pd;
  private GameManager gm;
  private SpriteRenderer sr;
  public bool fullSpriteDisplayed;

  private void Start()
  {
    this.gm = GameManager.instance;
    this.pd = PlayerData.instance;
    this.sr = this.GetComponent<SpriteRenderer>();
  }

  private void OnEnable()
  {
    if ((Object) this.gm == (Object) null)
      this.gm = GameManager.instance;
    if ((Object) this.sr == (Object) null)
      this.sr = this.GetComponent<SpriteRenderer>();
    if (this.fullSpriteDisplayed || !this.gm.playerData.GetVariable<List<string>>("scenesMapped").Contains(this.transform.name) && !this.gm.playerData.GetBool("mapAllRooms"))
      return;
    this.sr.sprite = this.fullSprite;
    this.fullSpriteDisplayed = true;
  }
}
