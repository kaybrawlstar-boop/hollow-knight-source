// Decompiled with JetBrains decompiler
// Type: ShopMenuStock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ShopMenuStock : MonoBehaviour
{
  public GameObject masterList;
  public GameObject[] stock;
  public GameObject[] stockInv;
  public GameObject[] stockAlt;
  public string altPlayerDataBool;
  public string altPlayerDataBoolAlt;
  private Dictionary<GameObject, GameObject> spawnedStock;
  public float yDistance = -1.5f;
  private Vector3 selfPos;
  public int itemCount = -1;

  private void Start()
  {
    PlayerData instance = PlayerData.instance;
    if (this.altPlayerDataBool != "" && (instance.GetBool(this.altPlayerDataBool) || this.altPlayerDataBoolAlt != "" && instance.GetBool(this.altPlayerDataBoolAlt)))
      this.stock = this.stockAlt;
    this.SpawnStock();
  }

  private void SpawnStock()
  {
    if ((bool) (Object) this.masterList)
    {
      ShopMenuStock component = this.masterList.GetComponent<ShopMenuStock>();
      if ((bool) (Object) component)
        this.spawnedStock = component.spawnedStock;
    }
    if (this.spawnedStock != null || this.stock.Length == 0)
      return;
    this.spawnedStock = new Dictionary<GameObject, GameObject>(this.stock.Length);
    foreach (GameObject gameObject1 in this.stock)
    {
      GameObject gameObject2 = Object.Instantiate<GameObject>(gameObject1);
      gameObject2.SetActive(false);
      this.spawnedStock.Add(gameObject1, gameObject2);
    }
  }

  public void UpdateStock()
  {
    PlayerData instance = PlayerData.instance;
    if (!(this.altPlayerDataBool != "") || !instance.GetBool(this.altPlayerDataBool))
      return;
    this.stock = this.stockAlt;
  }

  private void BuildFromMasterList()
  {
    this.masterList = this.transform.parent.gameObject;
    this.stock = this.masterList.GetComponent<ShopMenuStock>().stock;
  }

  public bool StockLeft()
  {
    PlayerData instance = PlayerData.instance;
    bool flag = false;
    if (instance != null)
    {
      for (int index = 0; index < this.stock.Length; ++index)
      {
        if (this.stock[index].GetComponent<ShopItemStats>().requiredPlayerDataBool == "" || this.stock[index].GetComponent<ShopItemStats>().requiredPlayerDataBool == "Null" || this.stock[index].GetComponent<ShopItemStats>().requiredPlayerDataBool == null)
        {
          if (!instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetPlayerDataBoolName()) && (this.stock[index].GetComponent<ShopItemStats>().removalPlayerDataBool == "" || !instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetRemovalPlayerDataBoolName())))
            flag = true;
        }
        else if (!instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetPlayerDataBoolName()) && instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetRequiredPlayerDataBoolName()) && (this.stock[index].GetComponent<ShopItemStats>().removalPlayerDataBool == "" || !instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetRemovalPlayerDataBoolName())))
          flag = true;
      }
    }
    return flag;
  }

  private void BuildItemList()
  {
    PlayerData instance = PlayerData.instance;
    if (this.spawnedStock == null)
      this.SpawnStock();
    this.itemCount = -1;
    float y = 0.0f;
    this.stockInv = new GameObject[this.stock.Length];
    for (int index = 0; index < this.stock.Length; ++index)
    {
      if (this.stock[index].GetComponent<ShopItemStats>().requiredPlayerDataBool == "" || this.stock[index].GetComponent<ShopItemStats>().requiredPlayerDataBool == "Null" || this.stock[index].GetComponent<ShopItemStats>().requiredPlayerDataBool == null)
      {
        if ((!instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetPlayerDataBoolName()) || this.stock[index].GetComponent<ShopItemStats>().playerDataBoolName == "" || this.stock[index].GetComponent<ShopItemStats>().playerDataBoolName == "Null" || this.stock[index].GetComponent<ShopItemStats>().playerDataBoolName == null) && (this.stock[index].GetComponent<ShopItemStats>().removalPlayerDataBool == "" || !instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetRemovalPlayerDataBoolName())))
        {
          ++this.itemCount;
          GameObject gameObject = this.spawnedStock[this.stock[index]];
          gameObject.transform.SetParent(this.transform, false);
          gameObject.transform.localPosition = new Vector3(0.0f, y, 0.0f);
          gameObject.GetComponent<ShopItemStats>().itemNumber = this.itemCount;
          this.stockInv[this.itemCount] = gameObject;
          y += this.yDistance;
          gameObject.SetActive(true);
        }
      }
      else if ((!instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetPlayerDataBoolName()) || this.stock[index].GetComponent<ShopItemStats>().playerDataBoolName == "" || this.stock[index].GetComponent<ShopItemStats>().playerDataBoolName == "Null" || this.stock[index].GetComponent<ShopItemStats>().playerDataBoolName == null) && instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetRequiredPlayerDataBoolName()) && (this.stock[index].GetComponent<ShopItemStats>().removalPlayerDataBool == "" || !instance.GetBool(this.stock[index].GetComponent<ShopItemStats>().GetRemovalPlayerDataBoolName())))
      {
        ++this.itemCount;
        GameObject gameObject = this.spawnedStock[this.stock[index]];
        gameObject.transform.SetParent(this.transform, false);
        gameObject.transform.localPosition = new Vector3(0.0f, y, 0.0f);
        gameObject.GetComponent<ShopItemStats>().itemNumber = this.itemCount;
        this.stockInv[this.itemCount] = gameObject;
        y += this.yDistance;
        gameObject.SetActive(true);
      }
    }
  }

  public int GetItemCount() => this.itemCount;

  public int GetCost(int itemNum) => this.stockInv[itemNum].GetComponent<ShopItemStats>().GetCost();

  public int GetNotchCost(int itemNum)
  {
    return this.stockInv[itemNum].GetComponent<ShopItemStats>().GetNotchCost();
  }

  public string GetNameConvo(int itemNum)
  {
    return this.stockInv[itemNum].GetComponent<ShopItemStats>().GetNameConvo();
  }

  public string GetDescConvo(int itemNum)
  {
    return this.stockInv[itemNum].GetComponent<ShopItemStats>().GetDescConvo();
  }

  public string GetPlayerDataBoolName(int itemNum)
  {
    return this.stockInv[itemNum].GetComponent<ShopItemStats>().GetPlayerDataBoolName();
  }

  public int GetSpecialType(int itemNum)
  {
    return this.stockInv[itemNum].GetComponent<ShopItemStats>().GetSpecialType();
  }

  public int GetRelicNumber(int itemNum)
  {
    return this.stockInv[itemNum].GetComponent<ShopItemStats>().GetRelicNumber();
  }

  public int GetCharmsRequired(int itemNum)
  {
    return this.stockInv[itemNum].GetComponent<ShopItemStats>().GetCharmsRequired();
  }

  public float GetYDistance() => this.yDistance;

  public Sprite GetItemSprite(int itemNum)
  {
    return this.stockInv[itemNum].transform.Find("Item Sprite").gameObject.GetComponent<SpriteRenderer>().sprite;
  }

  public Vector3 GetItemSpriteScale(int itemNum)
  {
    return this.stockInv[itemNum].transform.Find("Item Sprite").gameObject.transform.localScale;
  }

  public bool CanBuy(int itemNum)
  {
    PlayerData instance = PlayerData.instance;
    bool flag = this.stockInv[itemNum].GetComponent<ShopItemStats>().relicNumber > 0 || instance.GetInt("geo") >= this.stockInv[itemNum].GetComponent<ShopItemStats>().GetCost();
    if (instance.GetInt("charmsOwned") < this.stockInv[itemNum].GetComponent<ShopItemStats>().charmsRequired)
      flag = false;
    return flag;
  }

  public GameObject GetItemGameObject(int itemNum) => this.stockInv[itemNum];
}
