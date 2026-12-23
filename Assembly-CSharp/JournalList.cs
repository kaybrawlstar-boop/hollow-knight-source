// Decompiled with JetBrains decompiler
// Type: JournalList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class JournalList : MonoBehaviour
{
  public GameObject[] list;
  public GameObject[] listInv;
  private GameObject[] currentList;
  private PlayerData pd;
  public float yDistance = -1.5f;
  private Vector3 selfPos;
  public int itemCount = -1;
  public int firstNewItem;

  public void BuildEnemyList()
  {
    this.pd = PlayerData.instance;
    this.firstNewItem = -1;
    this.listInv = new GameObject[this.list.Length];
    for (int index = 0; index < this.list.Length; ++index)
    {
      if ((Object) this.list[index] != (Object) null)
      {
        ++this.itemCount;
        GameObject gameObject = Object.Instantiate<GameObject>(this.list[index]);
        gameObject.transform.SetParent(this.transform, false);
        this.listInv[this.itemCount] = gameObject;
      }
      else
        Debug.LogErrorFormat("JournalList cannot instantiate item {0} in enemyList as it is NULL", (object) index);
    }
  }

  public void UpdateEnemyList()
  {
    this.firstNewItem = -1;
    this.itemCount = -1;
    float y = 0.0f;
    this.currentList = new GameObject[this.listInv.Length];
    for (int index = 0; index < this.listInv.Length; ++index)
    {
      GameObject gameObject = this.listInv[index];
      JournalEntryStats component = gameObject.GetComponent<JournalEntryStats>();
      if (this.pd.GetBool(this.listInv[index].GetComponent<JournalEntryStats>().GetPlayerDataBoolName()) || this.pd.GetBool("fillJournal"))
      {
        ++this.itemCount;
        gameObject.SetActive(true);
        gameObject.transform.localPosition = new Vector3(0.0f, y, 0.0f);
        component.itemNumber = this.itemCount;
        this.currentList[this.itemCount] = gameObject;
        y += this.yDistance;
        if (this.pd.GetBool(component.GetPlayerDataNewDataName()) && this.firstNewItem == -1)
          this.firstNewItem = this.itemCount;
      }
      else
      {
        gameObject.SetActive(false);
        gameObject.GetComponent<JournalEntryStats>().itemNumber = -10;
      }
    }
  }

  public int GetItemCount() => this.itemCount;

  public string GetNameConvo(int itemNum)
  {
    return this.currentList[itemNum].GetComponent<JournalEntryStats>().GetNameConvo() ?? "";
  }

  public string GetDescConvo(int itemNum)
  {
    return this.currentList[itemNum].GetComponent<JournalEntryStats>().GetDescConvo();
  }

  public bool GetWarriorGhost(int itemNum)
  {
    return this.currentList[itemNum].GetComponent<JournalEntryStats>().GetWarriorGhost();
  }

  public bool GetGrimm(int itemNum)
  {
    return this.currentList[itemNum].GetComponent<JournalEntryStats>().GetGrimm();
  }

  public string GetNotesConvo(int itemNum)
  {
    return this.currentList[itemNum].GetComponent<JournalEntryStats>().GetNotesConvo();
  }

  public string GetPlayerDataBoolName(int itemNum)
  {
    return this.currentList[itemNum].GetComponent<JournalEntryStats>().GetPlayerDataBoolName();
  }

  public string GetPlayerDataKillsName(int itemNum)
  {
    return this.currentList[itemNum].GetComponent<JournalEntryStats>().GetPlayerDataKillsName();
  }

  public string GetPlayerDataNewDataName(int itemNum)
  {
    return this.currentList[itemNum].GetComponent<JournalEntryStats>().GetPlayerDataNewDataName();
  }

  public Sprite GetSprite(int itemNum)
  {
    return this.currentList[itemNum].GetComponent<JournalEntryStats>().GetSprite();
  }

  public float GetYDistance() => this.yDistance;

  public int GetFirstNewItem() => this.firstNewItem;
}
