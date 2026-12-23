// Decompiled with JetBrains decompiler
// Type: GameMap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class GameMap : MonoBehaviour
{
  private GameManager gm;
  private PlayerData pd;
  private GameObject hero;
  private InputHandler inputHandler;
  public GameObject compassIcon;
  private float originOffsetX;
  private float originOffsetY;
  private float sceneWidth;
  private float sceneHeight;
  public float doorX;
  public float doorY;
  public string doorScene;
  public string doorMapZone;
  public float doorOriginOffsetX;
  public float doorOriginOffsetY;
  public float doorSceneWidth;
  public float doorSceneHeight;
  public bool inRoom;
  public GameObject areaAncientBasin;
  public GameObject areaCity;
  public GameObject areaCliffs;
  public GameObject areaCrossroads;
  public GameObject areaCrystalPeak;
  public GameObject areaDeepnest;
  public GameObject areaFogCanyon;
  public GameObject areaFungalWastes;
  public GameObject areaGreenpath;
  public GameObject areaKingdomsEdge;
  public GameObject areaQueensGardens;
  public GameObject areaRestingGrounds;
  public GameObject areaDirtmouth;
  public GameObject areaWaterways;
  public GameObject flamePins;
  public GameObject dreamerPins;
  public GameObject shadeMarker;
  public GameObject dreamGateMarker;
  private bool posGate;
  public bool displayNextArea;
  private bool displayingCompass;
  public Vector3 currentScenePos;
  public GameObject currentScene;
  public bool canPan;
  public float panSpeed;
  public float panMinX;
  public float panMaxX;
  public float panMinY;
  public float panMaxY;
  public GameObject panArrowU;
  public GameObject panArrowD;
  public GameObject panArrowL;
  public GameObject panArrowR;
  public GameObject[] mapMarkersBlue;
  public GameObject[] mapMarkersRed;
  public GameObject[] mapMarkersYellow;
  public GameObject[] mapMarkersWhite;

  private void OnEnable() => this.gm = GameManager.instance;

  private void OnDisable()
  {
  }

  private void Start()
  {
    this.gm = GameManager.instance;
    this.pd = PlayerData.instance;
    this.hero = HeroController.instance.gameObject;
    this.inputHandler = this.gm.GetComponent<InputHandler>();
    if (!this.gm.IsGameplayScene())
      return;
    this.GetTilemapDimensions();
  }

  public void LevelReady()
  {
    this.inRoom = false;
    if (!this.gm.IsGameplayScene())
      return;
    this.GetTilemapDimensions();
  }

  private void OnLevelWasLoaded()
  {
    this.inRoom = false;
    if (!this.gm.IsGameplayScene())
      return;
    this.GetTilemapDimensions();
  }

  public void SetCompassPoint()
  {
    this.pd.SetFloatSwappedArgs(this.doorX, "gMap_doorX");
    this.pd.SetFloatSwappedArgs(this.doorY, "gMap_doorY");
    this.pd.SetStringSwappedArgs(this.doorScene, "gMap_doorScene");
    this.pd.SetStringSwappedArgs(this.doorMapZone, "gMap_doorMapZone");
    this.pd.SetFloatSwappedArgs(this.doorOriginOffsetX, "gMap_doorOriginOffsetX");
    this.pd.SetFloatSwappedArgs(this.doorOriginOffsetY, "gMap_doorOriginOffsetY");
    this.pd.SetFloatSwappedArgs(this.doorSceneWidth, "gMap_doorSceneWidth");
    this.pd.SetFloatSwappedArgs(this.doorSceneHeight, "gMap_doorSceneHeight");
  }

  public void GetDoorValues()
  {
    this.doorX = this.pd.GetFloat("gMap_doorX");
    this.doorY = this.pd.GetFloat("gMap_doorY");
    this.doorScene = this.pd.GetString("gMap_doorScene");
    this.doorMapZone = this.pd.GetString("gMap_doorMapZone");
    this.doorOriginOffsetX = this.pd.GetFloat("gMap_doorOriginOffsetX");
    this.doorOriginOffsetY = this.pd.GetFloat("gMap_doorOriginOffsetY");
    this.doorSceneWidth = this.pd.GetFloat("gMap_doorSceneWidth");
    this.doorSceneHeight = this.pd.GetFloat("gMap_doorSceneHeight");
  }

  public void SetupMap(bool pinsOnly = false)
  {
    for (int index1 = 0; index1 < this.transform.childCount; ++index1)
    {
      GameObject gameObject1 = this.transform.GetChild(index1).gameObject;
      for (int index2 = 0; index2 < gameObject1.transform.childCount; ++index2)
      {
        GameObject gameObject2 = gameObject1.transform.GetChild(index2).gameObject;
        if (this.pd.GetVariable<List<string>>("scenesMapped").Contains(gameObject2.transform.name) || this.pd.GetBool("mapAllRooms"))
        {
          if (this.pd.GetBool("hasQuill") && !pinsOnly)
            gameObject2.SetActive(true);
          for (int index3 = 0; index3 < gameObject2.transform.childCount; ++index3)
          {
            GameObject gameObject3 = gameObject2.transform.GetChild(index3).gameObject;
            if (gameObject3.name == "pin_blue_health" && !gameObject3.activeSelf && this.pd.GetVariable<List<string>>("scenesEncounteredCocoon").Contains(gameObject2.transform.name) && this.pd.GetBool("hasPinCocoon"))
              gameObject3.SetActive(true);
            if (gameObject3.name == "pin_dream_tree" && !gameObject3.activeSelf && this.pd.GetVariable<List<string>>("scenesEncounteredDreamPlant").Contains(gameObject2.transform.name) && this.pd.GetBool("hasPinDreamPlant"))
              gameObject3.SetActive(true);
            if (gameObject3.name == "pin_dream_tree" && gameObject3.activeSelf && this.pd.GetVariable<List<string>>("scenesEncounteredDreamPlantC").Contains(gameObject2.transform.name))
              gameObject3.SetActive(false);
          }
        }
      }
    }
  }

  private void GetTilemapDimensions()
  {
    this.originOffsetX = 0.0f;
    this.originOffsetY = 0.0f;
    tk2dTileMap tilemap = this.gm.tilemap;
    this.sceneWidth = (float) tilemap.width;
    this.sceneHeight = (float) tilemap.height;
  }

  public void WorldMap()
  {
    string currentMapZone = this.gm.GetCurrentMapZone();
    this.displayNextArea = false;
    this.shadeMarker.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.SetupMapMarkers();
    this.panMinX = -1.44f;
    this.panMaxX = 4.55f;
    this.panMinY = -8.642f;
    this.panMaxY = -5.58f;
    if (this.pd.GetBool("mapAbyss") || currentMapZone == "ABYSS" && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapAbyss"))
        this.areaAncientBasin.SetActive(true);
      if ((double) this.panMinX > -13.4399995803833)
        this.panMinX = -13.44f;
      if ((double) this.panMaxY < 15.691300392150879)
        this.panMaxY = 15.6913f;
    }
    if (this.pd.GetBool("mapCity") || (currentMapZone == "CITY" || currentMapZone == "KINGS_STATION" || currentMapZone == "SOUL_SOCIETY" || currentMapZone == "LURIENS_TOWER") && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapCity"))
        this.areaCity.SetActive(true);
      if ((double) this.panMinX > -14.260000228881836)
        this.panMinX = -14.26f;
      if ((double) this.panMaxY < 2.2699999809265137)
        this.panMaxY = 2.27f;
    }
    if (this.pd.GetBool("mapCliffs") || currentMapZone == "CLIFFS" && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapCliffs"))
        this.areaCliffs.SetActive(true);
      if ((double) this.panMaxX < 9.0699996948242188)
        this.panMaxX = 9.07f;
      if ((double) this.panMinY > -10.665300369262695)
        this.panMinY = -10.6653f;
    }
    if (this.pd.GetBool("mapCrossroads"))
      this.areaCrossroads.SetActive(true);
    if (this.pd.GetBool("mapMines") || currentMapZone == "MINES" && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapMines"))
        this.areaCrystalPeak.SetActive(true);
      if ((double) this.panMinX > -13.470000267028809)
        this.panMinX = -13.47f;
      if ((double) this.panMinY > -12.585479736328125)
        this.panMinY = -12.58548f;
    }
    if (this.pd.GetBool("mapDeepnest") || (currentMapZone == "DEEPNEST" || currentMapZone == "BEASTS_DEN") && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapDeepnest"))
        this.areaDeepnest.SetActive(true);
      if ((double) this.panMaxX < 17.299999237060547)
        this.panMaxX = 17.3f;
      if ((double) this.panMaxY < 8.2899999618530273)
        this.panMaxY = 8.29f;
    }
    if (this.pd.GetBool("mapFogCanyon") || (currentMapZone == "FOG_CANYON" || currentMapZone == "MONOMON_ARCHIVE") && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapFogCanyon"))
        this.areaFogCanyon.SetActive(true);
      if ((double) this.panMaxX < 7.130000114440918)
        this.panMaxX = 7.13f;
      if ((double) this.panMaxY < -2.4900000095367432)
        this.panMaxY = -2.49f;
    }
    if (this.pd.GetBool("mapFungalWastes") || (currentMapZone == "WASTES" || currentMapZone == "QUEENS_STATION") && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapFungalWastes"))
        this.areaFungalWastes.SetActive(true);
      if ((double) this.panMaxY < 4.1399998664855957)
        this.panMaxY = 4.14f;
    }
    if (this.pd.GetBool("mapGreenpath") || currentMapZone == "GREEN_PATH" && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapGreenpath"))
        this.areaGreenpath.SetActive(true);
      if ((double) this.panMaxX < 17.260000228881836)
        this.panMaxX = 17.26f;
      if ((double) this.panMaxY < -6.21999979019165)
        this.panMaxY = -6.22f;
    }
    if (this.pd.GetBool("mapOutskirts") || (currentMapZone == "OUTSKIRTS" || currentMapZone == "HIVE" || currentMapZone == "COLOSSEUM") && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapOutskirts"))
        this.areaKingdomsEdge.SetActive(true);
      if ((double) this.panMinX > -24.159999847412109)
        this.panMinX = -24.16f;
      if ((double) this.panMaxY < 8.15999984741211)
        this.panMaxY = 8.16f;
    }
    if (this.pd.GetBool("mapRoyalGardens") || currentMapZone == "ROYAL_GARDENS" && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapRoyalGardens"))
        this.areaQueensGardens.SetActive(true);
      if ((double) this.panMaxX < 17.299999237060547)
        this.panMaxX = 17.3f;
      if ((double) this.panMaxY < 1.5299999713897705)
        this.panMaxY = 1.53f;
    }
    if (this.pd.GetBool("mapRestingGrounds") || currentMapZone == "RESTING_GROUNDS" && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapRestingGrounds"))
        this.areaRestingGrounds.SetActive(true);
      if ((double) this.panMinX > -14.590000152587891)
        this.panMinX = -14.59f;
      if ((double) this.panMaxY < -5.7699999809265137)
        this.panMaxY = -5.77f;
    }
    this.areaDirtmouth.SetActive(true);
    if (this.pd.GetBool("mapWaterways") || (currentMapZone == "WATERWAYS" || currentMapZone == "GODSEEKER_WASTE") && this.pd.GetBool("equippedCharm_2"))
    {
      if (this.pd.GetBool("mapWaterways"))
        this.areaWaterways.SetActive(true);
      if ((double) this.panMinX > -11.390000343322754)
        this.panMinX = -11.39f;
      if ((double) this.panMaxY < 7.059999942779541)
        this.panMaxY = 7.06f;
    }
    this.flamePins.SetActive(true);
    this.PositionCompass(false);
  }

  public void QuickMapAncientBasin()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(true);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapCity()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(true);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapCliffs()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(true);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapCrossroads()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(true);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapCrystalPeak()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(true);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapDeepnest()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(true);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapFogCanyon()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(true);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapFungalWastes()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(true);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapGreenpath()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(true);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapKingdomsEdge()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(true);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapQueensGardens()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(true);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapRestingGrounds()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(true);
    this.areaRestingGrounds.SetActive(true);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapDirtmouth()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(true);
    this.areaWaterways.SetActive(false);
    this.PositionCompass(false);
  }

  public void QuickMapWaterways()
  {
    this.shadeMarker.SetActive(true);
    this.flamePins.SetActive(true);
    this.dreamGateMarker.SetActive(true);
    this.dreamerPins.SetActive(true);
    this.displayNextArea = true;
    this.SetupMapMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.areaWaterways.SetActive(true);
    this.areaDirtmouth.SetActive(false);
    this.PositionCompass(false);
  }

  public void CloseQuickMap()
  {
    this.shadeMarker.SetActive(false);
    this.dreamGateMarker.SetActive(false);
    this.dreamerPins.SetActive(false);
    this.DisableMarkers();
    this.areaAncientBasin.SetActive(false);
    this.areaCity.SetActive(false);
    this.areaCliffs.SetActive(false);
    this.areaCrossroads.SetActive(false);
    this.areaCrystalPeak.SetActive(false);
    this.areaDeepnest.SetActive(false);
    this.areaFogCanyon.SetActive(false);
    this.areaFungalWastes.SetActive(false);
    this.areaGreenpath.SetActive(false);
    this.areaKingdomsEdge.SetActive(false);
    this.areaQueensGardens.SetActive(false);
    this.areaRestingGrounds.SetActive(false);
    this.areaDirtmouth.SetActive(false);
    this.flamePins.SetActive(false);
    this.areaWaterways.SetActive(false);
    this.compassIcon.SetActive(false);
    this.displayNextArea = false;
    this.displayingCompass = false;
  }

  public void PositionDreamGateMarker()
  {
    this.posGate = true;
    this.PositionCompass(false);
    this.posGate = false;
  }

  public void PositionCompass(bool posShade)
  {
    GameObject gameObject1 = (GameObject) null;
    string str1 = this.gm.GetCurrentMapZone();
    if (str1 == "DREAM_WORLD" || str1 == "WHITE_PALACE" || str1 == "GODS_GLORY")
    {
      this.compassIcon.SetActive(false);
      this.displayingCompass = false;
    }
    else
    {
      string str2;
      if (!this.inRoom)
      {
        str2 = this.gm.sceneName;
      }
      else
      {
        str1 = this.doorMapZone;
        str2 = this.doorScene;
      }
      switch (str1)
      {
        case "ABYSS":
          gameObject1 = this.areaAncientBasin;
          for (int index = 0; index < this.areaAncientBasin.transform.childCount; ++index)
          {
            GameObject gameObject2 = this.areaAncientBasin.transform.GetChild(index).gameObject;
            if (gameObject2.name == str2)
            {
              this.currentScene = gameObject2;
              break;
            }
          }
          break;
        case "CITY":
        case "KINGS_STATION":
        case "SOUL_SOCIETY":
        case "LURIENS_TOWER":
          gameObject1 = this.areaCity;
          for (int index = 0; index < this.areaCity.transform.childCount; ++index)
          {
            GameObject gameObject3 = this.areaCity.transform.GetChild(index).gameObject;
            if (gameObject3.name == str2)
            {
              this.currentScene = gameObject3;
              break;
            }
          }
          break;
        case "CLIFFS":
          gameObject1 = this.areaCliffs;
          for (int index = 0; index < this.areaCliffs.transform.childCount; ++index)
          {
            GameObject gameObject4 = this.areaCliffs.transform.GetChild(index).gameObject;
            if (gameObject4.name == str2)
            {
              this.currentScene = gameObject4;
              break;
            }
          }
          break;
        case "CROSSROADS":
        case "SHAMAN_TEMPLE":
          gameObject1 = this.areaCrossroads;
          for (int index = 0; index < this.areaCrossroads.transform.childCount; ++index)
          {
            GameObject gameObject5 = this.areaCrossroads.transform.GetChild(index).gameObject;
            if (gameObject5.name == str2)
            {
              this.currentScene = gameObject5;
              break;
            }
          }
          break;
        case "MINES":
          gameObject1 = this.areaCrystalPeak;
          for (int index = 0; index < this.areaCrystalPeak.transform.childCount; ++index)
          {
            GameObject gameObject6 = this.areaCrystalPeak.transform.GetChild(index).gameObject;
            if (gameObject6.name == str2)
            {
              this.currentScene = gameObject6;
              break;
            }
          }
          break;
        case "DEEPNEST":
        case "BEASTS_DEN":
          gameObject1 = this.areaDeepnest;
          for (int index = 0; index < this.areaDeepnest.transform.childCount; ++index)
          {
            GameObject gameObject7 = this.areaDeepnest.transform.GetChild(index).gameObject;
            if (gameObject7.name == str2)
            {
              this.currentScene = gameObject7;
              break;
            }
          }
          break;
        case "FOG_CANYON":
        case "MONOMON_ARCHIVE":
          gameObject1 = this.areaFogCanyon;
          for (int index = 0; index < this.areaFogCanyon.transform.childCount; ++index)
          {
            GameObject gameObject8 = this.areaFogCanyon.transform.GetChild(index).gameObject;
            if (gameObject8.name == str2)
            {
              this.currentScene = gameObject8;
              break;
            }
          }
          break;
        case "WASTES":
        case "QUEENS_STATION":
          gameObject1 = this.areaFungalWastes;
          for (int index = 0; index < this.areaFungalWastes.transform.childCount; ++index)
          {
            GameObject gameObject9 = this.areaFungalWastes.transform.GetChild(index).gameObject;
            if (gameObject9.name == str2)
            {
              this.currentScene = gameObject9;
              break;
            }
          }
          break;
        case "GREEN_PATH":
          gameObject1 = this.areaGreenpath;
          for (int index = 0; index < this.areaGreenpath.transform.childCount; ++index)
          {
            GameObject gameObject10 = this.areaGreenpath.transform.GetChild(index).gameObject;
            if (gameObject10.name == str2)
            {
              this.currentScene = gameObject10;
              break;
            }
          }
          break;
        case "OUTSKIRTS":
        case "HIVE":
        case "COLOSSEUM":
          gameObject1 = this.areaKingdomsEdge;
          for (int index = 0; index < this.areaKingdomsEdge.transform.childCount; ++index)
          {
            GameObject gameObject11 = this.areaKingdomsEdge.transform.GetChild(index).gameObject;
            if (gameObject11.name == str2)
            {
              this.currentScene = gameObject11;
              break;
            }
          }
          break;
        case "ROYAL_GARDENS":
          gameObject1 = this.areaQueensGardens;
          for (int index = 0; index < this.areaQueensGardens.transform.childCount; ++index)
          {
            GameObject gameObject12 = this.areaQueensGardens.transform.GetChild(index).gameObject;
            if (gameObject12.name == str2)
            {
              this.currentScene = gameObject12;
              break;
            }
          }
          break;
        case "RESTING_GROUNDS":
          gameObject1 = this.areaRestingGrounds;
          for (int index = 0; index < this.areaRestingGrounds.transform.childCount; ++index)
          {
            GameObject gameObject13 = this.areaRestingGrounds.transform.GetChild(index).gameObject;
            if (gameObject13.name == str2)
            {
              this.currentScene = gameObject13;
              break;
            }
          }
          break;
        case "TOWN":
        case "KINGS_PASS":
          gameObject1 = this.areaDirtmouth;
          for (int index = 0; index < this.areaDirtmouth.transform.childCount; ++index)
          {
            GameObject gameObject14 = this.areaDirtmouth.transform.GetChild(index).gameObject;
            if (gameObject14.name == str2)
            {
              this.currentScene = gameObject14;
              break;
            }
          }
          break;
        case "WATERWAYS":
        case "GODSEEKER_WASTE":
          gameObject1 = this.areaWaterways;
          for (int index = 0; index < this.areaWaterways.transform.childCount; ++index)
          {
            GameObject gameObject15 = this.areaWaterways.transform.GetChild(index).gameObject;
            if (gameObject15.name == str2)
            {
              this.currentScene = gameObject15;
              break;
            }
          }
          break;
      }
      if ((Object) this.currentScene != (Object) null)
      {
        this.currentScenePos = new Vector3(this.currentScene.transform.localPosition.x + gameObject1.transform.localPosition.x, this.currentScene.transform.localPosition.y + gameObject1.transform.localPosition.y, 0.0f);
        if (!posShade && !this.posGate)
        {
          if (this.pd.GetBool("equippedCharm_2"))
          {
            this.displayingCompass = true;
            this.compassIcon.SetActive(true);
          }
          else
          {
            this.compassIcon.SetActive(false);
            this.displayingCompass = false;
          }
        }
        if (posShade)
        {
          if (!this.inRoom)
          {
            this.shadeMarker.transform.localPosition = new Vector3(this.currentScenePos.x, this.currentScenePos.y, 0.0f);
          }
          else
          {
            double x1 = (double) this.currentScenePos.x;
            Rect rect = this.currentScene.GetComponent<SpriteRenderer>().sprite.rect;
            double num1 = (double) rect.size.x / 100.0 / 2.0;
            double num2 = x1 - num1;
            double num3 = ((double) this.doorX + (double) this.doorOriginOffsetX) / (double) this.doorSceneWidth;
            rect = this.currentScene.GetComponent<SpriteRenderer>().sprite.rect;
            double num4 = (double) rect.size.x / 100.0 * (double) this.transform.localScale.x;
            double num5 = num3 * num4 / (double) this.transform.localScale.x;
            float x2 = (float) (num2 + num5);
            double y1 = (double) this.currentScenePos.y;
            rect = this.currentScene.GetComponent<SpriteRenderer>().sprite.rect;
            double num6 = (double) rect.size.y / 100.0 / 2.0;
            double num7 = y1 - num6;
            double num8 = ((double) this.doorY + (double) this.doorOriginOffsetY) / (double) this.doorSceneHeight;
            rect = this.currentScene.GetComponent<SpriteRenderer>().sprite.rect;
            double num9 = (double) rect.size.y / 100.0 * (double) this.transform.localScale.y;
            double num10 = num8 * num9 / (double) this.transform.localScale.y;
            float y2 = (float) (num7 + num10);
            this.shadeMarker.transform.localPosition = new Vector3(x2, y2, 0.0f);
          }
          this.pd.SetVector3SwappedArgs(new Vector3(this.currentScenePos.x, this.currentScenePos.y, 0.0f), "shadeMapPos");
        }
        if (!this.posGate)
          return;
        this.dreamGateMarker.transform.localPosition = new Vector3(this.currentScenePos.x, this.currentScenePos.y, 0.0f);
        this.pd.SetVector3SwappedArgs(new Vector3(this.currentScenePos.x, this.currentScenePos.y, 0.0f), "dreamgateMapPos");
      }
      else
      {
        Debug.Log((object) "Couldn't find current scene object!");
        if (!posShade)
          return;
        this.pd.SetVector3SwappedArgs(new Vector3(-10000f, -10000f, 0.0f), "shadeMapPos");
        this.shadeMarker.transform.localPosition = this.pd.GetVector3("shadeMapPos");
      }
    }
  }

  private void Update()
  {
    if (this.displayingCompass)
    {
      Vector2 size = (Vector2) this.currentScene.GetComponent<SpriteRenderer>().sprite.bounds.size;
      if (!this.inRoom)
      {
        this.compassIcon.transform.localPosition = new Vector3((float) ((double) this.currentScenePos.x - (double) size.x / 2.0 + ((double) this.hero.transform.position.x + (double) this.originOffsetX) / (double) this.sceneWidth * ((double) size.x * (double) this.transform.localScale.x) / (double) this.transform.localScale.x), (float) ((double) this.currentScenePos.y - (double) size.y / 2.0 + ((double) this.hero.transform.position.y + (double) this.originOffsetY) / (double) this.sceneHeight * ((double) size.y * (double) this.transform.localScale.y) / (double) this.transform.localScale.y), -1f);
      }
      else
      {
        this.compassIcon.transform.localPosition = new Vector3((float) ((double) this.currentScenePos.x - (double) size.x / 2.0 + ((double) this.doorX + (double) this.doorOriginOffsetX) / (double) this.doorSceneWidth * ((double) size.x * (double) this.transform.localScale.x) / (double) this.transform.localScale.x), (float) ((double) this.currentScenePos.y - (double) size.y / 2.0 + ((double) this.doorY + (double) this.doorOriginOffsetY) / (double) this.doorSceneHeight * ((double) size.y * (double) this.transform.localScale.y) / (double) this.transform.localScale.y), -1f);
        this.displayingCompass = false;
      }
      if (!this.compassIcon.activeSelf)
        this.compassIcon.SetActive(true);
    }
    if (!this.canPan)
      return;
    if (this.inputHandler.inputActions.rs_down.IsPressed)
      this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y + this.panSpeed * 2f * Time.deltaTime, this.transform.position.z);
    else if (this.inputHandler.inputActions.down.IsPressed)
      this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y + this.panSpeed * Time.deltaTime, this.transform.position.z);
    if (this.inputHandler.inputActions.rs_up.IsPressed)
      this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y - this.panSpeed * 2f * Time.deltaTime, this.transform.position.z);
    else if (this.inputHandler.inputActions.up.IsPressed)
      this.transform.position = new Vector3(this.transform.position.x, this.transform.position.y - this.panSpeed * Time.deltaTime, this.transform.position.z);
    if (this.inputHandler.inputActions.rs_left.IsPressed)
      this.transform.position = new Vector3(this.transform.position.x + this.panSpeed * 2f * Time.deltaTime, this.transform.position.y, this.transform.position.z);
    else if (this.inputHandler.inputActions.left.IsPressed)
      this.transform.position = new Vector3(this.transform.position.x + this.panSpeed * Time.deltaTime, this.transform.position.y, this.transform.position.z);
    if (this.inputHandler.inputActions.rs_right.IsPressed)
      this.transform.position = new Vector3(this.transform.position.x - this.panSpeed * 2f * Time.deltaTime, this.transform.position.y, this.transform.position.z);
    else if (this.inputHandler.inputActions.right.IsPressed)
      this.transform.position = new Vector3(this.transform.position.x - this.panSpeed * Time.deltaTime, this.transform.position.y, this.transform.position.z);
    this.KeepWithinBounds();
    if ((double) this.transform.position.x == (double) this.panMinX && this.panArrowR.activeSelf)
      this.panArrowR.SetActive(false);
    else if ((double) this.transform.position.x > (double) this.panMinX && !this.panArrowR.activeSelf)
      this.panArrowR.SetActive(true);
    if ((double) this.transform.position.x == (double) this.panMaxX && this.panArrowL.activeSelf)
      this.panArrowL.SetActive(false);
    else if ((double) this.transform.position.x < (double) this.panMaxX && !this.panArrowL.activeSelf)
      this.panArrowL.SetActive(true);
    if ((double) this.transform.position.y == (double) this.panMinY && this.panArrowU.activeSelf)
      this.panArrowU.SetActive(false);
    else if ((double) this.transform.position.y > (double) this.panMinY && !this.panArrowU.activeSelf)
      this.panArrowU.SetActive(true);
    if ((double) this.transform.position.y == (double) this.panMaxY && this.panArrowD.activeSelf)
    {
      this.panArrowD.SetActive(false);
    }
    else
    {
      if ((double) this.transform.position.y >= (double) this.panMaxY || this.panArrowD.activeSelf)
        return;
      this.panArrowD.SetActive(true);
    }
  }

  private void DisableMarkers()
  {
    for (int index = 0; index < this.mapMarkersBlue.Length; ++index)
      this.mapMarkersBlue[index].SetActive(false);
    for (int index = 0; index < this.mapMarkersRed.Length; ++index)
      this.mapMarkersRed[index].SetActive(false);
    for (int index = 0; index < this.mapMarkersYellow.Length; ++index)
      this.mapMarkersYellow[index].SetActive(false);
    for (int index = 0; index < this.mapMarkersWhite.Length; ++index)
      this.mapMarkersWhite[index].SetActive(false);
  }

  public void SetManualTilemap(float offsetX, float offsetY, float width, float height)
  {
    this.originOffsetX = offsetX;
    this.originOffsetY = offsetY;
    this.sceneWidth = width;
    this.sceneHeight = height;
  }

  public void SetDoorValues(float x, float y, string scene, string mapZone)
  {
    this.doorX = x;
    this.doorY = y;
    this.doorScene = scene;
    this.doorMapZone = mapZone;
    this.doorOriginOffsetX = this.originOffsetX;
    this.doorOriginOffsetY = this.originOffsetY;
    this.doorSceneWidth = this.sceneWidth;
    this.doorSceneHeight = this.sceneHeight;
  }

  public void SetCustomCompassPos(
    float x,
    float y,
    string scene,
    string mapZone,
    float offsetX,
    float offsetY,
    float width,
    float height)
  {
    this.inRoom = true;
    this.doorX = x;
    this.doorY = y;
    this.doorScene = scene;
    this.doorMapZone = mapZone;
    this.doorOriginOffsetX = offsetX;
    this.doorOriginOffsetY = offsetY;
    this.doorSceneWidth = width;
    this.doorSceneHeight = height;
  }

  public void SetInRoom(bool room) => this.inRoom = room;

  public void SetCanPan(bool pan) => this.canPan = pan;

  public string GetDoorMapZone() => this.doorMapZone;

  public bool GetInRoom() => this.inRoom;

  public void SetPanArrows(
    GameObject arrowU,
    GameObject arrowD,
    GameObject arrowL,
    GameObject arrowR)
  {
    this.panArrowU = arrowU;
    this.panArrowD = arrowD;
    this.panArrowL = arrowL;
    this.panArrowR = arrowR;
  }

  public void KeepWithinBounds()
  {
    if ((double) this.transform.position.x < (double) this.panMinX)
      this.transform.position = new Vector3(this.panMinX, this.transform.position.y, this.transform.position.z);
    if ((double) this.transform.position.x > (double) this.panMaxX)
      this.transform.position = new Vector3(this.panMaxX, this.transform.position.y, this.transform.position.z);
    if ((double) this.transform.position.y < (double) this.panMinY)
      this.transform.position = new Vector3(this.transform.position.x, this.panMinY, this.transform.position.z);
    if ((double) this.transform.position.y <= (double) this.panMaxY)
      return;
    this.transform.position = new Vector3(this.transform.position.x, this.panMaxY, this.transform.position.z);
  }

  public void StopPan()
  {
    this.canPan = false;
    this.panArrowU.SetActive(false);
    this.panArrowL.SetActive(false);
    this.panArrowR.SetActive(false);
    this.panArrowD.SetActive(false);
  }

  public void StartPan() => this.canPan = true;

  public void SetupMapMarkers()
  {
    this.DisableMarkers();
    for (int index = 0; index < this.pd.GetVariable<List<Vector3>>("placedMarkers_b").Count; ++index)
    {
      this.mapMarkersBlue[index].SetActive(true);
      this.mapMarkersBlue[index].transform.localPosition = this.pd.GetVariable<List<Vector3>>("placedMarkers_b")[index];
    }
    for (int index = 0; index < this.pd.GetVariable<List<Vector3>>("placedMarkers_r").Count; ++index)
    {
      this.mapMarkersRed[index].SetActive(true);
      this.mapMarkersRed[index].transform.localPosition = this.pd.GetVariable<List<Vector3>>("placedMarkers_r")[index];
    }
    for (int index = 0; index < this.pd.GetVariable<List<Vector3>>("placedMarkers_y").Count; ++index)
    {
      this.mapMarkersYellow[index].SetActive(true);
      this.mapMarkersYellow[index].transform.localPosition = this.pd.GetVariable<List<Vector3>>("placedMarkers_y")[index];
    }
    for (int index = 0; index < this.pd.GetVariable<List<Vector3>>("placedMarkers_w").Count; ++index)
    {
      this.mapMarkersWhite[index].SetActive(true);
      this.mapMarkersWhite[index].transform.localPosition = this.pd.GetVariable<List<Vector3>>("placedMarkers_w")[index];
    }
  }
}
