// Decompiled with JetBrains decompiler
// Type: JournalListOld
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class JournalListOld : MonoBehaviour
{
  public GameObject[] list;
  public GameObject[] listInv;
  public PlayerData pd;
  public float yDistance = -1.5f;
  private Vector3 selfPos;
  public int itemCount = -1;
  public int firstNewItem;

  private void Start()
  {
  }

  private void BuildItemList()
  {
    Debug.Log((object) "build item list");
    this.firstNewItem = -1;
    this.itemCount = -1;
    this.pd = PlayerData.instance;
    float y = 0.0f;
    this.listInv = new GameObject[this.list.Length];
    for (int index = 0; index < this.list.Length; ++index)
    {
      if (this.pd.GetBool(this.list[index].GetComponent<JournalEntryStats>().GetPlayerDataBoolName()) || this.pd.GetBool("fillJournal"))
      {
        ++this.itemCount;
        GameObject gameObject = Object.Instantiate<GameObject>(this.list[index]);
        gameObject.transform.position = new Vector3(0.0f, y, 0.0f);
        gameObject.transform.SetParent(this.transform, false);
        gameObject.GetComponent<JournalEntryStats>().itemNumber = this.itemCount;
        this.listInv[this.itemCount] = gameObject;
        y += this.yDistance;
        if (this.pd.GetBool(this.list[index].GetComponent<JournalEntryStats>().GetPlayerDataNewDataName()) && this.firstNewItem == -1)
          this.firstNewItem = this.itemCount;
      }
    }
  }

  public int GetItemCount() => this.itemCount;

  public string GetNameConvo(int itemNum)
  {
    return this.listInv[itemNum].GetComponent<JournalEntryStats>().GetNameConvo();
  }

  public string GetDescConvo(int itemNum)
  {
    return this.listInv[itemNum].GetComponent<JournalEntryStats>().GetDescConvo();
  }

  public bool GetWarriorGhost(int itemNum)
  {
    return this.listInv[itemNum].GetComponent<JournalEntryStats>().GetWarriorGhost();
  }

  public string GetNotesConvo(int itemNum)
  {
    return this.listInv[itemNum].GetComponent<JournalEntryStats>().GetNotesConvo();
  }

  public string GetPlayerDataBoolName(int itemNum)
  {
    return this.listInv[itemNum].GetComponent<JournalEntryStats>().GetPlayerDataBoolName();
  }

  public string GetPlayerDataKillsName(int itemNum)
  {
    return this.listInv[itemNum].GetComponent<JournalEntryStats>().GetPlayerDataKillsName();
  }

  public string GetPlayerDataNewDataName(int itemNum)
  {
    return this.listInv[itemNum].GetComponent<JournalEntryStats>().GetPlayerDataNewDataName();
  }

  public Sprite GetSprite(int itemNum)
  {
    return this.listInv[itemNum].GetComponent<JournalEntryStats>().GetSprite();
  }

  public float GetYDistance() => this.yDistance;

  public int GetFirstNewItem() => this.firstNewItem;
}
