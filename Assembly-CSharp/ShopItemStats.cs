// Decompiled with JetBrains decompiler
// Type: ShopItemStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using TMPro;
using UnityEngine;

#nullable disable
public class ShopItemStats : MonoBehaviour
{
  public string playerDataBoolName;
  public string nameConvo;
  public string descConvo;
  public string priceConvo;
  public string requiredPlayerDataBool;
  public string removalPlayerDataBool;
  [Tooltip("0 = None, 1 = Heart Piece, 2 = Charm, 3 = Soul Piece, 4 = Relic1,  5 = Relic2, 6 = Relic3, 7 = Relic4, 8 = Notch, 9 = Map, 10 = Simple Key, 11 = Rancid Egg, 12 = Repair Glass HP, 13 = Repair Glass Geo, 14 = Repair Glass Attack, 15 = Salubra's Blessing, 16 = Map Pin, 17 = Map Marker")]
  public int specialType;
  public int relicNumber;
  public int charmsRequired;
  public Color activeColour;
  public Color inactiveColour;
  public bool dungDiscount;
  public bool relic;
  public string relicPDInt;
  [Header("Charms Only")]
  public string notchCostBool;
  [Header("Don't need to enter below variables!")]
  public int cost;
  private int runningCost;
  public int itemNumber;
  public bool canBuy;
  private PlayerData playerData;
  private int notchCost;
  private float topY = 4.9f;
  private float botY = -5.25f;
  private bool hidden = true;
  private PlayerData pd;
  private GameObject geoSprite;
  private GameObject itemSprite;
  private GameObject itemCost;

  private void Awake()
  {
    if (this.pd == null)
      this.pd = PlayerData.instance;
    string s = Language.Language.Get(this.priceConvo, "Prices");
    try
    {
      this.cost = int.Parse(s);
    }
    catch
    {
      Debug.LogError((object) $"Input string \"{s}\"could not be parsed to int");
    }
    if (this.specialType == 2)
    {
      this.playerData = PlayerData.instance;
      this.notchCost = this.playerData.GetInt(this.notchCostBool);
    }
    this.geoSprite = this.transform.Find("Geo Sprite").gameObject;
    this.itemSprite = this.transform.Find("Item Sprite").gameObject;
    this.itemCost = this.transform.Find("Item cost").gameObject;
  }

  private void OnEnable()
  {
    this.runningCost = this.cost;
    if (this.dungDiscount && this.pd.GetBool("equippedCharm_10"))
      this.runningCost = (int) ((double) this.cost * 0.800000011920929);
    this.itemCost.GetComponent<TextMeshPro>().text = this.runningCost.ToString();
    IEnumerator enumerator = (IEnumerator) this.transform.GetEnumerator();
    try
    {
      while (enumerator.MoveNext())
        ((Component) enumerator.Current).gameObject.SetActive(false);
    }
    finally
    {
      if (enumerator is IDisposable disposable)
        disposable.Dispose();
    }
    this.hidden = true;
    if (this.relic)
    {
      this.SetCanBuy(true);
      string str = this.pd.GetInt(this.relicPDInt).ToString();
      this.transform.Find("Amount").gameObject.GetComponent<TextMeshPro>().text = str;
    }
    else if (this.pd.GetInt("geo") >= this.runningCost && this.pd.GetInt("charmsOwned") >= this.charmsRequired)
    {
      this.geoSprite.GetComponent<SpriteRenderer>().color = this.activeColour;
      this.itemSprite.GetComponent<SpriteRenderer>().color = this.activeColour;
      this.itemCost.GetComponent<TextMeshPro>().color = this.activeColour;
    }
    else
    {
      this.geoSprite.GetComponent<SpriteRenderer>().color = this.inactiveColour;
      this.itemSprite.GetComponent<SpriteRenderer>().color = this.inactiveColour;
      this.itemCost.GetComponent<TextMeshPro>().color = this.inactiveColour;
    }
  }

  private void Update()
  {
    float y = this.transform.position.y;
    if ((double) y > (double) this.topY || (double) y < (double) this.botY)
    {
      if (this.hidden)
        return;
      IEnumerator enumerator = (IEnumerator) this.transform.GetEnumerator();
      try
      {
        while (enumerator.MoveNext())
          ((Component) enumerator.Current).gameObject.SetActive(false);
      }
      finally
      {
        if (enumerator is IDisposable disposable)
          disposable.Dispose();
      }
      this.hidden = true;
    }
    else
    {
      if (!this.hidden)
        return;
      IEnumerator enumerator = (IEnumerator) this.transform.GetEnumerator();
      try
      {
        while (enumerator.MoveNext())
          ((Component) enumerator.Current).gameObject.SetActive(true);
      }
      finally
      {
        if (enumerator is IDisposable disposable)
          disposable.Dispose();
      }
      this.hidden = false;
    }
  }

  public int GetCost() => this.runningCost;

  public int GetNotchCost()
  {
    if (this.notchCost == 0 && this.specialType == 2)
    {
      this.playerData = PlayerData.instance;
      this.notchCost = this.playerData.GetInt(this.notchCostBool);
    }
    return this.notchCost;
  }

  public int GetCharmsRequired() => this.charmsRequired;

  public int GetRelicNumber() => this.relicNumber;

  public string GetNameConvo() => this.nameConvo;

  public string GetDescConvo() => this.descConvo;

  public string GetPlayerDataBoolName() => this.playerDataBoolName;

  public string GetRequiredPlayerDataBoolName() => this.requiredPlayerDataBool;

  public string GetRemovalPlayerDataBoolName() => this.removalPlayerDataBool;

  public int GetItemNumber() => this.itemNumber;

  public int GetSpecialType() => this.specialType;

  public bool CanBuy() => this.canBuy;

  public void SetCanBuy(bool can) => this.canBuy = can;

  public void SetDescConvo(string convo) => this.descConvo = convo;

  public void SetCost(int newCost)
  {
    this.cost = newCost;
    this.runningCost = this.cost;
  }
}
