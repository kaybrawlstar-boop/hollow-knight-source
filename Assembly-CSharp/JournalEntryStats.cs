// Decompiled with JetBrains decompiler
// Type: JournalEntryStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class JournalEntryStats : MonoBehaviour
{
  public GameObject frameObject;
  public GameObject newDotObject;
  public string playerDataName;
  public string convoName;
  public Sprite sprite;
  public bool warriorGhost;
  public bool grimmEntry;
  [Space(10f)]
  [Header("Below variables don't need to be filled out")]
  [Space(5f)]
  public string nameConvo;
  public string descConvo;
  public string notesConvo;
  public string playerDataKillsName;
  public string playerDataBoolName;
  public string playerDataNewDataName;
  public int itemNumber;
  private PlayerData pd;
  private float timer;
  private float topY = 5.78f;
  private float botY = -6.49f;
  private bool hidden = true;
  private float posOriginalY;
  private float posUpY;
  private float posDownY;
  private Vector3 scaleNormal = new Vector3(0.634f, 0.634f, 0.634f);
  private Vector3 scaleSmall = new Vector3(0.5f, 0.5f, 0.5f);
  private float centreTopY = 1.2f;
  private float centreBotY = -0.38f;
  private GameObject portrait;
  private GameObject nameObject;
  private GameObject frame;
  private GameObject newDot;
  private bool frameVisible;
  private bool dotVisible;
  private bool shrinkingDot;
  private float dotScale = 0.48f;
  private Transform dotTransform;

  private void Awake()
  {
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
    this.pd = PlayerData.instance;
    this.posOriginalY = this.transform.localPosition.y;
    this.posUpY = this.posOriginalY + 0.8f;
    this.posDownY = this.posOriginalY - 0.8f;
    this.portrait = this.transform.Find("Portrait").gameObject;
    this.nameObject = this.transform.Find("Name").gameObject;
    this.frame = UnityEngine.Object.Instantiate<GameObject>(this.frameObject);
    this.frame.transform.parent = this.portrait.transform;
    this.frame.transform.localPosition = new Vector3(0.0f, 0.0f, -0.0001f);
    this.frame.transform.localScale = new Vector3(1f, 1f, 1f);
    this.portrait.SetActive(false);
    this.newDot = UnityEngine.Object.Instantiate<GameObject>(this.newDotObject);
    this.newDot.transform.parent = this.transform;
    this.newDot.transform.localPosition = new Vector3(-0.65f, 0.0f, -0.0001f);
    this.newDot.SetActive(false);
    this.dotTransform = this.newDot.transform;
    this.nameConvo = "NAME_" + this.convoName;
    this.descConvo = "DESC_" + this.convoName;
    this.notesConvo = "NOTE_" + this.convoName;
    this.playerDataKillsName = "kills" + this.playerDataName;
    this.playerDataBoolName = "killed" + this.playerDataName;
    this.playerDataNewDataName = "newData" + this.playerDataName;
  }

  private void OnEnable()
  {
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
    if (!this.frameVisible && this.pd.GetInt(this.playerDataKillsName) <= 0)
    {
      this.frame.GetComponent<SpriteRenderer>().enabled = true;
      this.frameVisible = true;
    }
    if (this.dotVisible || !this.pd.GetBool(this.playerDataNewDataName))
      return;
    this.newDot.GetComponent<SpriteRenderer>().enabled = true;
    this.dotVisible = true;
  }

  private void OnDisable()
  {
    if (!this.dotVisible)
      this.newDot.GetComponent<SpriteRenderer>().enabled = false;
    this.shrinkingDot = false;
  }

  private void Update()
  {
    float y = this.transform.position.y;
    if ((double) y > (double) this.topY || (double) y < (double) this.botY)
    {
      if (!this.hidden)
      {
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
    }
    else if (this.hidden)
    {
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
    if (!this.hidden)
    {
      if ((double) y < (double) this.centreBotY)
      {
        this.portrait.transform.localPosition = new Vector3(0.0f, -0.778f, 0.0f);
        this.portrait.transform.localScale = this.scaleSmall;
        this.nameObject.transform.localPosition = new Vector3(2.16f, -0.769f, 0.0f);
        this.newDot.transform.localPosition = new Vector3(-0.65f, -0.8f, -0.0001f);
      }
      else if ((double) y > (double) this.centreTopY)
      {
        this.portrait.transform.localPosition = new Vector3(0.0f, 0.822f, 0.0f);
        this.portrait.transform.localScale = this.scaleSmall;
        this.nameObject.transform.localPosition = new Vector3(2.16f, 0.831f, 0.0f);
        this.newDot.transform.localPosition = new Vector3(-0.65f, 0.8f, -0.0001f);
      }
      else
      {
        this.portrait.transform.localPosition = new Vector3(0.0f, 0.022f, 0.0f);
        this.portrait.transform.localScale = this.scaleNormal;
        this.nameObject.transform.localPosition = new Vector3(2.16f, 0.031f, 0.0f);
        this.newDot.transform.localPosition = new Vector3(-0.65f, 0.0f, -0.0001f);
        if (this.dotVisible)
        {
          this.shrinkingDot = true;
          this.dotVisible = false;
          this.pd.SetBool(this.playerDataNewDataName, false);
        }
      }
    }
    if (!this.shrinkingDot)
      return;
    this.dotScale -= Time.deltaTime * 3f;
    this.dotTransform.localScale = new Vector3(this.dotScale, this.dotScale, this.dotScale);
    if ((double) this.dotScale > 0.0)
      return;
    this.newDot.GetComponent<SpriteRenderer>().enabled = false;
    this.shrinkingDot = false;
  }

  public string GetNameConvo() => this.nameConvo;

  public string GetDescConvo() => this.descConvo;

  public string GetNotesConvo() => this.notesConvo;

  public string GetPlayerDataBoolName() => this.playerDataBoolName;

  public string GetPlayerDataKillsName() => this.playerDataKillsName;

  public string GetPlayerDataNewDataName() => this.playerDataNewDataName;

  public int GetItemNumber() => this.itemNumber;

  public Sprite GetSprite() => this.sprite;

  public bool GetWarriorGhost() => this.warriorGhost;

  public bool GetGrimm() => this.grimmEntry;
}
