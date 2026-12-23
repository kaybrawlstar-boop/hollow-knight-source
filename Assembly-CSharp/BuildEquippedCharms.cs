// Decompiled with JetBrains decompiler
// Type: BuildEquippedCharms
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class BuildEquippedCharms : MonoBehaviour
{
  public Color notchFullColor;
  public Color notchOverColor;
  public List<int> equippedCharms;
  public List<GameObject> gameObjectList;
  public List<GameObject> instanceList;
  private PlayerData pd;
  private GameObject textNotches;
  public GameObject nextDot;
  public GameObject charmsFolder;
  private GameManager gm;
  public int charmSlots;
  public int charmSlotsFilled;
  public int equippedAmount;
  public int uiItems;
  private float START_X = -7.28f;
  private float START_Y = -3.86f;
  private float CHARM_SCALE = 1.15f;
  private float CHARM_DISTANCE_X = 1.76f;

  private void Start()
  {
  }

  private void BuildCharmList()
  {
    if ((Object) this.gm == (Object) null)
      this.gm = GameManager.instance;
    if (this.pd == null)
      this.pd = PlayerData.instance;
    this.uiItems = 0;
    this.equippedCharms = this.pd.GetVariable<List<int>>("equippedCharms");
    this.charmSlots = this.pd.GetInt("charmSlots");
    this.charmSlotsFilled = this.pd.GetInt("charmSlotsFilled");
    this.equippedAmount = 0;
    int count = this.pd.GetVariable<List<int>>("equippedCharms").Count;
    float num;
    if (count < 9)
    {
      num = this.CHARM_DISTANCE_X;
    }
    else
    {
      switch (count)
      {
        case 9:
          num = 1.7f;
          break;
        case 10:
          num = 1.5f;
          break;
        default:
          num = 1.4f;
          break;
      }
    }
    this.instanceList = new List<GameObject>();
    this.gm.StoryRecord_charmsChanged();
    float startX = this.START_X;
    for (int index = 0; index < this.equippedCharms.Count; ++index)
    {
      GameObject gameObject = Object.Instantiate<GameObject>(this.gameObjectList[this.equippedCharms[index] - 1]);
      gameObject.transform.position = new Vector3(startX, this.START_Y, -10f);
      gameObject.transform.SetParent(this.charmsFolder.transform, false);
      gameObject.transform.localScale = new Vector3(this.CHARM_SCALE, this.CHARM_SCALE, this.CHARM_SCALE);
      this.gm.StoryRecord_charmEquipped(gameObject.name);
      gameObject.name = this.equippedCharms[index].ToString();
      gameObject.GetComponent<CharmItem>().listNumber = index + 1;
      this.instanceList.Add(gameObject);
      startX += num;
    }
    this.uiItems = this.instanceList.Count;
    if (this.pd.GetInt("charmSlotsFilled") < this.pd.GetInt("charmSlots"))
    {
      ++this.uiItems;
      this.instanceList.Add(this.nextDot);
    }
    this.nextDot.transform.localPosition = new Vector3(startX, this.START_Y, -6f);
    this.nextDot.GetComponent<CharmItem>().listNumber = this.instanceList.Count + 1;
    this.UpdateNotches();
  }

  public void UpdateNotches()
  {
  }

  public GameObject GetObjectAt(int listNumber) => this.instanceList[listNumber - 1];

  public int GetUICount() => this.uiItems;

  public string GetItemName(int itemNum) => this.instanceList[itemNum - 1].name;
}
