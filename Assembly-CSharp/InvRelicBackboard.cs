// Decompiled with JetBrains decompiler
// Type: InvRelicBackboard
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InvRelicBackboard : MonoBehaviour
{
  public Sprite activeSprite;
  public Sprite inactiveSprite;
  private PlayerData playerData;
  private SpriteRenderer spriteRenderer;

  private void Awake() => this.spriteRenderer = this.GetComponent<SpriteRenderer>();

  private void OnEnable()
  {
    if (!((Object) this.spriteRenderer != (Object) null))
      return;
    if (this.playerData == null)
      this.playerData = PlayerData.instance;
    if (!this.playerData.GetBool("foundTrinket1") && !this.playerData.GetBool("foundTrinket2") && !this.playerData.GetBool("foundTrinket3") && !this.playerData.GetBool("foundTrinket4"))
      this.spriteRenderer.sprite = this.inactiveSprite;
    else
      this.spriteRenderer.sprite = this.activeSprite;
  }
}
