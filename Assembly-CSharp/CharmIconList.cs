// Decompiled with JetBrains decompiler
// Type: CharmIconList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CharmIconList : MonoBehaviour
{
  public static CharmIconList Instance;
  public Sprite[] spriteList;
  public Sprite unbreakableHeart;
  public Sprite unbreakableGreed;
  public Sprite unbreakableStrength;
  public Sprite grimmchildLevel1;
  public Sprite grimmchildLevel2;
  public Sprite grimmchildLevel3;
  public Sprite grimmchildLevel4;
  public Sprite nymmCharm;
  private PlayerData playerData;

  private void Awake() => CharmIconList.Instance = this;

  private void Start() => this.playerData = PlayerData.instance;

  public Sprite GetSprite(int id)
  {
    this.playerData = PlayerData.instance;
    switch (id)
    {
      case 23:
        if (this.playerData.GetBool("fragileHealth_unbreakable"))
          return this.unbreakableHeart;
        break;
      case 24:
        if (this.playerData.GetBool("fragileGreed_unbreakable"))
          return this.unbreakableGreed;
        break;
      case 25:
        if (this.playerData.GetBool("fragileStrength_unbreakable"))
          return this.unbreakableStrength;
        break;
      case 40:
        if (this.playerData.GetInt("grimmChildLevel") == 1)
          return this.grimmchildLevel1;
        if (this.playerData.GetInt("grimmChildLevel") == 2)
          return this.grimmchildLevel2;
        if (this.playerData.GetInt("grimmChildLevel") == 3)
          return this.grimmchildLevel3;
        if (this.playerData.GetInt("grimmChildLevel") == 4)
          return this.grimmchildLevel4;
        if (this.playerData.GetInt("grimmChildLevel") == 5)
          return this.nymmCharm;
        break;
    }
    return this.spriteList[id];
  }
}
