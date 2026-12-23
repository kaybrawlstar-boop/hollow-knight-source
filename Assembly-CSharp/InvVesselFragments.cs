// Decompiled with JetBrains decompiler
// Type: InvVesselFragments
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class InvVesselFragments : MonoBehaviour
{
  public SpriteRenderer self;
  public SpriteRenderer piece1;
  public SpriteRenderer piece2;
  public SpriteRenderer full;
  public Sprite backboardSprite;
  public Sprite singlePieceSprite;
  public Sprite doublePieceSprite;
  public Sprite fullSprite;
  public Sprite emptySprite;
  private PlayerData playerData;

  private void OnEnable()
  {
    if (this.playerData == null)
      this.playerData = PlayerData.instance;
    if (this.playerData.GetInt("MPReserveMax") == this.playerData.GetInt("MPReserveCap"))
    {
      this.full.sprite = this.fullSprite;
      this.self.sprite = this.emptySprite;
      this.piece1.sprite = this.emptySprite;
      this.piece2.sprite = this.emptySprite;
    }
    else if (this.playerData.GetInt("vesselFragments") == 2)
    {
      this.full.sprite = this.emptySprite;
      this.self.sprite = this.backboardSprite;
      this.piece1.sprite = this.emptySprite;
      this.piece2.sprite = this.doublePieceSprite;
    }
    else if (this.playerData.GetInt("vesselFragments") == 1)
    {
      this.full.sprite = this.emptySprite;
      this.self.sprite = this.backboardSprite;
      this.piece1.sprite = this.singlePieceSprite;
      this.piece2.sprite = this.emptySprite;
    }
    else
    {
      this.full.sprite = this.emptySprite;
      this.self.sprite = this.backboardSprite;
      this.piece1.sprite = this.emptySprite;
      this.piece2.sprite = this.emptySprite;
    }
  }
}
