// Decompiled with JetBrains decompiler
// Type: AreaTitleController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class AreaTitleController : MonoBehaviour
{
  private List<AreaTitleController.Area> areaList = new List<AreaTitleController.Area>()
  {
    new AreaTitleController.Area("ABYSS", 13, false, "visitedAbyss"),
    new AreaTitleController.Area("CROSSROADS", 2, false, "visitedCrossroads", (Action<AreaTitleController.Area, AreaTitleController>) ((self, sender) =>
    {
      if (!GameManager.instance.playerData.GetBool("crossroadsInfected"))
        return;
      self.identifier = "CROSSROADS_INF";
      sender.areaEvent = "CROSSROADS_INF";
    })),
    new AreaTitleController.Area("DEEPNEST", 9, false, "visitedDeepnest"),
    new AreaTitleController.Area("DIRTMOUTH", 1, false, "visitedDirtmouth"),
    new AreaTitleController.Area("EGGTEMPLE", 0, true, ""),
    new AreaTitleController.Area("FOG_CANYON", 4, false, "visitedFogCanyon"),
    new AreaTitleController.Area("FUNGUS", 5, false, "visitedFungus"),
    new AreaTitleController.Area("GREENPATH", 3, false, "visitedGreenpath"),
    new AreaTitleController.Area("HIVE", 11, false, "visitedHive", (Action<AreaTitleController.Area, AreaTitleController>) ((self, sender) =>
    {
      sender.doFinish = false;
      if (GameManager.instance.playerData.GetBool("visitedHive"))
        sender.StartCoroutine((IEnumerator) sender.VisitPause(false));
      else
        sender.StartCoroutine((IEnumerator) sender.UnvisitPause(false));
    })),
    new AreaTitleController.Area("KINGSPASS", 0, true, "", (Action<AreaTitleController.Area, AreaTitleController>) ((self, sender) =>
    {
      if (GameManager.instance.playerData.GetBool("visitedCrossroads"))
        return;
      sender.doFinish = false;
      sender.gameObject.SetActive(false);
    })),
    new AreaTitleController.Area("MINES", 8, false, "visitedMines"),
    new AreaTitleController.Area("RESTING_GROUNDS", 12, false, "visitedRestingGrounds"),
    new AreaTitleController.Area("ROYAL_GARDENS", 10, false, "visitedRoyalGardens"),
    new AreaTitleController.Area("RUINS", 6, false, "visitedRuins"),
    new AreaTitleController.Area("SHAMANTEMPLE", 0, true, ""),
    new AreaTitleController.Area("WATERWAYS", 7, false, "visitedWaterways"),
    new AreaTitleController.Area("MANTIS_VILLAGE", 0, true, ""),
    new AreaTitleController.Area("FUNGUS_CORE", 0, true, ""),
    new AreaTitleController.Area("MAGE_TOWER", 0, true, ""),
    new AreaTitleController.Area("FUNGUS_SHAMAN", 0, true, ""),
    new AreaTitleController.Area("QUEENS_STATION", 0, true, ""),
    new AreaTitleController.Area("KINGS_STATION", 0, true, ""),
    new AreaTitleController.Area("BLUE_LAKE", 0, true, ""),
    new AreaTitleController.Area("ACID_LAKE", 0, true, ""),
    new AreaTitleController.Area("OUTSKIRTS", 14, false, "visitedOutskirts"),
    new AreaTitleController.Area("LOVE_TOWER", 0, true, ""),
    new AreaTitleController.Area("SPIDER_VILLAGE", 0, true, ""),
    new AreaTitleController.Area("HEGEMOL_NEST", 0, true, ""),
    new AreaTitleController.Area("WHITE_PALACE", 15, false, "visitedWhitePalace"),
    new AreaTitleController.Area("COLOSSEUM", 0, true, "seenColosseumTitle", (Action<AreaTitleController.Area, AreaTitleController>) ((self, sender) =>
    {
      sender.doFinish = false;
      if (GameManager.instance.playerData.GetBool("seenColosseumTitle"))
        sender.StartCoroutine((IEnumerator) sender.VisitPause());
      else
        sender.StartCoroutine((IEnumerator) sender.UnvisitPause());
    })),
    new AreaTitleController.Area("ABYSS_DEEP", 16 /*0x10*/, false, "visitedAbyssLower"),
    new AreaTitleController.Area("CLIFFS", 17, false, "visitedCliffs"),
    new AreaTitleController.Area("GODHOME", 18, false, "visitedGodhome"),
    new AreaTitleController.Area("GODSEEKER_WASTE", 0, true, "")
  };
  public bool waitForHeroInPosition = true;
  [Header("Values copied from FSM")]
  public string areaEvent = "";
  public bool displayRight;
  public string doorTrigger = "";
  public bool onlyOnRevisit;
  public float unvisitedPause = 2f;
  public float visitedPause = 2f;
  public bool waitForTrigger;
  [Space]
  public GameObject areaTitle;
  private AreaTitleController.Area area;
  private bool played;
  private bool doFinish = true;
  private HeroController hc;
  private HeroController.HeroInPosition heroInPositionResponder;

  private void Start()
  {
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(this.gameObject, "Area Title Controller");
    if ((bool) (UnityEngine.Object) fsmOnGameObject)
    {
      this.areaEvent = FSMUtility.GetString(fsmOnGameObject, "Area Event");
      this.displayRight = FSMUtility.GetBool(fsmOnGameObject, "Display Right");
      this.doorTrigger = FSMUtility.GetString(fsmOnGameObject, "Door Trigger");
      this.onlyOnRevisit = FSMUtility.GetBool(fsmOnGameObject, "Only On Revisit");
      this.unvisitedPause = FSMUtility.GetFloat(fsmOnGameObject, "Unvisited Pause");
      this.visitedPause = FSMUtility.GetFloat(fsmOnGameObject, "Visited Pause");
      this.waitForTrigger = FSMUtility.GetBool(fsmOnGameObject, "Wait for Trigger");
    }
    else
      Debug.LogError((object) $"No FSM attached to {this.gameObject.name} to get data from!");
    if (this.waitForHeroInPosition)
    {
      this.hc = HeroController.instance;
      if (!((UnityEngine.Object) this.hc != (UnityEngine.Object) null))
        return;
      this.heroInPositionResponder = (HeroController.HeroInPosition) (_param1 =>
      {
        this.FindAreaTitle();
        this.DoPlay();
        this.hc.heroInPosition -= this.heroInPositionResponder;
        this.heroInPositionResponder = (HeroController.HeroInPosition) null;
      });
      this.hc.heroInPosition += this.heroInPositionResponder;
    }
    else
    {
      this.FindAreaTitle();
      this.DoPlay();
    }
  }

  private void FindAreaTitle()
  {
    if (!(bool) (UnityEngine.Object) AreaTitle.instance)
      return;
    this.areaTitle = AreaTitle.instance.gameObject;
  }

  private void DoPlay()
  {
    if (this.waitForTrigger)
      return;
    this.Play();
  }

  protected void OnDestroy()
  {
    if (!((UnityEngine.Object) this.hc != (UnityEngine.Object) null) || this.heroInPositionResponder == null)
      return;
    this.hc.heroInPosition -= this.heroInPositionResponder;
    this.hc = (HeroController) null;
    this.heroInPositionResponder = (HeroController.HeroInPosition) null;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.played || !(collision.tag == "Player"))
      return;
    this.Play();
  }

  private void Play()
  {
    if (this.played)
      return;
    this.played = true;
    if (this.doorTrigger == "")
      this.CheckArea();
    else if (HeroController.instance.GetEntryGateName() == this.doorTrigger)
      this.CheckArea();
    else
      this.gameObject.SetActive(false);
  }

  private void CheckArea()
  {
    this.area = this.areaList.FirstOrDefault<AreaTitleController.Area>((Func<AreaTitleController.Area, bool>) (o => o.identifier == this.areaEvent));
    if (this.area != null)
    {
      if (this.area.evaluateDelegate != null)
        this.area.evaluateDelegate(this.area, this);
    }
    else
    {
      Debug.LogWarning((object) $"No area with identifier \"{this.areaEvent}\" found in area list. Creating default SubArea.");
      this.area = new AreaTitleController.Area(this.areaEvent, 0, true, "");
    }
    if (!this.doFinish)
      return;
    this.Finish();
  }

  private void Finish()
  {
    if (this.area.subArea)
    {
      this.StartCoroutine((IEnumerator) this.VisitPause());
    }
    else
    {
      int num = GameManager.instance.playerData.GetInt("currentArea");
      bool flag1 = GameManager.instance.playerData.GetBool(this.area.visitedBool);
      bool flag2 = true;
      if (!flag1 && this.onlyOnRevisit || this.area.areaID == num)
      {
        flag2 = false;
        this.gameObject.SetActive(false);
      }
      else
        GameManager.instance.playerData.SetInt("currentArea", this.area.areaID);
      if (!flag2)
        return;
      this.StartCoroutine(flag1 ? (IEnumerator) this.VisitPause() : (IEnumerator) this.UnvisitPause());
    }
  }

  private IEnumerator VisitPause(bool pause = true)
  {
    if (pause)
      yield return (object) new WaitForSeconds(this.visitedPause);
    GameManager.instance.StoryRecord_travelledToArea(this.area.identifier);
    if ((bool) (UnityEngine.Object) this.areaTitle)
    {
      this.areaTitle.SetActive(true);
      PlayMakerFSM fsm = FSMUtility.GetFSM(this.areaTitle);
      if ((bool) (UnityEngine.Object) fsm)
      {
        FSMUtility.SetBool(fsm, "Visited", true);
        FSMUtility.SetBool(fsm, "NPC Title", false);
        FSMUtility.SetBool(fsm, "Display Right", this.displayRight);
        FSMUtility.SetString(fsm, "Area Event", this.areaEvent);
      }
    }
  }

  private IEnumerator UnvisitPause(bool pause = true)
  {
    if (pause)
      yield return (object) new WaitForSeconds(this.unvisitedPause);
    GameManager.instance.StoryRecord_discoveredArea(this.area.identifier);
    if ((bool) (UnityEngine.Object) this.areaTitle)
    {
      this.areaTitle.SetActive(true);
      PlayMakerFSM fsm = FSMUtility.GetFSM(this.areaTitle);
      if ((bool) (UnityEngine.Object) fsm)
      {
        FSMUtility.SetBool(fsm, "Visited", false);
        FSMUtility.SetBool(fsm, "NPC Title", false);
        FSMUtility.SetString(fsm, "Area Event", this.areaEvent);
        GameManager.instance.playerData.SetBool(this.area.visitedBool, true);
      }
    }
  }

  private class Area
  {
    public string identifier = "AREA";
    public int areaID;
    public bool subArea;
    public string visitedBool = "";
    public Action<AreaTitleController.Area, AreaTitleController> evaluateDelegate;

    public Area(string identifier, int areaID, bool subArea, string visitedBool)
    {
      this.identifier = identifier;
      this.areaID = areaID;
      this.subArea = subArea;
      this.visitedBool = visitedBool;
    }

    public Area(
      string identifier,
      int areaID,
      bool subArea,
      string visitedBool,
      Action<AreaTitleController.Area, AreaTitleController> evaluateDelegate)
    {
      this.identifier = identifier;
      this.areaID = areaID;
      this.subArea = subArea;
      this.visitedBool = visitedBool;
      this.evaluateDelegate = evaluateDelegate;
    }
  }
}
