// Decompiled with JetBrains decompiler
// Type: InvNailSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InvNailSprite : MonoBehaviour
{
  public Sprite level1;
  public Sprite level2;
  public Sprite level3;
  public Sprite level4;
  public Sprite level5;
  private SpriteRenderer spriteRenderer;
  private PlayerData playerData;

  private void Awake() => this.spriteRenderer = this.GetComponent<SpriteRenderer>();

  private void OnEnable()
  {
    if (this.playerData == null)
      this.playerData = PlayerData.instance;
    switch (this.playerData.GetInt("nailSmithUpgrades"))
    {
      case 0:
        this.spriteRenderer.sprite = this.level1;
        break;
      case 1:
        this.spriteRenderer.sprite = this.level2;
        break;
      case 2:
        this.spriteRenderer.sprite = this.level3;
        break;
      case 3:
        this.spriteRenderer.sprite = this.level4;
        break;
      case 4:
        this.spriteRenderer.sprite = this.level5;
        break;
      default:
        this.spriteRenderer.sprite = this.level1;
        break;
    }
  }
}
