// Decompiled with JetBrains decompiler
// Type: PlayerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using Modding;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
[Serializable]
public class PlayerData
{
  public string version;
  public bool awardAllAchievements;
  public int profileID;
  public float playTime;
  public float completionPercent;
  public bool openingCreditsPlayed;
  public int permadeathMode;
  public int health;
  public int maxHealth;
  public int maxHealthBase;
  public int healthBlue;
  public int joniHealthBlue;
  public bool damagedBlue;
  public int heartPieces;
  public bool heartPieceCollected;
  public int maxHealthCap;
  public bool heartPieceMax;
  public int prevHealth;
  public int blockerHits;
  public bool firstGeo;
  public int geo;
  public int maxMP;
  public int MPCharge;
  public int MPReserve;
  public int MPReserveMax;
  public bool soulLimited;
  public int vesselFragments;
  public bool vesselFragmentCollected;
  public int MPReserveCap;
  public bool vesselFragmentMax;
  public int focusMP_amount;
  public bool atBench;
  public string respawnScene;
  public MapZone mapZone;
  public string respawnMarkerName;
  public int respawnType;
  public bool respawnFacingRight;
  [NonSerialized]
  public Vector3 hazardRespawnLocation;
  public bool hazardRespawnFacingRight;
  public string shadeScene;
  public string shadeMapZone;
  public float shadePositionX;
  public float shadePositionY;
  public int shadeHealth;
  public int shadeMP;
  public int shadeFireballLevel;
  public int shadeQuakeLevel;
  public int shadeScreamLevel;
  public int shadeSpecialType;
  public Vector3 shadeMapPos;
  public Vector3 dreamgateMapPos;
  public int geoPool;
  public int nailDamage;
  public int nailRange;
  public int beamDamage;
  public bool canDash;
  public bool canBackDash;
  public bool canWallJump;
  public bool canSuperDash;
  public bool canShadowDash;
  public bool hasSpell;
  public int fireballLevel;
  public int quakeLevel;
  public int screamLevel;
  public bool hasNailArt;
  public bool hasCyclone;
  public bool hasDashSlash;
  public bool hasUpwardSlash;
  public bool hasAllNailArts;
  public bool hasDreamNail;
  public bool hasDreamGate;
  public bool dreamNailUpgraded;
  public int dreamOrbs;
  public int dreamOrbsSpent;
  public string dreamGateScene;
  public float dreamGateX;
  public float dreamGateY;
  public bool hasDash;
  public bool hasWalljump;
  public bool hasSuperDash;
  public bool hasShadowDash;
  public bool hasAcidArmour;
  public bool hasDoubleJump;
  public bool hasLantern;
  public bool hasTramPass;
  public bool hasQuill;
  public bool hasCityKey;
  public bool hasSlykey;
  public bool gaveSlykey;
  public bool hasWhiteKey;
  public bool usedWhiteKey;
  public bool hasMenderKey;
  public bool hasWaterwaysKey;
  public bool hasSpaKey;
  public bool hasLoveKey;
  public bool hasKingsBrand;
  public bool hasXunFlower;
  public int ghostCoins;
  public int ore;
  public bool foundGhostCoin;
  public int trinket1;
  public bool foundTrinket1;
  public int trinket2;
  public bool foundTrinket2;
  public int trinket3;
  public bool foundTrinket3;
  public int trinket4;
  public bool foundTrinket4;
  public bool noTrinket1;
  public bool noTrinket2;
  public bool noTrinket3;
  public bool noTrinket4;
  public int soldTrinket1;
  public int soldTrinket2;
  public int soldTrinket3;
  public int soldTrinket4;
  public int simpleKeys;
  public int rancidEggs;
  public bool notchShroomOgres;
  public bool notchFogCanyon;
  public bool gotLurkerKey;
  public float gMap_doorX;
  public float gMap_doorY;
  public string gMap_doorScene;
  public string gMap_doorMapZone;
  public float gMap_doorOriginOffsetX;
  public float gMap_doorOriginOffsetY;
  public float gMap_doorSceneWidth;
  public float gMap_doorSceneHeight;
  public int guardiansDefeated;
  public bool lurienDefeated;
  public bool hegemolDefeated;
  public bool monomonDefeated;
  public bool maskBrokenLurien;
  public bool maskBrokenHegemol;
  public bool maskBrokenMonomon;
  public int maskToBreak;
  public int elderbug;
  public bool metElderbug;
  public bool elderbugReintro;
  public int elderbugHistory;
  public bool elderbugHistory1;
  public bool elderbugHistory2;
  public bool elderbugHistory3;
  public bool elderbugSpeechSly;
  public bool elderbugSpeechStation;
  public bool elderbugSpeechEggTemple;
  public bool elderbugSpeechMapShop;
  public bool elderbugSpeechBretta;
  public bool elderbugSpeechJiji;
  public bool elderbugSpeechMinesLift;
  public bool elderbugSpeechKingsPass;
  public bool elderbugSpeechInfectedCrossroads;
  public bool elderbugSpeechFinalBossDoor;
  public bool elderbugRequestedFlower;
  public bool elderbugGaveFlower;
  public bool elderbugFirstCall;
  public bool metQuirrel;
  public int quirrelEggTemple;
  public int quirrelSlugShrine;
  public int quirrelRuins;
  public int quirrelMines;
  public bool quirrelLeftStation;
  public bool quirrelLeftEggTemple;
  public bool quirrelCityEncountered;
  public bool quirrelCityLeft;
  public bool quirrelMinesEncountered;
  public bool quirrelMinesLeft;
  public bool quirrelMantisEncountered;
  public bool enteredMantisLordArea;
  public bool visitedDeepnestSpa;
  public bool quirrelSpaReady;
  public bool quirrelSpaEncountered;
  public bool quirrelArchiveEncountered;
  public bool quirrelEpilogueCompleted;
  public bool metRelicDealer;
  public bool metRelicDealerShop;
  public bool marmOutside;
  public bool marmOutsideConvo;
  public bool marmConvo1;
  public bool marmConvo2;
  public bool marmConvo3;
  public bool marmConvoNailsmith;
  public int cornifer;
  public bool metCornifer;
  public bool corniferIntroduced;
  public bool corniferAtHome;
  public bool corn_crossroadsEncountered;
  public bool corn_crossroadsLeft;
  public bool corn_greenpathEncountered;
  public bool corn_greenpathLeft;
  public bool corn_fogCanyonEncountered;
  public bool corn_fogCanyonLeft;
  public bool corn_fungalWastesEncountered;
  public bool corn_fungalWastesLeft;
  public bool corn_cityEncountered;
  public bool corn_cityLeft;
  public bool corn_waterwaysEncountered;
  public bool corn_waterwaysLeft;
  public bool corn_minesEncountered;
  public bool corn_minesLeft;
  public bool corn_cliffsEncountered;
  public bool corn_cliffsLeft;
  public bool corn_deepnestEncountered;
  public bool corn_deepnestLeft;
  public bool corn_deepnestMet1;
  public bool corn_deepnestMet2;
  public bool corn_outskirtsEncountered;
  public bool corn_outskirtsLeft;
  public bool corn_royalGardensEncountered;
  public bool corn_royalGardensLeft;
  public bool corn_abyssEncountered;
  public bool corn_abyssLeft;
  public bool metIselda;
  public bool iseldaCorniferHomeConvo;
  public bool iseldaConvo1;
  public bool brettaRescued;
  public int brettaPosition;
  public int brettaState;
  public bool brettaSeenBench;
  public bool brettaSeenBed;
  public bool brettaSeenBenchDiary;
  public bool brettaSeenBedDiary;
  public bool brettaLeftTown;
  public bool slyRescued;
  public bool slyBeta;
  public bool metSlyShop;
  public bool gotSlyCharm;
  public bool slyShellFrag1;
  public bool slyShellFrag2;
  public bool slyShellFrag3;
  public bool slyShellFrag4;
  public bool slyVesselFrag1;
  public bool slyVesselFrag2;
  public bool slyVesselFrag3;
  public bool slyVesselFrag4;
  public bool slyNotch1;
  public bool slyNotch2;
  public bool slySimpleKey;
  public bool slyRancidEgg;
  public bool slyConvoNailArt;
  public bool slyConvoMapper;
  public bool slyConvoNailHoned;
  public bool jijiDoorUnlocked;
  public bool jijiMet;
  public bool jijiShadeOffered;
  public bool jijiShadeCharmConvo;
  public bool metJinn;
  public bool jinnConvo1;
  public bool jinnConvo2;
  public bool jinnConvo3;
  public bool jinnConvoKingBrand;
  public bool jinnConvoShadeCharm;
  public int jinnEggsSold;
  public int zote;
  public bool zoteRescuedBuzzer;
  public bool zoteDead;
  public int zoteDeathPos;
  public bool zoteSpokenCity;
  public bool zoteLeftCity;
  public bool zoteTrappedDeepnest;
  public bool zoteRescuedDeepnest;
  public bool zoteDefeated;
  public bool zoteSpokenColosseum;
  public int zotePrecept;
  public int zoteTownConvo;
  public int shaman;
  public bool shamanScreamConvo;
  public bool shamanQuakeConvo;
  public bool shamanFireball2Convo;
  public bool shamanScream2Convo;
  public bool shamanQuake2Convo;
  public bool metMiner;
  public int miner;
  public int minerEarly;
  public int hornetGreenpath;
  public int hornetFung;
  public bool hornet_f19;
  public bool hornetFountainEncounter;
  public bool hornetCityBridge_ready;
  public bool hornetCityBridge_completed;
  public bool hornetAbyssEncounter;
  public bool hornetDenEncounter;
  public bool metMoth;
  public bool ignoredMoth;
  public bool gladeDoorOpened;
  public bool mothDeparted;
  public bool completedRGDreamPlant;
  public bool dreamReward1;
  public bool dreamReward2;
  public bool dreamReward3;
  public bool dreamReward4;
  public bool dreamReward5;
  public bool dreamReward5b;
  public bool dreamReward6;
  public bool dreamReward7;
  public bool dreamReward8;
  public bool dreamReward9;
  public bool dreamMothConvo1;
  public bool bankerAccountPurchased;
  public bool metBanker;
  public int bankerBalance;
  public bool bankerDeclined;
  public bool bankerTheftCheck;
  public int bankerTheft;
  public bool bankerSpaMet;
  public bool metGiraffe;
  public bool metCharmSlug;
  public bool salubraNotch1;
  public bool salubraNotch2;
  public bool salubraNotch3;
  public bool salubraNotch4;
  public bool salubraBlessing;
  public bool salubraConvoCombo;
  public bool salubraConvoOvercharm;
  public bool salubraConvoTruth;
  public bool cultistTransformed;
  public bool metNailsmith;
  public int nailSmithUpgrades;
  public bool honedNail;
  public bool nailsmithCliff;
  public bool nailsmithKilled;
  public bool nailsmithSpared;
  public bool nailsmithKillSpeech;
  public bool nailsmithSheo;
  public bool nailsmithConvoArt;
  public bool metNailmasterMato;
  public bool metNailmasterSheo;
  public bool metNailmasterOro;
  public bool matoConvoSheo;
  public bool matoConvoOro;
  public bool matoConvoSly;
  public bool sheoConvoMato;
  public bool sheoConvoOro;
  public bool sheoConvoSly;
  public bool sheoConvoNailsmith;
  public bool oroConvoSheo;
  public bool oroConvoMato;
  public bool oroConvoSly;
  public bool hunterRoared;
  public bool metHunter;
  public bool hunterRewardOffered;
  public bool huntersMarkOffered;
  public bool hasHuntersMark;
  public bool metLegEater;
  public bool paidLegEater;
  public bool refusedLegEater;
  public bool legEaterConvo1;
  public bool legEaterConvo2;
  public bool legEaterConvo3;
  public bool legEaterBrokenConvo;
  public bool legEaterDungConvo;
  public bool legEaterInfectedCrossroadConvo;
  public bool legEaterBoughtConvo;
  public bool legEaterGoldConvo;
  public bool legEaterLeft;
  public bool tukMet;
  public int tukEggPrice;
  public bool tukDungEgg;
  public bool metEmilitia;
  public bool emilitiaKingsBrandConvo;
  public bool metCloth;
  public bool clothEnteredTramRoom;
  public bool savedCloth;
  public bool clothEncounteredQueensGarden;
  public bool clothKilled;
  public bool clothInTown;
  public bool clothLeftTown;
  public bool clothGhostSpoken;
  public bool bigCatHitTail;
  public bool bigCatHitTailConvo;
  public bool bigCatMeet;
  public bool bigCatTalk1;
  public bool bigCatTalk2;
  public bool bigCatTalk3;
  public bool bigCatKingsBrandConvo;
  public bool bigCatShadeConvo;
  public bool tisoEncounteredTown;
  public bool tisoEncounteredBench;
  public bool tisoEncounteredLake;
  public bool tisoEncounteredColosseum;
  public bool tisoDead;
  public bool tisoShieldConvo;
  public int mossCultist;
  public bool maskmakerMet;
  public bool maskmakerConvo1;
  public bool maskmakerConvo2;
  public bool maskmakerUnmasked1;
  public bool maskmakerUnmasked2;
  public bool maskmakerShadowDash;
  public bool maskmakerKingsBrand;
  public bool dungDefenderConvo1;
  public bool dungDefenderConvo2;
  public bool dungDefenderConvo3;
  public bool dungDefenderCharmConvo;
  public bool dungDefenderIsmaConvo;
  public bool dungDefenderAwoken;
  public bool dungDefenderLeft;
  public bool dungDefenderAwakeConvo;
  public bool midwifeMet;
  public bool midwifeConvo1;
  public bool midwifeConvo2;
  public bool metQueen;
  public bool queenTalk1;
  public bool queenTalk2;
  public bool queenDung1;
  public bool queenDung2;
  public bool queenHornet;
  public bool queenTalkExtra;
  public bool gotQueenFragment;
  public bool queenConvo_grimm1;
  public bool queenConvo_grimm2;
  public bool gotKingFragment;
  public bool metXun;
  public bool xunFailedConvo1;
  public bool xunFailedConvo2;
  public bool xunFlowerBroken;
  public int xunFlowerBrokeTimes;
  public bool xunFlowerGiven;
  public bool xunRewardGiven;
  public int menderState;
  public bool menderSignBroken;
  public bool allBelieverTabletsDestroyed;
  public int mrMushroomState;
  public bool openedMapperShop;
  public bool openedSlyShop;
  public bool metStag;
  public bool travelling;
  public int stagPosition;
  public int stationsOpened;
  public bool stagConvoTram;
  public bool stagConvoTiso;
  public bool stagRemember1;
  public bool stagRemember2;
  public bool stagRemember3;
  public bool stagEggInspected;
  public bool stagHopeConvo;
  public string nextScene;
  public bool littleFoolMet;
  public bool ranAway;
  public bool seenColosseumTitle;
  public bool colosseumBronzeOpened;
  public bool colosseumBronzeCompleted;
  public bool colosseumSilverOpened;
  public bool colosseumSilverCompleted;
  public bool colosseumGoldOpened;
  public bool colosseumGoldCompleted;
  public bool openedTown;
  public bool openedTownBuilding;
  public bool openedCrossroads;
  public bool openedGreenpath;
  public bool openedRuins1;
  public bool openedRuins2;
  public bool openedFungalWastes;
  public bool openedRoyalGardens;
  public bool openedRestingGrounds;
  public bool openedDeepnest;
  public bool openedStagNest;
  public bool openedHiddenStation;
  public string dreamReturnScene;
  public int charmSlots;
  public int charmSlotsFilled;
  public bool hasCharm;
  public List<int> equippedCharms;
  public bool charmBenchMsg;
  public int charmsOwned;
  public bool canOvercharm;
  public bool overcharmed;
  public bool gotCharm_1;
  public bool equippedCharm_1;
  public int charmCost_1;
  public bool newCharm_1;
  public bool gotCharm_2;
  public bool equippedCharm_2;
  public int charmCost_2;
  public bool newCharm_2;
  public bool gotCharm_3;
  public bool equippedCharm_3;
  public int charmCost_3;
  public bool newCharm_3;
  public bool gotCharm_4;
  public bool equippedCharm_4;
  public int charmCost_4;
  public bool newCharm_4;
  public bool gotCharm_5;
  public bool equippedCharm_5;
  public int charmCost_5;
  public bool newCharm_5;
  public bool gotCharm_6;
  public bool equippedCharm_6;
  public int charmCost_6;
  public bool newCharm_6;
  public bool gotCharm_7;
  public bool equippedCharm_7;
  public int charmCost_7;
  public bool newCharm_7;
  public bool gotCharm_8;
  public bool equippedCharm_8;
  public int charmCost_8;
  public bool newCharm_8;
  public bool gotCharm_9;
  public bool equippedCharm_9;
  public int charmCost_9;
  public bool newCharm_9;
  public bool gotCharm_10;
  public bool equippedCharm_10;
  public int charmCost_10;
  public bool newCharm_10;
  public bool gotCharm_11;
  public bool equippedCharm_11;
  public int charmCost_11;
  public bool newCharm_11;
  public bool gotCharm_12;
  public bool equippedCharm_12;
  public int charmCost_12;
  public bool newCharm_12;
  public bool gotCharm_13;
  public bool equippedCharm_13;
  public int charmCost_13;
  public bool newCharm_13;
  public bool gotCharm_14;
  public bool equippedCharm_14;
  public int charmCost_14;
  public bool newCharm_14;
  public bool gotCharm_15;
  public bool equippedCharm_15;
  public int charmCost_15;
  public bool newCharm_15;
  public bool gotCharm_16;
  public bool equippedCharm_16;
  public int charmCost_16;
  public bool newCharm_16;
  public bool gotCharm_17;
  public bool equippedCharm_17;
  public int charmCost_17;
  public bool newCharm_17;
  public bool gotCharm_18;
  public bool equippedCharm_18;
  public int charmCost_18;
  public bool newCharm_18;
  public bool gotCharm_19;
  public bool equippedCharm_19;
  public int charmCost_19;
  public bool newCharm_19;
  public bool gotCharm_20;
  public bool equippedCharm_20;
  public int charmCost_20;
  public bool newCharm_20;
  public bool gotCharm_21;
  public bool equippedCharm_21;
  public int charmCost_21;
  public bool newCharm_21;
  public bool gotCharm_22;
  public bool equippedCharm_22;
  public int charmCost_22;
  public bool newCharm_22;
  public bool gotCharm_23;
  public bool equippedCharm_23;
  public bool brokenCharm_23;
  public int charmCost_23;
  public bool newCharm_23;
  public bool gotCharm_24;
  public bool equippedCharm_24;
  public bool brokenCharm_24;
  public int charmCost_24;
  public bool newCharm_24;
  public bool gotCharm_25;
  public bool equippedCharm_25;
  public bool brokenCharm_25;
  public int charmCost_25;
  public bool newCharm_25;
  public bool gotCharm_26;
  public bool equippedCharm_26;
  public int charmCost_26;
  public bool newCharm_26;
  public bool gotCharm_27;
  public bool equippedCharm_27;
  public int charmCost_27;
  public bool newCharm_27;
  public bool gotCharm_28;
  public bool equippedCharm_28;
  public int charmCost_28;
  public bool newCharm_28;
  public bool gotCharm_29;
  public bool equippedCharm_29;
  public int charmCost_29;
  public bool newCharm_29;
  public bool gotCharm_30;
  public bool equippedCharm_30;
  public int charmCost_30;
  public bool newCharm_30;
  public bool gotCharm_31;
  public bool equippedCharm_31;
  public int charmCost_31;
  public bool newCharm_31;
  public bool gotCharm_32;
  public bool equippedCharm_32;
  public int charmCost_32;
  public bool newCharm_32;
  public bool gotCharm_33;
  public bool equippedCharm_33;
  public int charmCost_33;
  public bool newCharm_33;
  public bool gotCharm_34;
  public bool equippedCharm_34;
  public int charmCost_34;
  public bool newCharm_34;
  public bool gotCharm_35;
  public bool equippedCharm_35;
  public int charmCost_35;
  public bool newCharm_35;
  public bool gotCharm_36;
  public bool equippedCharm_36;
  public int charmCost_36;
  public bool newCharm_36;
  public bool gotCharm_37;
  public bool equippedCharm_37;
  public int charmCost_37;
  public bool newCharm_37;
  public bool gotCharm_38;
  public bool equippedCharm_38;
  public int charmCost_38;
  public bool newCharm_38;
  public bool gotCharm_39;
  public bool equippedCharm_39;
  public int charmCost_39;
  public bool newCharm_39;
  public bool gotCharm_40;
  public bool equippedCharm_40;
  public int charmCost_40;
  public bool newCharm_40;
  public bool fragileHealth_unbreakable;
  public bool fragileGreed_unbreakable;
  public bool fragileStrength_unbreakable;
  public int royalCharmState;
  public bool hasJournal;
  public int lastJournalItem;
  public bool killedDummy;
  public int killsDummy;
  public bool newDataDummy;
  public bool seenJournalMsg;
  public bool seenHunterMsg;
  public bool fillJournal;
  public int journalEntriesCompleted;
  public int journalNotesCompleted;
  public int journalEntriesTotal;
  public bool killedCrawler;
  public int killsCrawler;
  public bool newDataCrawler;
  public bool killedBuzzer;
  public int killsBuzzer;
  public bool newDataBuzzer;
  public bool killedBouncer;
  public int killsBouncer;
  public bool newDataBouncer;
  public bool killedClimber;
  public int killsClimber;
  public bool newDataClimber;
  public bool killedHopper;
  public int killsHopper;
  public bool newDataHopper;
  public bool killedWorm;
  public int killsWorm;
  public bool newDataWorm;
  public bool killedSpitter;
  public int killsSpitter;
  public bool newDataSpitter;
  public bool killedHatcher;
  public int killsHatcher;
  public bool newDataHatcher;
  public bool killedHatchling;
  public int killsHatchling;
  public bool newDataHatchling;
  public bool killedZombieRunner;
  public int killsZombieRunner;
  public bool newDataZombieRunner;
  public bool killedZombieHornhead;
  public int killsZombieHornhead;
  public bool newDataZombieHornhead;
  public bool killedZombieLeaper;
  public int killsZombieLeaper;
  public bool newDataZombieLeaper;
  public bool killedZombieBarger;
  public int killsZombieBarger;
  public bool newDataZombieBarger;
  public bool killedZombieShield;
  public int killsZombieShield;
  public bool newDataZombieShield;
  public bool killedZombieGuard;
  public int killsZombieGuard;
  public bool newDataZombieGuard;
  public bool killedBigBuzzer;
  public int killsBigBuzzer;
  public bool newDataBigBuzzer;
  public bool killedBigFly;
  public int killsBigFly;
  public bool newDataBigFly;
  public bool killedMawlek;
  public int killsMawlek;
  public bool newDataMawlek;
  public bool killedFalseKnight;
  public int killsFalseKnight;
  public bool newDataFalseKnight;
  public bool killedRoller;
  public int killsRoller;
  public bool newDataRoller;
  public bool killedBlocker;
  public int killsBlocker;
  public bool newDataBlocker;
  public bool killedPrayerSlug;
  public int killsPrayerSlug;
  public bool newDataPrayerSlug;
  public bool killedMenderBug;
  public int killsMenderBug;
  public bool newDataMenderBug;
  public bool killedMossmanRunner;
  public int killsMossmanRunner;
  public bool newDataMossmanRunner;
  public bool killedMossmanShaker;
  public int killsMossmanShaker;
  public bool newDataMossmanShaker;
  public bool killedMosquito;
  public int killsMosquito;
  public bool newDataMosquito;
  public bool killedBlobFlyer;
  public int killsBlobFlyer;
  public bool newDataBlobFlyer;
  public bool killedFungifiedZombie;
  public int killsFungifiedZombie;
  public bool newDataFungifiedZombie;
  public bool killedPlantShooter;
  public int killsPlantShooter;
  public bool newDataPlantShooter;
  public bool killedMossCharger;
  public int killsMossCharger;
  public bool newDataMossCharger;
  public bool killedMegaMossCharger;
  public int killsMegaMossCharger;
  public bool newDataMegaMossCharger;
  public bool killedSnapperTrap;
  public int killsSnapperTrap;
  public bool newDataSnapperTrap;
  public bool killedMossKnight;
  public int killsMossKnight;
  public bool newDataMossKnight;
  public bool killedGrassHopper;
  public int killsGrassHopper;
  public bool newDataGrassHopper;
  public bool killedAcidFlyer;
  public int killsAcidFlyer;
  public bool newDataAcidFlyer;
  public bool killedAcidWalker;
  public int killsAcidWalker;
  public bool newDataAcidWalker;
  public bool killedMossFlyer;
  public int killsMossFlyer;
  public bool newDataMossFlyer;
  public bool killedMossKnightFat;
  public int killsMossKnightFat;
  public bool newDataMossKnightFat;
  public bool killedMossWalker;
  public int killsMossWalker;
  public bool newDataMossWalker;
  public bool killedInfectedKnight;
  public int killsInfectedKnight;
  public bool newDataInfectedKnight;
  public bool killedLazyFlyer;
  public int killsLazyFlyer;
  public bool newDataLazyFlyer;
  public bool killedZapBug;
  public int killsZapBug;
  public bool newDataZapBug;
  public bool killedJellyfish;
  public int killsJellyfish;
  public bool newDataJellyfish;
  public bool killedJellyCrawler;
  public int killsJellyCrawler;
  public bool newDataJellyCrawler;
  public bool killedMegaJellyfish;
  public int killsMegaJellyfish;
  public bool newDataMegaJellyfish;
  public bool killedFungoonBaby;
  public int killsFungoonBaby;
  public bool newDataFungoonBaby;
  public bool killedMushroomTurret;
  public int killsMushroomTurret;
  public bool newDataMushroomTurret;
  public bool killedMantis;
  public int killsMantis;
  public bool newDataMantis;
  public bool killedMushroomRoller;
  public int killsMushroomRoller;
  public bool newDataMushroomRoller;
  public bool killedMushroomBrawler;
  public int killsMushroomBrawler;
  public bool newDataMushroomBrawler;
  public bool killedMushroomBaby;
  public int killsMushroomBaby;
  public bool newDataMushroomBaby;
  public bool killedMantisFlyerChild;
  public int killsMantisFlyerChild;
  public bool newDataMantisFlyerChild;
  public bool killedFungusFlyer;
  public int killsFungusFlyer;
  public bool newDataFungusFlyer;
  public bool killedFungCrawler;
  public int killsFungCrawler;
  public bool newDataFungCrawler;
  public bool killedMantisLord;
  public int killsMantisLord;
  public bool newDataMantisLord;
  public bool killedBlackKnight;
  public int killsBlackKnight;
  public bool newDataBlackKnight;
  public bool killedElectricMage;
  public int killsElectricMage;
  public bool newDataElectricMage;
  public bool killedMage;
  public int killsMage;
  public bool newDataMage;
  public bool killedMageKnight;
  public int killsMageKnight;
  public bool newDataMageKnight;
  public bool killedRoyalDandy;
  public int killsRoyalDandy;
  public bool newDataRoyalDandy;
  public bool killedRoyalCoward;
  public int killsRoyalCoward;
  public bool newDataRoyalCoward;
  public bool killedRoyalPlumper;
  public int killsRoyalPlumper;
  public bool newDataRoyalPlumper;
  public bool killedFlyingSentrySword;
  public int killsFlyingSentrySword;
  public bool newDataFlyingSentrySword;
  public bool killedFlyingSentryJavelin;
  public int killsFlyingSentryJavelin;
  public bool newDataFlyingSentryJavelin;
  public bool killedSentry;
  public int killsSentry;
  public bool newDataSentry;
  public bool killedSentryFat;
  public int killsSentryFat;
  public bool newDataSentryFat;
  public bool killedMageBlob;
  public int killsMageBlob;
  public bool newDataMageBlob;
  public bool killedGreatShieldZombie;
  public int killsGreatShieldZombie;
  public bool newDataGreatShieldZombie;
  public bool killedJarCollector;
  public int killsJarCollector;
  public bool newDataJarCollector;
  public bool killedMageBalloon;
  public int killsMageBalloon;
  public bool newDataMageBalloon;
  public bool killedMageLord;
  public int killsMageLord;
  public bool newDataMageLord;
  public bool killedGorgeousHusk;
  public int killsGorgeousHusk;
  public bool newDataGorgeousHusk;
  public bool killedFlipHopper;
  public int killsFlipHopper;
  public bool newDataFlipHopper;
  public bool killedFlukeman;
  public int killsFlukeman;
  public bool newDataFlukeman;
  public bool killedInflater;
  public int killsInflater;
  public bool newDataInflater;
  public bool killedFlukefly;
  public int killsFlukefly;
  public bool newDataFlukefly;
  public bool killedFlukeMother;
  public int killsFlukeMother;
  public bool newDataFlukeMother;
  public bool killedDungDefender;
  public int killsDungDefender;
  public bool newDataDungDefender;
  public bool killedCrystalCrawler;
  public int killsCrystalCrawler;
  public bool newDataCrystalCrawler;
  public bool killedCrystalFlyer;
  public int killsCrystalFlyer;
  public bool newDataCrystalFlyer;
  public bool killedLaserBug;
  public int killsLaserBug;
  public bool newDataLaserBug;
  public bool killedBeamMiner;
  public int killsBeamMiner;
  public bool newDataBeamMiner;
  public bool killedZombieMiner;
  public int killsZombieMiner;
  public bool newDataZombieMiner;
  public bool killedMegaBeamMiner;
  public int killsMegaBeamMiner;
  public bool newDataMegaBeamMiner;
  public bool killedMinesCrawler;
  public int killsMinesCrawler;
  public bool newDataMinesCrawler;
  public bool killedAngryBuzzer;
  public int killsAngryBuzzer;
  public bool newDataAngryBuzzer;
  public bool killedBurstingBouncer;
  public int killsBurstingBouncer;
  public bool newDataBurstingBouncer;
  public bool killedBurstingZombie;
  public int killsBurstingZombie;
  public bool newDataBurstingZombie;
  public bool killedSpittingZombie;
  public int killsSpittingZombie;
  public bool newDataSpittingZombie;
  public bool killedBabyCentipede;
  public int killsBabyCentipede;
  public bool newDataBabyCentipede;
  public bool killedBigCentipede;
  public int killsBigCentipede;
  public bool newDataBigCentipede;
  public bool killedCentipedeHatcher;
  public int killsCentipedeHatcher;
  public bool newDataCentipedeHatcher;
  public bool killedLesserMawlek;
  public int killsLesserMawlek;
  public bool newDataLesserMawlek;
  public bool killedSlashSpider;
  public int killsSlashSpider;
  public bool newDataSlashSpider;
  public bool killedSpiderCorpse;
  public int killsSpiderCorpse;
  public bool newDataSpiderCorpse;
  public bool killedShootSpider;
  public int killsShootSpider;
  public bool newDataShootSpider;
  public bool killedMiniSpider;
  public int killsMiniSpider;
  public bool newDataMiniSpider;
  public bool killedSpiderFlyer;
  public int killsSpiderFlyer;
  public bool newDataSpiderFlyer;
  public bool killedMimicSpider;
  public int killsMimicSpider;
  public bool newDataMimicSpider;
  public bool killedBeeHatchling;
  public int killsBeeHatchling;
  public bool newDataBeeHatchling;
  public bool killedBeeStinger;
  public int killsBeeStinger;
  public bool newDataBeeStinger;
  public bool killedBigBee;
  public int killsBigBee;
  public bool newDataBigBee;
  public bool killedHiveKnight;
  public int killsHiveKnight;
  public bool newDataHiveKnight;
  public bool killedBlowFly;
  public int killsBlowFly;
  public bool newDataBlowFly;
  public bool killedCeilingDropper;
  public int killsCeilingDropper;
  public bool newDataCeilingDropper;
  public bool killedGiantHopper;
  public int killsGiantHopper;
  public bool newDataGiantHopper;
  public bool killedGrubMimic;
  public int killsGrubMimic;
  public bool newDataGrubMimic;
  public bool killedMawlekTurret;
  public int killsMawlekTurret;
  public bool newDataMawlekTurret;
  public bool killedOrangeScuttler;
  public int killsOrangeScuttler;
  public bool newDataOrangeScuttler;
  public bool killedHealthScuttler;
  public int killsHealthScuttler;
  public bool newDataHealthScuttler;
  public bool killedPigeon;
  public int killsPigeon;
  public bool newDataPigeon;
  public bool killedZombieHive;
  public int killsZombieHive;
  public bool newDataZombieHive;
  public bool killedDreamGuard;
  public int killsDreamGuard;
  public bool newDataDreamGuard;
  public bool killedHornet;
  public int killsHornet;
  public bool newDataHornet;
  public bool killedAbyssCrawler;
  public int killsAbyssCrawler;
  public bool newDataAbyssCrawler;
  public bool killedSuperSpitter;
  public int killsSuperSpitter;
  public bool newDataSuperSpitter;
  public bool killedSibling;
  public int killsSibling;
  public bool newDataSibling;
  public bool killedPalaceFly;
  public int killsPalaceFly;
  public bool newDataPalaceFly;
  public bool killedEggSac;
  public int killsEggSac;
  public bool newDataEggSac;
  public bool killedMummy;
  public int killsMummy;
  public bool newDataMummy;
  public bool killedOrangeBalloon;
  public int killsOrangeBalloon;
  public bool newDataOrangeBalloon;
  public bool killedAbyssTendril;
  public int killsAbyssTendril;
  public bool newDataAbyssTendril;
  public bool killedHeavyMantis;
  public int killsHeavyMantis;
  public bool newDataHeavyMantis;
  public bool killedTraitorLord;
  public int killsTraitorLord;
  public bool newDataTraitorLord;
  public bool killedMantisHeavyFlyer;
  public int killsMantisHeavyFlyer;
  public bool newDataMantisHeavyFlyer;
  public bool killedGardenZombie;
  public int killsGardenZombie;
  public bool newDataGardenZombie;
  public bool killedRoyalGuard;
  public int killsRoyalGuard;
  public bool newDataRoyalGuard;
  public bool killedWhiteRoyal;
  public int killsWhiteRoyal;
  public bool newDataWhiteRoyal;
  public bool openedPalaceGrounds;
  public bool killedOblobble;
  public int killsOblobble;
  public bool newDataOblobble;
  public bool killedZote;
  public int killsZote;
  public bool newDataZote;
  public bool killedBlobble;
  public int killsBlobble;
  public bool newDataBlobble;
  public bool killedColMosquito;
  public int killsColMosquito;
  public bool newDataColMosquito;
  public bool killedColRoller;
  public int killsColRoller;
  public bool newDataColRoller;
  public bool killedColFlyingSentry;
  public int killsColFlyingSentry;
  public bool newDataColFlyingSentry;
  public bool killedColMiner;
  public int killsColMiner;
  public bool newDataColMiner;
  public bool killedColShield;
  public int killsColShield;
  public bool newDataColShield;
  public bool killedColWorm;
  public int killsColWorm;
  public bool newDataColWorm;
  public bool killedColHopper;
  public int killsColHopper;
  public bool newDataColHopper;
  public bool killedLobsterLancer;
  public int killsLobsterLancer;
  public bool newDataLobsterLancer;
  public bool killedGhostAladar;
  public int killsGhostAladar;
  public bool newDataGhostAladar;
  public bool killedGhostXero;
  public int killsGhostXero;
  public bool newDataGhostXero;
  public bool killedGhostHu;
  public int killsGhostHu;
  public bool newDataGhostHu;
  public bool killedGhostMarmu;
  public int killsGhostMarmu;
  public bool newDataGhostMarmu;
  public bool killedGhostNoEyes;
  public int killsGhostNoEyes;
  public bool newDataGhostNoEyes;
  public bool killedGhostMarkoth;
  public int killsGhostMarkoth;
  public bool newDataGhostMarkoth;
  public bool killedGhostGalien;
  public int killsGhostGalien;
  public bool newDataGhostGalien;
  public bool killedWhiteDefender;
  public int killsWhiteDefender;
  public bool newDataWhiteDefender;
  public bool killedGreyPrince;
  public int killsGreyPrince;
  public bool newDataGreyPrince;
  public bool killedZotelingBalloon;
  public int killsZotelingBalloon;
  public bool newDataZotelingBalloon;
  public bool killedZotelingHopper;
  public int killsZotelingHopper;
  public bool newDataZotelingHopper;
  public bool killedZotelingBuzzer;
  public int killsZotelingBuzzer;
  public bool newDataZotelingBuzzer;
  public bool killedHollowKnight;
  public int killsHollowKnight;
  public bool newDataHollowKnight;
  public bool killedFinalBoss;
  public int killsFinalBoss;
  public bool newDataFinalBoss;
  public bool killedHunterMark;
  public int killsHunterMark;
  public bool newDataHunterMark;
  public bool killedFlameBearerSmall;
  public int killsFlameBearerSmall;
  public bool newDataFlameBearerSmall;
  public bool killedFlameBearerMed;
  public int killsFlameBearerMed;
  public bool newDataFlameBearerMed;
  public bool killedFlameBearerLarge;
  public int killsFlameBearerLarge;
  public bool newDataFlameBearerLarge;
  public bool killedGrimm;
  public int killsGrimm;
  public bool newDataGrimm;
  public bool killedNightmareGrimm;
  public int killsNightmareGrimm;
  public bool newDataNightmareGrimm;
  public bool killedBindingSeal;
  public int killsBindingSeal;
  public bool newDataBindingSeal;
  public bool killedFatFluke;
  public int killsFatFluke;
  public bool newDataFatFluke;
  public bool killedPaleLurker;
  public int killsPaleLurker;
  public bool newDataPaleLurker;
  public bool killedNailBros;
  public int killsNailBros;
  public bool newDataNailBros;
  public bool killedPaintmaster;
  public int killsPaintmaster;
  public bool newDataPaintmaster;
  public bool killedNailsage;
  public int killsNailsage;
  public bool newDataNailsage;
  public bool killedHollowKnightPrime;
  public int killsHollowKnightPrime;
  public bool newDataHollowKnightPrime;
  public bool killedGodseekerMask;
  public int killsGodseekerMask;
  public bool newDataGodseekerMask;
  public bool killedVoidIdol_1;
  public int killsVoidIdol_1;
  public bool newDataVoidIdol_1;
  public bool killedVoidIdol_2;
  public int killsVoidIdol_2;
  public bool newDataVoidIdol_2;
  public bool killedVoidIdol_3;
  public int killsVoidIdol_3;
  public bool newDataVoidIdol_3;
  public int grubsCollected;
  public int grubRewards;
  public bool finalGrubRewardCollected;
  public bool fatGrubKing;
  public bool falseKnightDefeated;
  public bool falseKnightDreamDefeated;
  public bool falseKnightOrbsCollected;
  public bool mawlekDefeated;
  public bool giantBuzzerDefeated;
  public bool giantFlyDefeated;
  public bool blocker1Defeated;
  public bool blocker2Defeated;
  public bool hornet1Defeated;
  public bool collectorDefeated;
  public bool hornetOutskirtsDefeated;
  public bool mageLordDreamDefeated;
  public bool mageLordOrbsCollected;
  public bool infectedKnightDreamDefeated;
  public bool infectedKnightOrbsCollected;
  public bool whiteDefenderDefeated;
  public bool whiteDefenderOrbsCollected;
  public int whiteDefenderDefeats;
  public int greyPrinceDefeats;
  public bool greyPrinceDefeated;
  public bool greyPrinceOrbsCollected;
  public int aladarSlugDefeated;
  public int xeroDefeated;
  public int elderHuDefeated;
  public int mumCaterpillarDefeated;
  public int noEyesDefeated;
  public int markothDefeated;
  public int galienDefeated;
  public bool XERO_encountered;
  public bool ALADAR_encountered;
  public bool HU_encountered;
  public bool MUMCAT_encountered;
  public bool NOEYES_encountered;
  public bool MARKOTH_encountered;
  public bool GALIEN_encountered;
  public bool xeroPinned;
  public bool aladarPinned;
  public bool huPinned;
  public bool mumCaterpillarPinned;
  public bool noEyesPinned;
  public bool markothPinned;
  public bool galienPinned;
  public int currentInvPane;
  public bool showGeoUI;
  public bool showHealthUI;
  public bool promptFocus;
  public bool seenFocusTablet;
  public bool seenDreamNailPrompt;
  public bool isFirstGame;
  public bool enteredTutorialFirstTime;
  public bool isInvincible;
  public bool infiniteAirJump;
  public bool invinciTest;
  public int currentArea;
  public bool visitedDirtmouth;
  public bool visitedCrossroads;
  public bool visitedGreenpath;
  public bool visitedFungus;
  public bool visitedHive;
  public bool visitedCrossroadsInfected;
  public bool visitedRuins;
  public bool visitedMines;
  public bool visitedRoyalGardens;
  public bool visitedFogCanyon;
  public bool visitedDeepnest;
  public bool visitedRestingGrounds;
  public bool visitedWaterways;
  public bool visitedAbyss;
  public bool visitedOutskirts;
  public bool visitedWhitePalace;
  public bool visitedCliffs;
  public bool visitedAbyssLower;
  public bool visitedGodhome;
  public bool visitedMines10;
  public List<string> scenesVisited;
  public List<string> scenesMapped;
  public List<string> scenesEncounteredBench;
  public List<string> scenesGrubRescued;
  public List<string> scenesFlameCollected;
  public List<string> scenesEncounteredCocoon;
  public List<string> scenesEncounteredDreamPlant;
  public List<string> scenesEncounteredDreamPlantC;
  public bool hasMap;
  public bool mapAllRooms;
  public bool atMapPrompt;
  public bool mapDirtmouth;
  public bool mapCrossroads;
  public bool mapGreenpath;
  public bool mapFogCanyon;
  public bool mapRoyalGardens;
  public bool mapFungalWastes;
  public bool mapCity;
  public bool mapWaterways;
  public bool mapMines;
  public bool mapDeepnest;
  public bool mapCliffs;
  public bool mapOutskirts;
  public bool mapRestingGrounds;
  public bool mapAbyss;
  private Dictionary<string, PlayerData.MapBools> mapZoneBools;
  public bool hasPin;
  public bool hasPinBench;
  public bool hasPinCocoon;
  public bool hasPinDreamPlant;
  public bool hasPinGuardian;
  public bool hasPinBlackEgg;
  public bool hasPinShop;
  public bool hasPinSpa;
  public bool hasPinStag;
  public bool hasPinTram;
  public bool hasPinGhost;
  public bool hasPinGrub;
  public bool hasMarker;
  public bool hasMarker_r;
  public bool hasMarker_b;
  public bool hasMarker_y;
  public bool hasMarker_w;
  public int spareMarkers_r;
  public int spareMarkers_b;
  public int spareMarkers_y;
  public int spareMarkers_w;
  public List<Vector3> placedMarkers_r;
  public List<Vector3> placedMarkers_b;
  public List<Vector3> placedMarkers_y;
  public List<Vector3> placedMarkers_w;
  public int environmentType;
  public int environmentTypeDefault;
  public int previousDarkness;
  public bool openedTramLower;
  public bool openedTramRestingGrounds;
  public int tramLowerPosition;
  public int tramRestingGroundsPosition;
  public bool mineLiftOpened;
  public bool menderDoorOpened;
  public bool vesselFragStagNest;
  public bool shamanPillar;
  public bool crossroadsMawlekWall;
  public bool eggTempleVisited;
  public bool crossroadsInfected;
  public bool falseKnightFirstPlop;
  public bool falseKnightWallRepaired;
  public bool falseKnightWallBroken;
  public bool falseKnightGhostDeparted;
  public bool spaBugsEncountered;
  public bool hornheadVinePlat;
  public bool infectedKnightEncountered;
  public bool megaMossChargerEncountered;
  public bool megaMossChargerDefeated;
  public bool dreamerScene1;
  public bool slugEncounterComplete;
  public bool defeatedDoubleBlockers;
  public bool oneWayArchive;
  public bool defeatedMegaJelly;
  public bool summonedMonomon;
  public bool sawWoundedQuirrel;
  public bool encounteredMegaJelly;
  public bool defeatedMantisLords;
  public bool encounteredGatekeeper;
  public bool deepnestWall;
  public bool queensStationNonDisplay;
  public bool cityBridge1;
  public bool cityBridge2;
  public bool cityLift1;
  public bool cityLift1_isUp;
  public bool liftArrival;
  public bool openedMageDoor;
  public bool openedMageDoor_v2;
  public bool brokenMageWindow;
  public bool brokenMageWindowGlass;
  public bool mageLordEncountered;
  public bool mageLordEncountered_2;
  public bool mageLordDefeated;
  public bool ruins1_5_tripleDoor;
  public bool openedCityGate;
  public bool cityGateClosed;
  public bool bathHouseOpened;
  public bool bathHouseWall;
  public bool cityLift2;
  public bool cityLift2_isUp;
  public bool city2_sewerDoor;
  public bool openedLoveDoor;
  public bool watcherChandelier;
  public bool completedQuakeArea;
  public bool kingsStationNonDisplay;
  public bool tollBenchCity;
  public bool waterwaysGate;
  public bool defeatedDungDefender;
  public bool dungDefenderEncounterReady;
  public bool flukeMotherEncountered;
  public bool flukeMotherDefeated;
  public bool openedWaterwaysManhole;
  public bool waterwaysAcidDrained;
  public bool dungDefenderWallBroken;
  public bool dungDefenderSleeping;
  public bool defeatedMegaBeamMiner;
  public bool defeatedMegaBeamMiner2;
  public bool brokeMinersWall;
  public bool encounteredMimicSpider;
  public bool steppedBeyondBridge;
  public bool deepnestBridgeCollapsed;
  public bool spiderCapture;
  public bool deepnest26b_switch;
  public bool openedRestingGrounds02;
  public bool restingGroundsCryptWall;
  public bool dreamNailConvo;
  public int gladeGhostsKilled;
  public bool openedGardensStagStation;
  public bool extendedGramophone;
  public bool tollBenchQueensGardens;
  public bool blizzardEnded;
  public bool encounteredHornet;
  public bool savedByHornet;
  public bool outskirtsWall;
  public bool abyssGateOpened;
  public bool abyssLighthouse;
  public bool blueVineDoor;
  public bool gotShadeCharm;
  public bool tollBenchAbyss;
  public int fountainGeo;
  public bool fountainVesselSummoned;
  public bool openedBlackEggPath;
  public bool enteredDreamWorld;
  public bool duskKnightDefeated;
  public bool whitePalaceOrb_1;
  public bool whitePalaceOrb_2;
  public bool whitePalaceOrb_3;
  public bool whitePalace05_lever;
  public bool whitePalaceMidWarp;
  public bool whitePalaceSecretRoomVisited;
  public bool tramOpenedDeepnest;
  public bool tramOpenedCrossroads;
  public bool openedBlackEggDoor;
  public bool unchainedHollowKnight;
  public int flamesCollected;
  public int flamesRequired;
  public bool nightmareLanternAppeared;
  public bool nightmareLanternLit;
  public bool troupeInTown;
  public bool divineInTown;
  public int grimmChildLevel;
  public bool elderbugConvoGrimm;
  public bool slyConvoGrimm;
  public bool iseldaConvoGrimm;
  public bool midwifeWeaverlingConvo;
  public bool metGrimm;
  public bool foughtGrimm;
  public bool metBrum;
  public bool defeatedNightmareGrimm;
  public bool grimmchildAwoken;
  public bool gotBrummsFlame;
  public bool brummBrokeBrazier;
  public bool destroyedNightmareLantern;
  public bool gotGrimmNotch;
  public bool nymmInTown;
  public bool nymmSpoken;
  public bool nymmCharmConvo;
  public bool nymmFinalConvo;
  public bool elderbugNymmConvo;
  public bool slyNymmConvo;
  public bool iseldaNymmConvo;
  public bool nymmMissedEggOpen;
  public bool elderbugTroupeLeftConvo;
  public bool elderbugBrettaLeft;
  public bool jijiGrimmConvo;
  public bool metDivine;
  public bool divineFinalConvo;
  public bool gaveFragileHeart;
  public bool gaveFragileGreed;
  public bool gaveFragileStrength;
  public int divineEatenConvos;
  public bool pooedFragileHeart;
  public bool pooedFragileGreed;
  public bool pooedFragileStrength;
  public float completionPercentage;
  public bool disablePause;
  public bool backerCredits;
  public bool unlockedCompletionRate;
  public int mapKeyPref;
  public List<string> playerStory;
  public string playerStoryOutput;
  public bool betaEnd;
  public bool newDatTraitorLord;
  public string bossReturnEntryGate;
  public BossSequenceDoor.Completion bossDoorStateTier1;
  public BossSequenceDoor.Completion bossDoorStateTier2;
  public BossSequenceDoor.Completion bossDoorStateTier3;
  public BossSequenceDoor.Completion bossDoorStateTier4;
  public BossSequenceDoor.Completion bossDoorStateTier5;
  public int bossStatueTargetLevel;
  public string currentBossStatueCompletionKey;
  public BossStatue.Completion statueStateGruzMother;
  public BossStatue.Completion statueStateVengefly;
  public BossStatue.Completion statueStateBroodingMawlek;
  public BossStatue.Completion statueStateFalseKnight;
  public BossStatue.Completion statueStateFailedChampion;
  public BossStatue.Completion statueStateHornet1;
  public BossStatue.Completion statueStateHornet2;
  public BossStatue.Completion statueStateMegaMossCharger;
  public BossStatue.Completion statueStateMantisLords;
  public BossStatue.Completion statueStateOblobbles;
  public BossStatue.Completion statueStateGreyPrince;
  public BossStatue.Completion statueStateBrokenVessel;
  public BossStatue.Completion statueStateLostKin;
  public BossStatue.Completion statueStateNosk;
  public BossStatue.Completion statueStateFlukemarm;
  public BossStatue.Completion statueStateCollector;
  public BossStatue.Completion statueStateWatcherKnights;
  public BossStatue.Completion statueStateSoulMaster;
  public BossStatue.Completion statueStateSoulTyrant;
  public BossStatue.Completion statueStateGodTamer;
  public BossStatue.Completion statueStateCrystalGuardian1;
  public BossStatue.Completion statueStateCrystalGuardian2;
  public BossStatue.Completion statueStateUumuu;
  public BossStatue.Completion statueStateDungDefender;
  public BossStatue.Completion statueStateWhiteDefender;
  public BossStatue.Completion statueStateHiveKnight;
  public BossStatue.Completion statueStateTraitorLord;
  public BossStatue.Completion statueStateGrimm;
  public BossStatue.Completion statueStateNightmareGrimm;
  public BossStatue.Completion statueStateHollowKnight;
  public BossStatue.Completion statueStateElderHu;
  public BossStatue.Completion statueStateGalien;
  public BossStatue.Completion statueStateMarkoth;
  public BossStatue.Completion statueStateMarmu;
  public BossStatue.Completion statueStateNoEyes;
  public BossStatue.Completion statueStateXero;
  public BossStatue.Completion statueStateGorb;
  public BossStatue.Completion statueStateRadiance;
  public BossStatue.Completion statueStateSly;
  public BossStatue.Completion statueStateNailmasters;
  public BossStatue.Completion statueStateMageKnight;
  public BossStatue.Completion statueStatePaintmaster;
  public BossStatue.Completion statueStateZote;
  public BossStatue.Completion statueStateNoskHornet;
  public BossStatue.Completion statueStateMantisLordsExtra;
  public bool godseekerUnlocked;
  public BossSequenceController.BossSequenceData currentBossSequence;
  public bool bossRushMode;
  public bool bossDoorCageUnlocked;
  public bool blueRoomDoorUnlocked;
  public bool blueRoomActivated;
  public bool finalBossDoorUnlocked;
  public bool hasGodfinder;
  public bool unlockedNewBossStatue;
  public bool scaredFlukeHermitEncountered;
  public bool scaredFlukeHermitReturned;
  public bool enteredGGAtrium;
  public bool extraFlowerAppear;
  public bool givenGodseekerFlower;
  public bool givenOroFlower;
  public bool givenWhiteLadyFlower;
  public bool givenEmilitiaFlower;
  public List<string> unlockedBossScenes;
  public bool queuedGodfinderIcon;
  public bool godseekerSpokenAwake;
  public bool nailsmithCorpseAppeared;
  public int godseekerWaterwaysSeenState;
  public bool godseekerWaterwaysSpoken1;
  public bool godseekerWaterwaysSpoken2;
  public bool godseekerWaterwaysSpoken3;
  public int bossDoorEntranceTextSeen;
  public bool seenDoor4Finale;
  public bool zoteStatueWallBroken;
  public bool seenGGWastes;
  public bool ordealAchieved;
  private static PlayerData _instance;

  private Dictionary<string, PlayerData.MapBools> InitMapBools()
  {
    return new Dictionary<string, PlayerData.MapBools>()
    {
      {
        "Town",
        PlayerData.MapBools.MapDirtmouth
      },
      {
        "Tutorial_01",
        PlayerData.MapBools.MapDirtmouth
      },
      {
        "Abyss_03",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_04",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_05",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_06_Core",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_06_Core_b",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_08",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_09",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_10",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_12",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_16",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_17",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_18",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_18_b",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_19",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_20",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_21",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Abyss_22",
        PlayerData.MapBools.MapAbyss
      },
      {
        "Crossroads_49b",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_01",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_02",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_03",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_04",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_05",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_05b",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_05c",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_06",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_09",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_17",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_18",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_18_b",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_23",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_24",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_25",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_27",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_28",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_29",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_30",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_31",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_31b",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_31_top",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_31_top_2",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins1_32",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_01",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_01_b",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_03",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_03b",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_04",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_05",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_06",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_07",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_07_left",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_07_right",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_08",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_09",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_10_b",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_11",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_11_b",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins2_Watcher_Room",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins_Bathhouse",
        PlayerData.MapBools.MapCity
      },
      {
        "Ruins_Elevator",
        PlayerData.MapBools.MapCity
      },
      {
        "Cliffs_01",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Cliffs_01_b",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Cliffs_02",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Cliffs_02_b",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Cliffs_04",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Cliffs_05",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Cliffs_06",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Cliffs_06_b",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Fungus1_28",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Fungus1_28_b",
        PlayerData.MapBools.MapCliffs
      },
      {
        "Crossroads_01",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_02",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_03",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_04",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_05",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_06",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_07",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_08",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_09",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_10",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_11_alt",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_12",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_13",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_14",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_15",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_16",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_18",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_19",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_21",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_22",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_25",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_27",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_30",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_31",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_33",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_35",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_36",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_37",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_38",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_39",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_40",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_42",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_43",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_45",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_46",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_47",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_48",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_49",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Crossroads_52",
        PlayerData.MapBools.MapCrossroads
      },
      {
        "Mines_01",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_02",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_03",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_04",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_05",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_06",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_07",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_10",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_11",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_13",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_16",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_17",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_18",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_19",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_20",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_20_b",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_23",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_24",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_25",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_28",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_28_b",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_29",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_30",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_31",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_32",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_34",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_36",
        PlayerData.MapBools.MapMines
      },
      {
        "Mines_37",
        PlayerData.MapBools.MapMines
      },
      {
        "Abyss_03_b",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_01b",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_02",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_03",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_09",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_10",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_14",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_16",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_17",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_26",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_26b",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_30",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_30_b",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_31",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_32",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_33",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_34",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_35",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_36",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_37",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_38",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_39",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_40",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_41",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_41_b",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_42",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_44",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Deepnest_44_b",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Fungus2_25",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Room_Mask_maker",
        PlayerData.MapBools.MapDeepnest
      },
      {
        "Fungus3_01",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_02",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_03",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_24",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_25",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_25b",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_26",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_27",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_28",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_30",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_35",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_44",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Fungus3_47",
        PlayerData.MapBools.MapFogCanyon
      },
      {
        "Deepnest_01",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_01",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_02",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_03",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_04",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_05",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_06",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_07",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_08",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_09",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_10",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_11",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_12",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_13",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_14",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_14_b",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_14_c",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_15",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_17",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_18",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_19",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_20",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_21",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_23",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_26",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_28",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_29",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_30",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_31",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_32",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_29_b",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_33",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus2_34",
        PlayerData.MapBools.MapFungalWastes
      },
      {
        "Fungus1_01",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_01b",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_02",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_03",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_04",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_05",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_06",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_07",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_08",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_09",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_09_b",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_10",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_11",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_12",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_13",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_14",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_14_b",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_15",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_16_alt",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_17",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_19",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_20_v02",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_21",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_22",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_25",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_26",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_29",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_30",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_31",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_32",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_34",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_37",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Fungus1_Slug",
        PlayerData.MapBools.MapGreenpath
      },
      {
        "Abyss_03_c",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_01",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_02",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_02b",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_03",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_04",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_06",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_07",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_08",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_09",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_09_b",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_10",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_11",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_12",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_13",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_14",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_15",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_16",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_18",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_Hornet",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_East_Hornet_b",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Hive_01",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Hive_02",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Hive_03",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Hive_03_b",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Hive_03_c",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Hive_04",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Hive_04_b",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Hive_05",
        PlayerData.MapBools.MapOutskirts
      },
      {
        "Deepnest_43",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Deepnest_43_b",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus1_23",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus1_24",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_04",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_05",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_08",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_10",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_11",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_13",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_21",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_22",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_22_b",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_23",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_23_b",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_34",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_39",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_40",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_48",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_48_bot",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_48_left",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_48_top",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_49",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Fungus3_50",
        PlayerData.MapBools.MapRoyalGardens
      },
      {
        "Crossroads_46b",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "Crossroads_50",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_02",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_04",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_05",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_06",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_08",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_09",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_10_b",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_10_c",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_10_d",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_12",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_17",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "Ruins2_10",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "RestingGrounds_10",
        PlayerData.MapBools.MapRestingGrounds
      },
      {
        "Abyss_01",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Abyss_02",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_01",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_02",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_02b",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_03",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_04",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_04_part_b",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_04b",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_05",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_06",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_07",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_08",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_09",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_12",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_13",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_14",
        PlayerData.MapBools.MapWaterways
      },
      {
        "Waterways_15",
        PlayerData.MapBools.MapWaterways
      }
    };
  }

  private bool HasMapForScene(string sceneName)
  {
    if (this.GetVariable<Dictionary<string, PlayerData.MapBools>>("mapZoneBools") == null)
      this.SetVariableSwappedArgs<Dictionary<string, PlayerData.MapBools>>(this.InitMapBools(), "mapZoneBools");
    if (!this.GetVariable<Dictionary<string, PlayerData.MapBools>>("mapZoneBools").ContainsKey(sceneName))
      return true;
    switch (this.GetVariable<Dictionary<string, PlayerData.MapBools>>("mapZoneBools")[sceneName])
    {
      case PlayerData.MapBools.MapDirtmouth:
        return this.GetBool("mapDirtmouth");
      case PlayerData.MapBools.MapCrossroads:
        return this.GetBool("mapCrossroads");
      case PlayerData.MapBools.MapGreenpath:
        return this.GetBool("mapGreenpath");
      case PlayerData.MapBools.MapFogCanyon:
        return this.GetBool("mapFogCanyon");
      case PlayerData.MapBools.MapRoyalGardens:
        return this.GetBool("mapRoyalGardens");
      case PlayerData.MapBools.MapFungalWastes:
        return this.GetBool("mapFungalWastes");
      case PlayerData.MapBools.MapCity:
        return this.GetBool("mapCity");
      case PlayerData.MapBools.MapWaterways:
        return this.GetBool("mapWaterways");
      case PlayerData.MapBools.MapMines:
        return this.GetBool("mapMines");
      case PlayerData.MapBools.MapDeepnest:
        return this.GetBool("mapDeepnest");
      case PlayerData.MapBools.MapCliffs:
        return this.GetBool("mapCliffs");
      case PlayerData.MapBools.MapOutskirts:
        return this.GetBool("mapOutskirts");
      case PlayerData.MapBools.MapRestingGrounds:
        return this.GetBool("mapRestingGrounds");
      case PlayerData.MapBools.MapAbyss:
        return this.GetBool("mapAbyss");
      default:
        return false;
    }
  }

  public int CurrentMaxHealth
  {
    get
    {
      return BossSequenceController.BoundShell ? Mathf.Min(this.GetInt("maxHealth"), BossSequenceController.BoundMaxHealth) : this.GetInt("maxHealth");
    }
  }

  public static PlayerData instance
  {
    get
    {
      if (PlayerData._instance == null)
        PlayerData._instance = new PlayerData();
      return PlayerData._instance;
    }
    set => PlayerData._instance = value;
  }

  protected PlayerData() => this.SetupNewPlayerData();

  public void PrintStory()
  {
    Debug.Log((object) "combining player story");
    this.SetStringSwappedArgs(string.Join(",", this.GetVariable<List<string>>("playerStory").ToArray()), "playerStoryOutput");
  }

  public void Reset() => this.SetupNewPlayerData();

  public bool UpdateGameMap()
  {
    bool flag = false;
    if (this.GetBool("hasQuill"))
    {
      foreach (string sceneName in this.GetVariable<List<string>>("scenesVisited"))
      {
        if (!this.GetVariable<List<string>>("scenesMapped").Contains(sceneName) && this.HasMapForScene(sceneName))
        {
          this.GetVariable<List<string>>("scenesMapped").Add(sceneName);
          flag = true;
        }
      }
    }
    return flag;
  }

  public void CheckAllMaps()
  {
    if (!this.GetBool("mapCrossroads") || !this.GetBool("mapGreenpath") || !this.GetBool("mapFogCanyon") || !this.GetBool("mapRoyalGardens") || !this.GetBool("mapFungalWastes") || !this.GetBool("mapCity") || !this.GetBool("mapWaterways") || !this.GetBool("mapMines") || !this.GetBool("mapDeepnest") || !this.GetBool("mapCliffs") || !this.GetBool("mapOutskirts") || !this.GetBool("mapRestingGrounds") || !this.GetBool("mapAbyss"))
      return;
    this.SetBoolSwappedArgs(true, "corniferAtHome");
  }

  public void SetBool(string boolName, bool value) => ModHooks.SetPlayerBool(boolName, value, this);

  public void SetInt(string intName, int value) => ModHooks.SetPlayerInt(intName, value, this);

  public void IncrementInt(string intName)
  {
    if (ReflectionHelper.GetFieldInfo(typeof (PlayerData), intName) != (FieldInfo) null)
      ModHooks.SetPlayerInt(intName, this.GetIntInternal(intName) + 1, this);
    else
      Debug.Log((object) $"PlayerData: Could not find field named {intName}, check variable name exists and FSM variable string is correct.");
  }

  public void IntAdd(string intName, int amount)
  {
    if (ReflectionHelper.GetFieldInfo(typeof (PlayerData), intName) != (FieldInfo) null)
      ModHooks.SetPlayerInt(intName, this.GetIntInternal(intName) + amount, this);
    else
      Debug.Log((object) $"PlayerData: Could not find field named {intName}, check variable name exists and FSM variable string is correct.");
  }

  public void SetFloat(string floatName, float value)
  {
    ModHooks.SetPlayerFloat(floatName, value, this);
  }

  public void DecrementInt(string intName)
  {
    if (!(ReflectionHelper.GetFieldInfo(typeof (PlayerData), intName) != (FieldInfo) null))
      return;
    ModHooks.SetPlayerInt(intName, this.GetIntInternal(intName) - 1, this);
  }

  public bool GetBool(string boolName) => ModHooks.GetPlayerBool(boolName, this);

  public int GetInt(string intName) => ModHooks.GetPlayerInt(intName, this);

  public float GetFloat(string floatName) => ModHooks.GetPlayerFloat(floatName, this);

  public string GetString(string stringName) => ModHooks.GetPlayerString(stringName, this);

  public void SetString(string stringName, string value)
  {
    ModHooks.SetPlayerString(stringName, value, this);
  }

  public void SetVector3(string vectorName, Vector3 value)
  {
    ModHooks.SetPlayerVector3(vectorName, value, this);
  }

  public Vector3 GetVector3(string vectorName) => ModHooks.GetPlayerVector3(vectorName, this);

  public void SetVariable<T>(string fieldName, T value)
  {
    ModHooks.SetPlayerVariable<T>(fieldName, value, this);
  }

  public T GetVariable<T>(string fieldName) => ModHooks.GetPlayerVariable<T>(fieldName, this);

  public void AddHealth(int amount)
  {
    amount = ModHooks.BeforeAddHealth(amount);
    this.orig_AddHealth(amount);
  }

  public void TakeHealth(int amount)
  {
    amount = ModHooks.OnTakeHealth(amount);
    this.TakeHealthInternal(amount);
  }

  public void MaxHealth()
  {
    this.SetIntSwappedArgs(this.GetInt("health"), "prevHealth");
    this.SetIntSwappedArgs(this.CurrentMaxHealth, "health");
    this.SetIntSwappedArgs(4, "blockerHits");
    this.UpdateBlueHealth();
  }

  public void ActivateTestingCheats()
  {
    this.SetIntSwappedArgs(this.GetInt("rancidEggs") + 3, "rancidEggs");
    this.SetIntSwappedArgs(this.GetInt("simpleKeys") + 3, "simpleKeys");
    this.SetIntSwappedArgs(this.GetInt("ore") + 6, "ore");
    this.AddGeo(50000);
    this.SetBoolSwappedArgs(true, "openedTownBuilding");
    this.SetBoolSwappedArgs(true, "openedCrossroads");
    this.SetBoolSwappedArgs(true, "openedGreenpath");
    this.SetBoolSwappedArgs(true, "openedFungalWastes");
    this.SetBoolSwappedArgs(true, "openedRuins1");
    this.SetBoolSwappedArgs(true, "openedRuins2");
    this.SetBoolSwappedArgs(true, "openedRoyalGardens");
    this.SetBoolSwappedArgs(true, "openedRestingGrounds");
    this.SetBoolSwappedArgs(true, "openedDeepnest");
    this.SetBoolSwappedArgs(true, "openedStagNest");
    this.SetBoolSwappedArgs(true, "openedHiddenStation");
    this.SetIntSwappedArgs(9999, "dreamOrbs");
  }

  public void GetAllPowerups()
  {
    this.SetBoolSwappedArgs(true, "canDash");
    this.SetBoolSwappedArgs(true, "hasDash");
    this.SetBoolSwappedArgs(true, "hasWalljump");
    this.SetBoolSwappedArgs(true, "canWallJump");
    this.SetBoolSwappedArgs(true, "hasSuperDash");
    this.SetBoolSwappedArgs(true, "hasDreamNail");
    this.SetBoolSwappedArgs(true, "hasShadowDash");
    this.SetBoolSwappedArgs(true, "canShadowDash");
    this.SetBoolSwappedArgs(true, "dreamNailUpgraded");
    this.SetBoolSwappedArgs(true, "hasDoubleJump");
    this.SetBoolSwappedArgs(true, "hasLantern");
    this.SetBoolSwappedArgs(true, "hasAcidArmour");
    this.SetBoolSwappedArgs(true, "hasTramPass");
    this.SetBoolSwappedArgs(true, "hasSpell");
    if (this.GetInt("fireballLevel") == 0)
      this.SetIntSwappedArgs(1, "fireballLevel");
    if (this.GetInt("quakeLevel") == 0)
      this.SetIntSwappedArgs(1, "quakeLevel");
    if (this.GetInt("screamLevel") == 0)
      this.SetIntSwappedArgs(1, "screamLevel");
    this.SetBoolSwappedArgs(true, "hasLoveKey");
    this.SetBoolSwappedArgs(true, "hasWhiteKey");
    this.SetBoolSwappedArgs(true, "hasKingsBrand");
    this.SetBoolSwappedArgs(true, "hasNailArt");
    this.SetBoolSwappedArgs(true, "hasDashSlash");
    this.SetBoolSwappedArgs(true, "hasCyclone");
    this.SetBoolSwappedArgs(true, "hasUpwardSlash");
    this.SetBoolSwappedArgs(true, "hasCharm");
    this.SetBoolSwappedArgs(true, "gotCharm_1");
    this.SetBoolSwappedArgs(true, "gotCharm_2");
    this.SetBoolSwappedArgs(true, "gotCharm_3");
    this.SetBoolSwappedArgs(true, "gotCharm_4");
    this.SetBoolSwappedArgs(true, "gotCharm_5");
    this.SetBoolSwappedArgs(true, "gotCharm_6");
    this.SetBoolSwappedArgs(true, "gotCharm_7");
    this.SetBoolSwappedArgs(true, "gotCharm_8");
    this.SetBoolSwappedArgs(true, "gotCharm_9");
    this.SetBoolSwappedArgs(true, "gotCharm_10");
    this.SetBoolSwappedArgs(true, "gotCharm_11");
    this.SetBoolSwappedArgs(true, "gotCharm_12");
    this.SetBoolSwappedArgs(true, "gotCharm_13");
    this.SetBoolSwappedArgs(true, "gotCharm_14");
    this.SetBoolSwappedArgs(true, "gotCharm_15");
    this.SetBoolSwappedArgs(true, "gotCharm_16");
    this.SetBoolSwappedArgs(true, "gotCharm_17");
    this.SetBoolSwappedArgs(true, "gotCharm_18");
    this.SetBoolSwappedArgs(true, "gotCharm_19");
    this.SetBoolSwappedArgs(true, "gotCharm_20");
    this.SetBoolSwappedArgs(true, "gotCharm_21");
    this.SetBoolSwappedArgs(true, "gotCharm_22");
    this.SetBoolSwappedArgs(true, "gotCharm_23");
    this.SetBoolSwappedArgs(true, "gotCharm_24");
    this.SetBoolSwappedArgs(true, "gotCharm_25");
    this.SetBoolSwappedArgs(true, "gotCharm_26");
    this.SetBoolSwappedArgs(true, "gotCharm_27");
    this.SetBoolSwappedArgs(true, "gotCharm_28");
    this.SetBoolSwappedArgs(true, "gotCharm_29");
    this.SetBoolSwappedArgs(true, "gotCharm_30");
    this.SetBoolSwappedArgs(true, "gotCharm_31");
    this.SetBoolSwappedArgs(true, "gotCharm_32");
    this.SetBoolSwappedArgs(true, "gotCharm_33");
    this.SetBoolSwappedArgs(true, "gotCharm_34");
    this.SetBoolSwappedArgs(true, "gotCharm_35");
    this.SetBoolSwappedArgs(true, "gotCharm_37");
    this.SetBoolSwappedArgs(true, "gotCharm_38");
    this.SetBoolSwappedArgs(true, "gotCharm_39");
    this.SetIntSwappedArgs(11, "charmSlots");
  }

  public void AddToMaxHealth(int amount)
  {
    this.SetIntSwappedArgs(this.GetInt("maxHealthBase") + amount, "maxHealthBase");
    if (!this.GetBool("equippedCharm_27"))
      this.SetIntSwappedArgs(this.GetInt("maxHealth") + amount, "maxHealth");
    this.SetIntSwappedArgs(this.GetInt("health"), "prevHealth");
    this.SetIntSwappedArgs(this.GetInt("maxHealth"), "health");
    if (this.GetInt("maxHealthBase") != this.GetInt("maxHealthCap"))
      return;
    this.SetBoolSwappedArgs(true, "heartPieceMax");
  }

  public void UpdateBlueHealth()
  {
    this.orig_UpdateBlueHealth();
    this.SetInt("healthBlue", this.GetInt("healthBlue") + ModHooks.OnBlueHealth());
  }

  public void AddGeo(int amount)
  {
    this.SetIntSwappedArgs(this.GetInt("geo") + amount, "geo");
    if (this.GetInt("geo") <= 9999999)
      return;
    this.SetIntSwappedArgs(9999999, "geo");
  }

  public void TakeGeo(int amount) => this.SetIntSwappedArgs(this.GetInt("geo") - amount, "geo");

  public bool WouldDie(int damage) => this.GetInt("health") - damage <= 0;

  public bool AddMPCharge(int amount)
  {
    bool flag = false;
    if (this.GetBool("soulLimited") && this.GetInt("maxMP") != 66)
      this.SetIntSwappedArgs(66, "maxMP");
    if (!this.GetBool("soulLimited") && this.GetInt("maxMP") != 99)
      this.SetIntSwappedArgs(99, "maxMP");
    if (BossSequenceController.BoundSoul && this.GetInt("maxMP") != 33)
      this.SetIntSwappedArgs(33, "maxMP");
    if (this.GetInt("MPCharge") + amount > this.GetInt("maxMP"))
    {
      if (this.GetInt("MPReserve") < this.GetInt("MPReserveMax") && !BossSequenceController.BoundSoul)
      {
        this.SetIntSwappedArgs(this.GetInt("MPReserve") + (amount - (this.GetInt("maxMP") - this.GetInt("MPCharge"))), "MPReserve");
        flag = true;
        if (this.GetInt("MPReserve") > this.GetInt("MPReserveMax"))
          this.SetIntSwappedArgs(this.GetInt("MPReserveMax"), "MPReserve");
      }
      this.SetIntSwappedArgs(this.GetInt("maxMP"), "MPCharge");
    }
    else
    {
      this.SetIntSwappedArgs(this.GetInt("MPCharge") + amount, "MPCharge");
      flag = true;
    }
    return flag;
  }

  public void TakeMP(int amount)
  {
    if (amount <= this.GetInt("MPCharge"))
    {
      this.SetIntSwappedArgs(this.GetInt("MPCharge") - amount, "MPCharge");
      if (this.GetInt("MPCharge") >= 0)
        return;
      this.SetIntSwappedArgs(0, "MPCharge");
    }
    else
      this.SetIntSwappedArgs(0, "MPCharge");
  }

  public void TakeReserveMP(int amount)
  {
    this.SetIntSwappedArgs(this.GetInt("MPReserve") - amount, "MPReserve");
    if (this.GetInt("MPReserve") >= 0)
      return;
    this.SetIntSwappedArgs(0, "MPReserve");
  }

  public void ClearMP()
  {
    this.SetIntSwappedArgs(0, "MPCharge");
    this.SetIntSwappedArgs(0, "MPReserve");
  }

  public void AddToMaxMPReserve(int amount)
  {
    this.SetIntSwappedArgs(this.GetInt("MPReserveMax") + amount, "MPReserveMax");
    if (this.GetInt("MPReserveMax") != this.GetInt("MPReserveCap"))
      return;
    this.SetBoolSwappedArgs(true, "vesselFragmentMax");
  }

  public void StartSoulLimiter()
  {
    this.SetBoolSwappedArgs(true, "soulLimited");
    this.SetIntSwappedArgs(66, "maxMP");
  }

  public void EndSoulLimiter()
  {
    this.SetBoolSwappedArgs(false, "soulLimited");
    this.SetIntSwappedArgs(99, "maxMP");
  }

  public void EquipCharm(int charmNum)
  {
    this.GetVariable<List<int>>("equippedCharms").Add(charmNum);
  }

  public void UnequipCharm(int charmNum)
  {
    this.GetVariable<List<int>>("equippedCharms").Remove(charmNum);
  }

  public void CalculateNotchesUsed()
  {
    int num = 0;
    if (this.GetBool("equippedCharm_1"))
      num += this.GetInt("charmCost_1");
    if (this.GetBool("equippedCharm_2"))
      num += this.GetInt("charmCost_2");
    if (this.GetBool("equippedCharm_3"))
      num += this.GetInt("charmCost_3");
    if (this.GetBool("equippedCharm_4"))
      num += this.GetInt("charmCost_4");
    if (this.GetBool("equippedCharm_5"))
      num += this.GetInt("charmCost_5");
    if (this.GetBool("equippedCharm_6"))
      num += this.GetInt("charmCost_6");
    if (this.GetBool("equippedCharm_7"))
      num += this.GetInt("charmCost_7");
    if (this.GetBool("equippedCharm_8"))
      num += this.GetInt("charmCost_8");
    if (this.GetBool("equippedCharm_9"))
      num += this.GetInt("charmCost_9");
    if (this.GetBool("equippedCharm_10"))
      num += this.GetInt("charmCost_10");
    if (this.GetBool("equippedCharm_11"))
      num += this.GetInt("charmCost_11");
    if (this.GetBool("equippedCharm_12"))
      num += this.GetInt("charmCost_12");
    if (this.GetBool("equippedCharm_13"))
      num += this.GetInt("charmCost_13");
    if (this.GetBool("equippedCharm_14"))
      num += this.GetInt("charmCost_14");
    if (this.GetBool("equippedCharm_15"))
      num += this.GetInt("charmCost_15");
    if (this.GetBool("equippedCharm_16"))
      num += this.GetInt("charmCost_16");
    if (this.GetBool("equippedCharm_17"))
      num += this.GetInt("charmCost_17");
    if (this.GetBool("equippedCharm_18"))
      num += this.GetInt("charmCost_18");
    if (this.GetBool("equippedCharm_19"))
      num += this.GetInt("charmCost_19");
    if (this.GetBool("equippedCharm_20"))
      num += this.GetInt("charmCost_20");
    if (this.GetBool("equippedCharm_21"))
      num += this.GetInt("charmCost_21");
    if (this.GetBool("equippedCharm_22"))
      num += this.GetInt("charmCost_22");
    if (this.GetBool("equippedCharm_23"))
      num += this.GetInt("charmCost_23");
    if (this.GetBool("equippedCharm_24"))
      num += this.GetInt("charmCost_24");
    if (this.GetBool("equippedCharm_25"))
      num += this.GetInt("charmCost_25");
    if (this.GetBool("equippedCharm_26"))
      num += this.GetInt("charmCost_26");
    if (this.GetBool("equippedCharm_27"))
      num += this.GetInt("charmCost_27");
    if (this.GetBool("equippedCharm_28"))
      num += this.GetInt("charmCost_28");
    if (this.GetBool("equippedCharm_29"))
      num += this.GetInt("charmCost_29");
    if (this.GetBool("equippedCharm_30"))
      num += this.GetInt("charmCost_30");
    if (this.GetBool("equippedCharm_31"))
      num += this.GetInt("charmCost_31");
    if (this.GetBool("equippedCharm_32"))
      num += this.GetInt("charmCost_32");
    if (this.GetBool("equippedCharm_33"))
      num += this.GetInt("charmCost_33");
    if (this.GetBool("equippedCharm_34"))
      num += this.GetInt("charmCost_34");
    if (this.GetBool("equippedCharm_35"))
      num += this.GetInt("charmCost_35");
    if (this.GetBool("equippedCharm_36"))
      num += this.GetInt("charmCost_36");
    if (this.GetBool("equippedCharm_37"))
      num += this.GetInt("charmCost_37");
    if (this.GetBool("equippedCharm_38"))
      num += this.GetInt("charmCost_38");
    if (this.GetBool("equippedCharm_39"))
      num += this.GetInt("charmCost_39");
    if (this.GetBool("equippedCharm_40"))
      num += this.GetInt("charmCost_40");
    this.SetIntSwappedArgs(num, "charmSlotsFilled");
  }

  public void SetBenchRespawn(RespawnMarker spawnMarker, string sceneName, int spawnType)
  {
    this.SetStringSwappedArgs(spawnMarker.name, "respawnMarkerName");
    this.SetStringSwappedArgs(sceneName, "respawnScene");
    this.SetIntSwappedArgs(spawnType, "respawnType");
    this.SetBoolSwappedArgs(spawnMarker.respawnFacingRight, "respawnFacingRight");
    GameManager.instance.SetCurrentMapZoneAsRespawn();
  }

  public void SetBenchRespawn(string spawnMarker, string sceneName, bool facingRight)
  {
    this.SetStringSwappedArgs(spawnMarker, "respawnMarkerName");
    this.SetStringSwappedArgs(sceneName, "respawnScene");
    this.SetBoolSwappedArgs(facingRight, "respawnFacingRight");
    GameManager.instance.SetCurrentMapZoneAsRespawn();
  }

  public void SetBenchRespawn(
    string spawnMarker,
    string sceneName,
    int spawnType,
    bool facingRight)
  {
    this.SetStringSwappedArgs(spawnMarker, "respawnMarkerName");
    this.SetStringSwappedArgs(sceneName, "respawnScene");
    this.SetIntSwappedArgs(spawnType, "respawnType");
    this.SetBoolSwappedArgs(facingRight, "respawnFacingRight");
    GameManager.instance.SetCurrentMapZoneAsRespawn();
  }

  public void SetHazardRespawn(HazardRespawnMarker location)
  {
    this.SetVector3SwappedArgs(location.transform.position, "hazardRespawnLocation");
    this.SetBoolSwappedArgs(location.respawnFacingRight, "hazardRespawnFacingRight");
  }

  public void SetHazardRespawn(Vector3 position, bool facingRight)
  {
    this.SetVector3SwappedArgs(position, "hazardRespawnLocation");
    this.SetBoolSwappedArgs(facingRight, "hazardRespawnFacingRight");
  }

  public void CountGameCompletion()
  {
    this.SetFloatSwappedArgs(0.0f, "completionPercentage");
    this.CountCharms();
    this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + (float) this.GetInt("charmsOwned"), "completionPercentage");
    if (this.GetBool("killedFalseKnight"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("hornet1Defeated"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("hornetOutskirtsDefeated"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedMantisLord"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedMageLord"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedDungDefender"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedBlackKnight"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedInfectedKnight"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedMimicSpider"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedMegaJellyfish"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedTraitorLord"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedJarCollector"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedBigFly"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedMawlek"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedHiveKnight"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("colosseumBronzeCompleted"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("colosseumSilverCompleted"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("colosseumGoldCompleted"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedGhostAladar"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedGhostHu"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedGhostXero"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedGhostMarkoth"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedGhostNoEyes"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedGhostMarmu"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedGhostGalien"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + (float) this.GetInt("fireballLevel"), "completionPercentage");
    this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + (float) this.GetInt("quakeLevel"), "completionPercentage");
    this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + (float) this.GetInt("screamLevel"), "completionPercentage");
    if (this.GetBool("hasCyclone"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("hasDashSlash"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("hasUpwardSlash"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("hasDash"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 2f, "completionPercentage");
    if (this.GetBool("hasWalljump"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 2f, "completionPercentage");
    if (this.GetBool("hasDoubleJump"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 2f, "completionPercentage");
    if (this.GetBool("hasAcidArmour"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 2f, "completionPercentage");
    if (this.GetBool("hasSuperDash"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 2f, "completionPercentage");
    if (this.GetBool("hasShadowDash"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 2f, "completionPercentage");
    if (this.GetBool("hasKingsBrand"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 2f, "completionPercentage");
    if (this.GetBool("lurienDefeated"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("hegemolDefeated"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("monomonDefeated"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("hasDreamNail"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("dreamNailUpgraded"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("mothDeparted"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + (float) this.GetInt("nailSmithUpgrades"), "completionPercentage");
    this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + (float) (this.GetInt("maxHealthBase") - 5), "completionPercentage");
    switch (this.GetInt("MPReserveMax"))
    {
      case 33:
        this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
        break;
      case 66:
        this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 2f, "completionPercentage");
        break;
      case 99:
        this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 3f, "completionPercentage");
        break;
    }
    if (this.GetBool("killedGrimm"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("killedNightmareGrimm") || this.GetBool("destroyedNightmareLantern"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.GetBool("hasGodfinder"))
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.bossDoorStateTier1.completed)
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.bossDoorStateTier2.completed)
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (this.bossDoorStateTier3.completed)
      this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
    if (!this.bossDoorStateTier4.completed)
      return;
    this.SetFloatSwappedArgs(this.GetFloat("completionPercentage") + 1f, "completionPercentage");
  }

  public void CountCharms()
  {
    this.SetIntSwappedArgs(0, "charmsOwned");
    if (this.GetBool("gotCharm_1"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_2"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_3"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_4"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_5"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_6"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_7"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_8"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_9"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_10"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_11"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_12"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_13"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_14"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_15"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_16"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_17"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_18"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_19"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_20"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_21"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_22"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_23"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_24"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_25"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_26"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_27"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_28"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_29"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_30"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_31"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_32"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_33"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_34"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_35"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetInt("royalCharmState") > 2)
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_37"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_38"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (this.GetBool("gotCharm_39"))
      this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
    if (!this.GetBool("gotCharm_40"))
      return;
    this.SetIntSwappedArgs(this.GetInt("charmsOwned") + 1, "charmsOwned");
  }

  public void CountJournalEntries()
  {
    this.SetIntSwappedArgs(0, "journalEntriesCompleted");
    this.SetIntSwappedArgs(0, "journalNotesCompleted");
    this.SetIntSwappedArgs(146, "journalEntriesTotal");
    if (this.GetBool("killedCrawler"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 2, "journalEntriesCompleted");
    if (this.GetBool("killedBuzzer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBouncer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedClimber"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedHopper"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedWorm"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSpitter"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedHatcher"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedHatchling"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZombieRunner"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZombieHornhead"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZombieLeaper"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZombieBarger"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZombieShield"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZombieGuard"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBigBuzzer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBigFly"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMawlek"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFalseKnight"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedRoller"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBlocker"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedPrayerSlug"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMenderBug"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedMossmanRunner"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMossmanShaker"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMosquito"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBlobFlyer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFungifiedZombie"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedPlantShooter"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMossCharger"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMegaMossCharger"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSnapperTrap"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMossKnight"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGrassHopper"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedAcidFlyer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedAcidWalker"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMossFlyer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMossKnightFat"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMossWalker"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedInfectedKnight"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedLazyFlyer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZapBug"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedJellyfish"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedJellyCrawler"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMegaJellyfish"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFungoonBaby"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMushroomTurret"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMantis"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMushroomRoller"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMushroomBrawler"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMushroomBaby"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMantisFlyerChild"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFungusFlyer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFungCrawler"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMantisLord"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBlackKnight"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMage"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMageKnight"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedRoyalDandy"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedRoyalCoward"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedRoyalPlumper"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFlyingSentrySword"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFlyingSentryJavelin"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSentry"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSentryFat"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMageBlob"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGreatShieldZombie"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedJarCollector"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMageBalloon"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMageLord"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGorgeousHusk"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFlipHopper"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFlukeman"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedInflater"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFlukefly"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedFlukeMother"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedDungDefender"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedCrystalCrawler"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedCrystalFlyer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedLaserBug"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBeamMiner"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZombieMiner"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMegaBeamMiner"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMinesCrawler"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedAngryBuzzer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBurstingBouncer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBurstingZombie"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSpittingZombie"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBabyCentipede"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBigCentipede"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedCentipedeHatcher"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedLesserMawlek"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSlashSpider"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSpiderCorpse"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedShootSpider"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMiniSpider"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSpiderFlyer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMimicSpider"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBeeHatchling"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBeeStinger"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBigBee"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedHiveKnight"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedBlowFly"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedCeilingDropper"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGiantHopper"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGrubMimic"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMawlekTurret"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedOrangeScuttler"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedHealthScuttler"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedPigeon"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZombieHive"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedHornet"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedAbyssCrawler"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSuperSpitter"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedSibling"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedAbyssTendril"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedPalaceFly"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedEggSac"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMummy"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedOrangeBalloon"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedHeavyMantis"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedTraitorLord"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedMantisHeavyFlyer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGardenZombie"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedRoyalGuard"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedWhiteRoyal"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedOblobble"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedZote"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedBlobble"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedColMosquito"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedColRoller"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedColFlyingSentry"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedColMiner"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedColShield"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedColWorm"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedColHopper"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedElectricMage"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedLobsterLancer"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGhostAladar"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGhostXero"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGhostHu"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGhostMarmu"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGhostNoEyes"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGhostMarkoth"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedGhostGalien"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedWhiteDefender"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedGreyPrince"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedZotelingBuzzer"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedZotelingHopper"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedZotelingBalloon"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedHollowKnight"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedFinalBoss"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedFlameBearerSmall"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedFlameBearerMed"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedFlameBearerLarge"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedGrimm"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedNightmareGrimm"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedFatFluke"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedPaleLurker"))
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
    if (this.GetBool("killedNailBros"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedPaintmaster"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedNailsage"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetBool("killedHollowKnightPrime"))
    {
      this.SetIntSwappedArgs(this.GetInt("journalEntriesCompleted") + 1, "journalEntriesCompleted");
      this.SetIntSwappedArgs(this.GetInt("journalEntriesTotal") + 1, "journalEntriesTotal");
    }
    if (this.GetInt("killsCrawler") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 2, "journalNotesCompleted");
    if (this.GetInt("killsBuzzer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBouncer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsClimber") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsHopper") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsWorm") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSpitter") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsHatcher") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsHatchling") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZombieRunner") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZombieHornhead") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZombieLeaper") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZombieBarger") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZombieShield") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZombieGuard") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBigBuzzer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBigFly") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMawlek") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFalseKnight") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsRoller") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBlocker") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsPrayerSlug") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMenderBug") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMossmanRunner") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMossmanShaker") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMosquito") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBlobFlyer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFungifiedZombie") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsPlantShooter") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMossCharger") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMegaMossCharger") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSnapperTrap") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMossKnight") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGrassHopper") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsAcidFlyer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsAcidWalker") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMossFlyer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMossKnightFat") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMossWalker") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsInfectedKnight") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsLazyFlyer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZapBug") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsJellyfish") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsJellyCrawler") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMegaJellyfish") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFungoonBaby") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMushroomTurret") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMantis") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMushroomRoller") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMushroomBrawler") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMushroomBaby") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMantisFlyerChild") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFungusFlyer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFungCrawler") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMantisLord") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBlackKnight") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMage") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMageKnight") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsRoyalDandy") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsRoyalCoward") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsRoyalPlumper") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFlyingSentrySword") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFlyingSentryJavelin") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSentry") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSentryFat") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMageBlob") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGreatShieldZombie") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsJarCollector") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMageBalloon") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMageLord") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGorgeousHusk") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFlipHopper") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFlukeman") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsInflater") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFlukefly") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFlukeMother") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsDungDefender") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsCrystalCrawler") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsCrystalFlyer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsLaserBug") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBeamMiner") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZombieMiner") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMegaBeamMiner") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMinesCrawler") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsAngryBuzzer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBurstingBouncer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBurstingZombie") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSpittingZombie") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBabyCentipede") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBigCentipede") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsCentipedeHatcher") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsLesserMawlek") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSlashSpider") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSpiderCorpse") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsShootSpider") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMiniSpider") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSpiderFlyer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMimicSpider") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBeeHatchling") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBeeStinger") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBigBee") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsHiveKnight") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBlowFly") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsCeilingDropper") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGiantHopper") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGrubMimic") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMawlekTurret") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsOrangeScuttler") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsHealthScuttler") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsPigeon") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZombieHive") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsHornet") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsAbyssCrawler") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSuperSpitter") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsSibling") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsAbyssTendril") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsPalaceFly") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsEggSac") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMummy") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsOrangeBalloon") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsHeavyMantis") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsTraitorLord") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsMantisHeavyFlyer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGardenZombie") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsRoyalGuard") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsWhiteRoyal") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsOblobble") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsZote") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsBlobble") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsColMosquito") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsColRoller") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsColFlyingSentry") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsColMiner") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsColShield") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsColWorm") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsColHopper") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsElectricMage") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsLobsterLancer") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGhostAladar") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGhostXero") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGhostHu") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGhostMarmu") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGhostNoEyes") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGhostMarkoth") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsGhostGalien") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedWhiteDefender"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedGreyPrince"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedZotelingBuzzer"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedZotelingHopper"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedZotelingBalloon"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsHollowKnight") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetInt("killsFinalBoss") == 0)
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedFlameBearerSmall"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedFlameBearerMed"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedFlameBearerLarge"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedGrimm"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedNightmareGrimm"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedFatFluke"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedPaleLurker"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedNailBros"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedPaintmaster"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (this.GetBool("killedNailsage"))
      this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
    if (!this.GetBool("killedHollowKnightPrime"))
      return;
    this.SetIntSwappedArgs(this.GetInt("journalNotesCompleted") + 1, "journalNotesCompleted");
  }

  private void SetupNewPlayerData()
  {
    this.openingCreditsPlayed = false;
    this.playTime = 0.0f;
    this.completionPercent = 0.0f;
    this.permadeathMode = 0;
    this.version = "1.5.78.11833";
    this.awardAllAchievements = false;
    this.health = 5;
    this.maxHealth = 5;
    this.maxHealthBase = 5;
    this.healthBlue = 0;
    this.joniHealthBlue = 0;
    this.damagedBlue = false;
    this.heartPieces = 0;
    this.heartPieceCollected = false;
    this.maxHealthCap = 9;
    this.heartPieceMax = false;
    this.prevHealth = this.health;
    this.blockerHits = 4;
    this.firstGeo = false;
    this.geo = 0;
    this.maxMP = 99;
    this.MPCharge = 0;
    this.MPReserve = 0;
    this.MPReserveMax = 0;
    this.soulLimited = false;
    this.focusMP_amount = 33;
    this.vesselFragments = 0;
    this.vesselFragmentCollected = false;
    this.MPReserveCap = 99;
    this.vesselFragmentMax = false;
    this.atBench = false;
    this.respawnScene = "Tutorial_01";
    this.respawnMarkerName = "Death Respawn Marker";
    this.mapZone = MapZone.KINGS_PASS;
    this.respawnType = 0;
    this.respawnFacingRight = false;
    this.hazardRespawnFacingRight = false;
    this.shadeScene = "None";
    this.shadeMapZone = "";
    this.shadePositionX = -999f;
    this.shadePositionY = -999f;
    this.shadeHealth = 0;
    this.shadeMP = 0;
    this.shadeFireballLevel = 0;
    this.shadeQuakeLevel = 0;
    this.shadeScreamLevel = 0;
    this.shadeSpecialType = 0;
    this.shadeMapPos = new Vector3(0.0f, 0.0f, 0.0f);
    this.dreamgateMapPos = new Vector3(0.0f, 0.0f, 0.0f);
    this.geoPool = 0;
    this.nailDamage = 5;
    this.nailRange = 0;
    this.beamDamage = 0;
    this.canDash = false;
    this.canBackDash = false;
    this.canWallJump = false;
    this.canSuperDash = false;
    this.canShadowDash = false;
    this.hasSpell = false;
    this.fireballLevel = 0;
    this.quakeLevel = 0;
    this.screamLevel = 0;
    this.hasNailArt = false;
    this.hasCyclone = false;
    this.hasDashSlash = false;
    this.hasUpwardSlash = false;
    this.hasAllNailArts = false;
    this.hasDreamNail = false;
    this.hasDreamGate = false;
    this.dreamNailUpgraded = false;
    this.dreamOrbs = 0;
    this.dreamOrbsSpent = 0;
    this.dreamGateScene = "";
    this.dreamGateX = 0.0f;
    this.dreamGateY = 0.0f;
    this.hasDash = false;
    this.hasWalljump = false;
    this.hasSuperDash = false;
    this.hasShadowDash = false;
    this.hasAcidArmour = false;
    this.hasDoubleJump = false;
    this.hasLantern = false;
    this.hasTramPass = false;
    this.hasQuill = false;
    this.hasCityKey = false;
    this.hasSlykey = false;
    this.gaveSlykey = false;
    this.hasWhiteKey = false;
    this.usedWhiteKey = false;
    this.hasMenderKey = false;
    this.hasWaterwaysKey = false;
    this.hasSpaKey = false;
    this.hasLoveKey = false;
    this.hasKingsBrand = false;
    this.hasXunFlower = false;
    this.ghostCoins = 0;
    this.ore = 0;
    this.foundGhostCoin = false;
    this.trinket1 = 0;
    this.foundTrinket1 = false;
    this.trinket2 = 0;
    this.foundTrinket2 = false;
    this.trinket3 = 0;
    this.foundTrinket3 = false;
    this.trinket4 = 0;
    this.foundTrinket4 = false;
    this.noTrinket1 = false;
    this.noTrinket2 = false;
    this.noTrinket3 = false;
    this.noTrinket4 = false;
    this.soldTrinket1 = 0;
    this.soldTrinket2 = 0;
    this.soldTrinket3 = 0;
    this.soldTrinket4 = 0;
    this.simpleKeys = 0;
    this.rancidEggs = 0;
    this.notchShroomOgres = false;
    this.notchFogCanyon = false;
    this.gotLurkerKey = false;
    this.gMap_doorX = 0.0f;
    this.gMap_doorY = 0.0f;
    this.gMap_doorScene = "";
    this.gMap_doorMapZone = "";
    this.gMap_doorOriginOffsetX = 0.0f;
    this.gMap_doorOriginOffsetY = 0.0f;
    this.gMap_doorSceneWidth = 0.0f;
    this.gMap_doorSceneHeight = 0.0f;
    this.guardiansDefeated = 0;
    this.lurienDefeated = false;
    this.hegemolDefeated = false;
    this.monomonDefeated = false;
    this.maskBrokenLurien = false;
    this.maskBrokenHegemol = false;
    this.maskBrokenMonomon = false;
    this.maskToBreak = 0;
    this.elderbug = 0;
    this.metElderbug = false;
    this.elderbugReintro = false;
    this.elderbugHistory = 0;
    this.elderbugHistory1 = false;
    this.elderbugHistory2 = false;
    this.elderbugHistory3 = false;
    this.elderbugSpeechSly = false;
    this.elderbugSpeechStation = false;
    this.elderbugSpeechEggTemple = false;
    this.elderbugSpeechMapShop = false;
    this.elderbugSpeechBretta = false;
    this.elderbugSpeechJiji = false;
    this.elderbugSpeechMinesLift = false;
    this.elderbugSpeechKingsPass = false;
    this.elderbugSpeechInfectedCrossroads = false;
    this.elderbugSpeechFinalBossDoor = false;
    this.elderbugRequestedFlower = false;
    this.elderbugGaveFlower = false;
    this.elderbugFirstCall = false;
    this.metQuirrel = false;
    this.quirrelEggTemple = 0;
    this.quirrelLeftEggTemple = false;
    this.quirrelSlugShrine = 0;
    this.quirrelRuins = 0;
    this.quirrelMines = 0;
    this.quirrelLeftStation = false;
    this.quirrelCityEncountered = false;
    this.quirrelCityLeft = false;
    this.quirrelMinesEncountered = false;
    this.quirrelMinesLeft = false;
    this.visitedDeepnestSpa = false;
    this.quirrelSpaReady = false;
    this.quirrelSpaEncountered = false;
    this.quirrelArchiveEncountered = false;
    this.quirrelEpilogueCompleted = false;
    this.quirrelMantisEncountered = false;
    this.enteredMantisLordArea = false;
    this.metRelicDealer = false;
    this.metRelicDealerShop = false;
    this.marmOutside = false;
    this.marmOutsideConvo = false;
    this.marmConvo1 = false;
    this.marmConvo2 = false;
    this.marmConvo3 = false;
    this.marmConvoNailsmith = false;
    this.cornifer = 0;
    this.metCornifer = false;
    this.corniferIntroduced = false;
    this.corniferAtHome = false;
    this.corn_crossroadsEncountered = false;
    this.corn_crossroadsLeft = false;
    this.corn_greenpathEncountered = false;
    this.corn_greenpathLeft = false;
    this.corn_fogCanyonEncountered = false;
    this.corn_fogCanyonLeft = false;
    this.corn_fungalWastesEncountered = false;
    this.corn_fungalWastesLeft = false;
    this.corn_cityEncountered = false;
    this.corn_cityLeft = false;
    this.corn_waterwaysEncountered = false;
    this.corn_waterwaysLeft = false;
    this.corn_minesEncountered = false;
    this.corn_minesLeft = false;
    this.corn_cliffsEncountered = false;
    this.corn_cliffsLeft = false;
    this.corn_deepnestEncountered = false;
    this.corn_deepnestLeft = false;
    this.corn_deepnestMet1 = false;
    this.corn_deepnestMet2 = false;
    this.corn_outskirtsEncountered = false;
    this.corn_outskirtsLeft = false;
    this.corn_royalGardensEncountered = false;
    this.corn_royalGardensLeft = false;
    this.corn_abyssEncountered = false;
    this.corn_abyssLeft = false;
    this.metIselda = false;
    this.iseldaCorniferHomeConvo = false;
    this.iseldaConvo1 = false;
    this.brettaRescued = false;
    this.brettaPosition = 0;
    this.brettaState = 0;
    this.brettaSeenBench = false;
    this.brettaSeenBed = false;
    this.brettaSeenBenchDiary = false;
    this.brettaSeenBedDiary = false;
    this.brettaLeftTown = false;
    this.slyRescued = false;
    this.slyBeta = false;
    this.metSlyShop = false;
    this.gotSlyCharm = false;
    this.slyShellFrag1 = false;
    this.slyShellFrag2 = false;
    this.slyShellFrag3 = false;
    this.slyShellFrag4 = false;
    this.slyVesselFrag1 = false;
    this.slyVesselFrag2 = false;
    this.slyVesselFrag3 = false;
    this.slyVesselFrag4 = false;
    this.slyNotch1 = false;
    this.slyNotch2 = false;
    this.slySimpleKey = false;
    this.slyRancidEgg = false;
    this.slyConvoNailArt = false;
    this.slyConvoMapper = false;
    this.slyConvoNailHoned = false;
    this.jijiDoorUnlocked = false;
    this.jijiMet = false;
    this.jijiShadeOffered = false;
    this.jijiShadeCharmConvo = false;
    this.metJinn = false;
    this.jinnConvo1 = false;
    this.jinnConvo2 = false;
    this.jinnConvo3 = false;
    this.jinnConvoKingBrand = false;
    this.jinnConvoShadeCharm = false;
    this.jinnEggsSold = 0;
    this.zote = 0;
    this.zoteDead = false;
    this.zoteDeathPos = 0;
    this.zoteRescuedBuzzer = false;
    this.zoteSpokenCity = false;
    this.zoteLeftCity = false;
    this.zoteRescuedDeepnest = false;
    this.zoteDefeated = false;
    this.zoteTrappedDeepnest = false;
    this.zoteSpokenColosseum = false;
    this.zotePrecept = 1;
    this.zoteTownConvo = 0;
    this.shaman = 0;
    this.shamanScreamConvo = false;
    this.shamanQuakeConvo = false;
    this.shamanFireball2Convo = false;
    this.shamanScream2Convo = false;
    this.shamanQuake2Convo = false;
    this.metMiner = false;
    this.miner = 0;
    this.minerEarly = 0;
    this.hornetGreenpath = 0;
    this.hornetFung = 0;
    this.hornet_f19 = false;
    this.hornetFountainEncounter = false;
    this.hornetCityBridge_ready = false;
    this.hornetCityBridge_completed = false;
    this.hornetAbyssEncounter = false;
    this.hornetDenEncounter = false;
    this.metMoth = false;
    this.ignoredMoth = false;
    this.gladeDoorOpened = false;
    this.mothDeparted = false;
    this.completedRGDreamPlant = false;
    this.dreamReward1 = false;
    this.dreamReward2 = false;
    this.dreamReward3 = false;
    this.dreamReward4 = false;
    this.dreamReward5 = false;
    this.dreamReward5b = false;
    this.dreamReward6 = false;
    this.dreamReward7 = false;
    this.dreamReward8 = false;
    this.dreamReward9 = false;
    this.dreamMothConvo1 = false;
    this.bankerAccountPurchased = false;
    this.metBanker = false;
    this.bankerBalance = 0;
    this.bankerDeclined = false;
    this.bankerTheftCheck = false;
    this.bankerTheft = 0;
    this.bankerSpaMet = false;
    this.metGiraffe = false;
    this.metCharmSlug = false;
    this.salubraNotch1 = false;
    this.salubraNotch2 = false;
    this.salubraNotch3 = false;
    this.salubraNotch4 = false;
    this.salubraBlessing = false;
    this.salubraConvoCombo = false;
    this.salubraConvoOvercharm = false;
    this.salubraConvoTruth = false;
    this.cultistTransformed = false;
    this.metNailsmith = false;
    this.honedNail = false;
    this.nailSmithUpgrades = 0;
    this.nailsmithCliff = false;
    this.nailsmithKilled = false;
    this.nailsmithSpared = false;
    this.nailsmithKillSpeech = false;
    this.nailsmithSheo = false;
    this.nailsmithConvoArt = false;
    this.metNailmasterMato = false;
    this.metNailmasterSheo = false;
    this.metNailmasterOro = false;
    this.matoConvoSheo = false;
    this.matoConvoOro = false;
    this.matoConvoSly = false;
    this.sheoConvoMato = false;
    this.sheoConvoOro = false;
    this.sheoConvoSly = false;
    this.sheoConvoNailsmith = false;
    this.oroConvoSheo = false;
    this.oroConvoMato = false;
    this.oroConvoSly = false;
    this.hunterRoared = false;
    this.metHunter = false;
    this.hunterRewardOffered = false;
    this.huntersMarkOffered = false;
    this.hasHuntersMark = false;
    this.metLegEater = false;
    this.paidLegEater = false;
    this.refusedLegEater = false;
    this.legEaterBrokenConvo = false;
    this.legEaterDungConvo = false;
    this.legEaterInfectedCrossroadConvo = false;
    this.legEaterBoughtConvo = false;
    this.legEaterConvo1 = false;
    this.legEaterConvo2 = false;
    this.legEaterConvo3 = false;
    this.legEaterGoldConvo = false;
    this.legEaterLeft = false;
    this.tukMet = false;
    this.tukEggPrice = 0;
    this.tukDungEgg = false;
    this.metEmilitia = false;
    this.emilitiaKingsBrandConvo = false;
    this.metCloth = false;
    this.clothEnteredTramRoom = false;
    this.savedCloth = false;
    this.clothEncounteredQueensGarden = false;
    this.clothKilled = false;
    this.clothInTown = false;
    this.clothLeftTown = false;
    this.clothGhostSpoken = false;
    this.bigCatHitTail = false;
    this.bigCatHitTailConvo = false;
    this.bigCatMeet = false;
    this.bigCatTalk1 = false;
    this.bigCatTalk2 = false;
    this.bigCatTalk3 = false;
    this.bigCatKingsBrandConvo = false;
    this.bigCatShadeConvo = false;
    this.tisoEncounteredTown = false;
    this.tisoEncounteredBench = false;
    this.tisoEncounteredLake = false;
    this.tisoEncounteredColosseum = false;
    this.tisoShieldConvo = false;
    this.tisoDead = false;
    this.mossCultist = 0;
    this.maskmakerMet = false;
    this.maskmakerConvo1 = false;
    this.maskmakerConvo2 = false;
    this.maskmakerUnmasked1 = false;
    this.maskmakerUnmasked2 = false;
    this.maskmakerShadowDash = false;
    this.maskmakerKingsBrand = false;
    this.dungDefenderConvo1 = false;
    this.dungDefenderConvo2 = false;
    this.dungDefenderConvo3 = false;
    this.dungDefenderCharmConvo = false;
    this.dungDefenderIsmaConvo = false;
    this.dungDefenderAwakeConvo = false;
    this.dungDefenderAwoken = false;
    this.dungDefenderLeft = false;
    this.midwifeMet = false;
    this.midwifeConvo1 = false;
    this.midwifeConvo2 = false;
    this.metQueen = false;
    this.queenTalk1 = false;
    this.queenTalk2 = false;
    this.queenDung1 = false;
    this.queenDung2 = false;
    this.queenHornet = false;
    this.queenTalkExtra = false;
    this.gotQueenFragment = false;
    this.gotKingFragment = false;
    this.metXun = false;
    this.xunFlowerBroken = false;
    this.xunFlowerBrokeTimes = 0;
    this.xunFlowerGiven = false;
    this.xunRewardGiven = false;
    this.xunFailedConvo1 = false;
    this.xunFailedConvo2 = true;
    this.menderState = 0;
    this.menderSignBroken = false;
    this.allBelieverTabletsDestroyed = false;
    this.mrMushroomState = 0;
    this.openedMapperShop = false;
    this.openedSlyShop = false;
    this.metStag = false;
    this.travelling = false;
    this.stagPosition = -1;
    this.stationsOpened = 0;
    this.stagConvoTram = false;
    this.stagConvoTiso = false;
    this.stagRemember1 = false;
    this.stagRemember2 = false;
    this.stagRemember3 = false;
    this.stagEggInspected = false;
    this.stagHopeConvo = false;
    this.nextScene = "";
    this.littleFoolMet = false;
    this.ranAway = false;
    this.seenColosseumTitle = false;
    this.colosseumBronzeOpened = false;
    this.colosseumBronzeCompleted = false;
    this.colosseumSilverOpened = false;
    this.colosseumSilverCompleted = false;
    this.colosseumGoldOpened = false;
    this.colosseumGoldCompleted = false;
    this.openedTown = true;
    this.openedTownBuilding = false;
    this.openedCrossroads = false;
    this.openedGreenpath = false;
    this.openedFungalWastes = false;
    this.openedRuins1 = false;
    this.openedRuins2 = false;
    this.openedRoyalGardens = false;
    this.openedRestingGrounds = false;
    this.openedDeepnest = false;
    this.openedStagNest = false;
    this.openedHiddenStation = false;
    this.dreamReturnScene = "Dream_NailCollection";
    this.charmSlots = 3;
    this.charmSlotsFilled = 0;
    this.hasCharm = false;
    this.equippedCharms = new List<int>();
    this.charmBenchMsg = false;
    this.charmsOwned = 0;
    this.canOvercharm = false;
    this.overcharmed = false;
    this.gotCharm_1 = false;
    this.equippedCharm_1 = false;
    this.charmCost_1 = 1;
    this.newCharm_1 = true;
    this.gotCharm_2 = false;
    this.equippedCharm_2 = false;
    this.charmCost_2 = 1;
    this.newCharm_2 = true;
    this.gotCharm_3 = false;
    this.equippedCharm_3 = false;
    this.charmCost_3 = 1;
    this.newCharm_3 = true;
    this.gotCharm_4 = false;
    this.equippedCharm_4 = false;
    this.charmCost_4 = 2;
    this.newCharm_4 = true;
    this.gotCharm_5 = false;
    this.equippedCharm_5 = false;
    this.charmCost_5 = 2;
    this.newCharm_5 = true;
    this.gotCharm_6 = false;
    this.equippedCharm_6 = false;
    this.charmCost_6 = 2;
    this.newCharm_6 = true;
    this.gotCharm_7 = false;
    this.equippedCharm_7 = false;
    this.charmCost_7 = 3;
    this.newCharm_7 = true;
    this.gotCharm_8 = false;
    this.equippedCharm_8 = false;
    this.charmCost_8 = 2;
    this.newCharm_8 = true;
    this.gotCharm_9 = false;
    this.equippedCharm_9 = false;
    this.charmCost_9 = 3;
    this.newCharm_9 = true;
    this.gotCharm_10 = false;
    this.equippedCharm_10 = false;
    this.charmCost_10 = 1;
    this.newCharm_10 = true;
    this.gotCharm_11 = false;
    this.equippedCharm_11 = false;
    this.charmCost_11 = 3;
    this.newCharm_11 = true;
    this.gotCharm_12 = false;
    this.equippedCharm_12 = false;
    this.charmCost_12 = 1;
    this.newCharm_12 = true;
    this.gotCharm_13 = false;
    this.equippedCharm_13 = false;
    this.charmCost_13 = 3;
    this.newCharm_13 = true;
    this.gotCharm_14 = false;
    this.equippedCharm_14 = false;
    this.charmCost_14 = 1;
    this.newCharm_14 = true;
    this.gotCharm_15 = false;
    this.equippedCharm_15 = false;
    this.charmCost_15 = 2;
    this.newCharm_15 = true;
    this.gotCharm_16 = false;
    this.equippedCharm_16 = false;
    this.charmCost_16 = 2;
    this.newCharm_16 = true;
    this.gotCharm_17 = false;
    this.equippedCharm_17 = false;
    this.charmCost_17 = 1;
    this.newCharm_17 = true;
    this.gotCharm_18 = false;
    this.equippedCharm_18 = false;
    this.charmCost_18 = 2;
    this.newCharm_18 = true;
    this.gotCharm_19 = false;
    this.equippedCharm_19 = false;
    this.charmCost_19 = 3;
    this.newCharm_19 = true;
    this.gotCharm_20 = false;
    this.equippedCharm_20 = false;
    this.charmCost_20 = 2;
    this.newCharm_20 = true;
    this.gotCharm_21 = false;
    this.equippedCharm_21 = false;
    this.charmCost_21 = 4;
    this.newCharm_21 = true;
    this.gotCharm_22 = false;
    this.equippedCharm_22 = false;
    this.charmCost_22 = 2;
    this.newCharm_22 = true;
    this.gotCharm_23 = false;
    this.equippedCharm_23 = false;
    this.brokenCharm_23 = false;
    this.charmCost_23 = 2;
    this.newCharm_23 = true;
    this.gotCharm_24 = false;
    this.equippedCharm_24 = false;
    this.brokenCharm_24 = false;
    this.charmCost_24 = 2;
    this.newCharm_24 = true;
    this.gotCharm_25 = false;
    this.equippedCharm_25 = false;
    this.brokenCharm_25 = false;
    this.charmCost_25 = 3;
    this.newCharm_25 = true;
    this.gotCharm_26 = false;
    this.equippedCharm_26 = false;
    this.charmCost_26 = 1;
    this.newCharm_26 = true;
    this.gotCharm_27 = false;
    this.equippedCharm_27 = false;
    this.charmCost_27 = 4;
    this.newCharm_27 = true;
    this.gotCharm_28 = false;
    this.equippedCharm_28 = false;
    this.charmCost_28 = 2;
    this.newCharm_28 = true;
    this.gotCharm_29 = false;
    this.equippedCharm_29 = false;
    this.charmCost_29 = 4;
    this.newCharm_29 = true;
    this.gotCharm_30 = false;
    this.equippedCharm_30 = false;
    this.charmCost_30 = 1;
    this.newCharm_30 = true;
    this.gotCharm_31 = false;
    this.equippedCharm_31 = false;
    this.charmCost_31 = 2;
    this.newCharm_31 = true;
    this.gotCharm_32 = false;
    this.equippedCharm_32 = false;
    this.charmCost_32 = 3;
    this.newCharm_32 = true;
    this.gotCharm_33 = false;
    this.equippedCharm_33 = false;
    this.charmCost_33 = 2;
    this.newCharm_33 = true;
    this.gotCharm_34 = false;
    this.equippedCharm_34 = false;
    this.charmCost_34 = 4;
    this.newCharm_34 = true;
    this.gotCharm_35 = false;
    this.equippedCharm_35 = false;
    this.charmCost_35 = 3;
    this.newCharm_35 = true;
    this.gotCharm_36 = false;
    this.equippedCharm_36 = false;
    this.charmCost_36 = 5;
    this.newCharm_36 = true;
    this.gotCharm_37 = false;
    this.equippedCharm_37 = false;
    this.charmCost_37 = 1;
    this.newCharm_37 = false;
    this.gotCharm_38 = false;
    this.equippedCharm_38 = false;
    this.charmCost_38 = 3;
    this.newCharm_38 = false;
    this.gotCharm_39 = false;
    this.equippedCharm_39 = false;
    this.charmCost_39 = 2;
    this.newCharm_39 = false;
    this.gotCharm_40 = false;
    this.equippedCharm_40 = false;
    this.charmCost_40 = 2;
    this.newCharm_40 = false;
    this.fragileHealth_unbreakable = false;
    this.fragileGreed_unbreakable = false;
    this.fragileStrength_unbreakable = false;
    this.royalCharmState = 0;
    this.hasJournal = false;
    this.lastJournalItem = 0;
    this.killedDummy = false;
    this.killsDummy = 0;
    this.newDataDummy = false;
    this.seenJournalMsg = false;
    this.seenHunterMsg = false;
    this.fillJournal = false;
    this.journalEntriesCompleted = 0;
    this.journalNotesCompleted = 0;
    this.journalEntriesTotal = 0;
    this.killedCrawler = true;
    this.killsCrawler = 0;
    this.newDataCrawler = false;
    this.killedBuzzer = false;
    this.killsBuzzer = 45;
    this.newDataBuzzer = false;
    this.killedBouncer = false;
    this.killsBouncer = 25;
    this.newDataBouncer = false;
    this.killedClimber = false;
    this.killsClimber = 30;
    this.newDataClimber = false;
    this.killedHopper = false;
    this.killsHopper = 25;
    this.newDataHopper = false;
    this.killedWorm = false;
    this.killsWorm = 10;
    this.newDataWorm = false;
    this.killedSpitter = false;
    this.killsSpitter = 20;
    this.newDataSpitter = false;
    this.killedHatcher = false;
    this.killsHatcher = 15;
    this.newDataHatcher = false;
    this.killedHatchling = false;
    this.killsHatchling = 30;
    this.newDataHatchling = false;
    this.killedZombieRunner = false;
    this.killsZombieRunner = 35;
    this.newDataZombieRunner = false;
    this.killedZombieHornhead = false;
    this.killsZombieHornhead = 35;
    this.newDataZombieHornhead = false;
    this.killedZombieLeaper = false;
    this.killsZombieLeaper = 35;
    this.newDataZombieLeaper = false;
    this.killedZombieBarger = false;
    this.killsZombieBarger = 35;
    this.newDataZombieBarger = false;
    this.killedZombieShield = false;
    this.killsZombieShield = 10;
    this.newDataZombieShield = false;
    this.killedZombieGuard = false;
    this.killsZombieGuard = 6;
    this.newDataZombieGuard = false;
    this.killedBigBuzzer = false;
    this.killsBigBuzzer = 2;
    this.newDataBigBuzzer = false;
    this.killedBigFly = false;
    this.killsBigFly = 3;
    this.newDataBigFly = false;
    this.killedMawlek = false;
    this.killsMawlek = 1;
    this.newDataMawlek = false;
    this.killedFalseKnight = false;
    this.killsFalseKnight = 1;
    this.newDataFalseKnight = false;
    this.killedRoller = false;
    this.killsRoller = 20;
    this.newDataRoller = false;
    this.killedBlocker = false;
    this.killsBlocker = 1;
    this.newDataBlocker = false;
    this.killedPrayerSlug = false;
    this.killsPrayerSlug = 2;
    this.newDataPrayerSlug = false;
    this.killedMenderBug = false;
    this.killsMenderBug = 1;
    this.newDataMenderBug = false;
    this.killedMossmanRunner = false;
    this.killsMossmanRunner = 25;
    this.newDataMossmanRunner = false;
    this.killedMossmanShaker = false;
    this.killsMossmanShaker = 25;
    this.newDataMossmanShaker = false;
    this.killedMosquito = false;
    this.killsMosquito = 25;
    this.newDataMosquito = false;
    this.killedBlobFlyer = false;
    this.killsBlobFlyer = 20;
    this.newDataBlobFlyer = false;
    this.killedFungifiedZombie = false;
    this.killsFungifiedZombie = 10;
    this.newDataFungifiedZombie = false;
    this.killedPlantShooter = false;
    this.killsPlantShooter = 15;
    this.newDataPlantShooter = false;
    this.killedMossCharger = false;
    this.killsMossCharger = 15;
    this.newDataMossCharger = false;
    this.killedMegaMossCharger = false;
    this.killsMegaMossCharger = 1;
    this.newDataMegaMossCharger = false;
    this.killedSnapperTrap = false;
    this.killsSnapperTrap = 15;
    this.newDataSnapperTrap = false;
    this.killedMossKnight = false;
    this.killsMossKnight = 8;
    this.newDataMossKnight = false;
    this.killedGrassHopper = false;
    this.killsGrassHopper = 15;
    this.newDataGrassHopper = false;
    this.killedAcidFlyer = false;
    this.killsAcidFlyer = 8;
    this.newDataAcidFlyer = false;
    this.killedAcidWalker = false;
    this.killsAcidWalker = 8;
    this.newDataAcidWalker = false;
    this.killedMossFlyer = false;
    this.killsMossFlyer = 25;
    this.newDataMossFlyer = false;
    this.killedMossKnightFat = false;
    this.killsMossKnightFat = 10;
    this.newDataMossKnightFat = false;
    this.killedMossWalker = false;
    this.killsMossWalker = 30;
    this.newDataMossWalker = false;
    this.killedInfectedKnight = false;
    this.killsInfectedKnight = 1;
    this.newDataInfectedKnight = false;
    this.killedLazyFlyer = false;
    this.killsLazyFlyer = 1;
    this.newDataLazyFlyer = false;
    this.killedZapBug = false;
    this.killsZapBug = 1;
    this.newDataZapBug = false;
    this.killedJellyfish = false;
    this.killsJellyfish = 12;
    this.newDataJellyfish = false;
    this.killedJellyCrawler = false;
    this.killsJellyCrawler = 20;
    this.newDataJellyCrawler = false;
    this.killedMegaJellyfish = false;
    this.killsMegaJellyfish = 1;
    this.newDataMegaJellyfish = false;
    this.killedFungoonBaby = false;
    this.killsFungoonBaby = 30;
    this.newDataFungoonBaby = false;
    this.killedMushroomTurret = false;
    this.killsMushroomTurret = 20;
    this.newDataMushroomTurret = false;
    this.killedMantis = false;
    this.killsMantis = 25;
    this.newDataMantis = false;
    this.killedMushroomRoller = false;
    this.killsMushroomRoller = 20;
    this.newDataMushroomRoller = false;
    this.killedMushroomBrawler = false;
    this.killsMushroomBrawler = 8;
    this.newDataMushroomBrawler = false;
    this.killedMushroomBaby = false;
    this.killsMushroomBaby = 20;
    this.newDataMushroomBaby = false;
    this.killedMantisFlyerChild = false;
    this.killsMantisFlyerChild = 25;
    this.newDataMantisFlyerChild = false;
    this.killedFungusFlyer = false;
    this.killsFungusFlyer = 20;
    this.newDataFungusFlyer = false;
    this.killedFungCrawler = false;
    this.killsFungCrawler = 15;
    this.newDataFungCrawler = false;
    this.killedMantisLord = false;
    this.killsMantisLord = 1;
    this.newDataMantisLord = false;
    this.killedBlackKnight = false;
    this.killsBlackKnight = 10;
    this.newDataBlackKnight = false;
    this.killedElectricMage = false;
    this.killsElectricMage = 6;
    this.newDataElectricMage = false;
    this.killedMage = false;
    this.killsMage = 20;
    this.newDataMage = false;
    this.killedMageKnight = false;
    this.killsMageKnight = 2;
    this.newDataMageKnight = false;
    this.killedRoyalDandy = false;
    this.killsRoyalDandy = 25;
    this.newDataRoyalDandy = false;
    this.killedRoyalCoward = false;
    this.killsRoyalCoward = 25;
    this.newDataRoyalCoward = false;
    this.killedRoyalPlumper = false;
    this.killsRoyalPlumper = 25;
    this.newDataRoyalPlumper = false;
    this.killedFlyingSentrySword = false;
    this.killsFlyingSentrySword = 30;
    this.newDataFlyingSentrySword = false;
    this.killedFlyingSentryJavelin = false;
    this.killsFlyingSentryJavelin = 25;
    this.newDataFlyingSentryJavelin = false;
    this.killedSentry = false;
    this.killsSentry = 25;
    this.newDataSentry = false;
    this.killedSentryFat = false;
    this.killsSentryFat = 20;
    this.newDataSentryFat = false;
    this.killedMageBlob = false;
    this.killsMageBlob = 25;
    this.newDataMageBlob = false;
    this.killedGreatShieldZombie = false;
    this.killsGreatShieldZombie = 10;
    this.newDataGreatShieldZombie = false;
    this.killedJarCollector = false;
    this.killsJarCollector = 1;
    this.newDataJarCollector = false;
    this.killedMageBalloon = false;
    this.killsMageBalloon = 15;
    this.newDataMageBalloon = false;
    this.killedMageLord = false;
    this.killsMageLord = 1;
    this.newDataMageLord = false;
    this.killedGorgeousHusk = false;
    this.killsGorgeousHusk = 1;
    this.newDataGorgeousHusk = false;
    this.killedFlipHopper = false;
    this.killsFlipHopper = 20;
    this.newDataFlipHopper = false;
    this.killedFlukeman = false;
    this.killsFlukeman = 20;
    this.newDataFlukeman = false;
    this.killedInflater = false;
    this.killsInflater = 20;
    this.newDataInflater = false;
    this.killedFlukefly = false;
    this.killsFlukefly = 15;
    this.newDataFlukefly = false;
    this.killedFlukeMother = false;
    this.killsFlukeMother = 1;
    this.newDataFlukeMother = false;
    this.killedDungDefender = false;
    this.killsDungDefender = 1;
    this.newDataDungDefender = false;
    this.killedCrystalCrawler = false;
    this.killsCrystalCrawler = 15;
    this.newDataCrystalCrawler = false;
    this.killedCrystalFlyer = false;
    this.killsCrystalFlyer = 20;
    this.newDataCrystalFlyer = false;
    this.killedLaserBug = false;
    this.killsLaserBug = 15;
    this.newDataLaserBug = false;
    this.killedBeamMiner = false;
    this.killsBeamMiner = 15;
    this.newDataBeamMiner = false;
    this.killedZombieMiner = false;
    this.killsZombieMiner = 20;
    this.newDataZombieMiner = false;
    this.killedMegaBeamMiner = false;
    this.killsMegaBeamMiner = 2;
    this.newDataMegaBeamMiner = false;
    this.killedMinesCrawler = false;
    this.killsMinesCrawler = 15;
    this.newDataMinesCrawler = false;
    this.killedAngryBuzzer = false;
    this.killsAngryBuzzer = 15;
    this.newDataAngryBuzzer = false;
    this.killedBurstingBouncer = false;
    this.killsBurstingBouncer = 15;
    this.newDataBurstingBouncer = false;
    this.killedBurstingZombie = false;
    this.killsBurstingZombie = 15;
    this.newDataBurstingZombie = false;
    this.killedSpittingZombie = false;
    this.killsSpittingZombie = 15;
    this.newDataSpittingZombie = false;
    this.killedBabyCentipede = false;
    this.killsBabyCentipede = 35;
    this.newDataBabyCentipede = false;
    this.killedBigCentipede = false;
    this.killsBigCentipede = 10;
    this.newDataBigCentipede = false;
    this.killedCentipedeHatcher = false;
    this.killsCentipedeHatcher = 15;
    this.newDataCentipedeHatcher = false;
    this.killedLesserMawlek = false;
    this.killsLesserMawlek = 10;
    this.newDataLesserMawlek = false;
    this.killedSlashSpider = false;
    this.killsSlashSpider = 15;
    this.newDataSlashSpider = false;
    this.killedSpiderCorpse = false;
    this.killsSpiderCorpse = 15;
    this.newDataSpiderCorpse = false;
    this.killedShootSpider = false;
    this.killsShootSpider = 20;
    this.newDataShootSpider = false;
    this.killedMiniSpider = false;
    this.killsMiniSpider = 25;
    this.newDataMiniSpider = false;
    this.killedSpiderFlyer = false;
    this.killsSpiderFlyer = 20;
    this.newDataSpiderFlyer = false;
    this.killedMimicSpider = false;
    this.killsMimicSpider = 1;
    this.newDataMimicSpider = false;
    this.killedBeeHatchling = false;
    this.killsBeeHatchling = 30;
    this.newDataBeeHatchling = false;
    this.killedBeeStinger = false;
    this.killsBeeStinger = 15;
    this.newDataBeeStinger = false;
    this.killedBigBee = false;
    this.killsBigBee = 12;
    this.newDataBigBee = false;
    this.killedHiveKnight = false;
    this.killsHiveKnight = 1;
    this.newDataHiveKnight = false;
    this.killedBlowFly = false;
    this.killsBlowFly = 20;
    this.newDataBlowFly = false;
    this.killedCeilingDropper = false;
    this.killsCeilingDropper = 15;
    this.newDataCeilingDropper = false;
    this.killedGiantHopper = false;
    this.killsGiantHopper = 10;
    this.newDataGiantHopper = false;
    this.killedGrubMimic = false;
    this.killsGrubMimic = 5;
    this.newDataGrubMimic = false;
    this.killedMawlekTurret = false;
    this.killsMawlekTurret = 10;
    this.newDataMawlekTurret = false;
    this.killedOrangeScuttler = false;
    this.killsOrangeScuttler = 20;
    this.newDataOrangeScuttler = false;
    this.killedHealthScuttler = false;
    this.killsHealthScuttler = 10;
    this.newDataHealthScuttler = false;
    this.killedPigeon = false;
    this.killsPigeon = 15;
    this.newDataPigeon = false;
    this.killedZombieHive = false;
    this.killsZombieHive = 10;
    this.newDataZombieHive = false;
    this.killedDreamGuard = false;
    this.killsDreamGuard = 20;
    this.newDataDreamGuard = false;
    this.killedHornet = false;
    this.killsHornet = 2;
    this.newDataHornet = false;
    this.killedAbyssCrawler = false;
    this.killsAbyssCrawler = 20;
    this.newDataAbyssCrawler = false;
    this.killedSuperSpitter = false;
    this.killsSuperSpitter = 25;
    this.newDataSuperSpitter = false;
    this.killedSibling = false;
    this.killsSibling = 25;
    this.newDataSibling = false;
    this.killedPalaceFly = false;
    this.killsPalaceFly = 10;
    this.newDataPalaceFly = false;
    this.killedEggSac = false;
    this.killsEggSac = 5;
    this.newDataEggSac = false;
    this.killedMummy = false;
    this.killsMummy = 10;
    this.newDataMummy = false;
    this.killedOrangeBalloon = false;
    this.killsOrangeBalloon = 10;
    this.newDataOrangeBalloon = false;
    this.killedAbyssTendril = false;
    this.killsAbyssTendril = 10;
    this.newDataAbyssTendril = false;
    this.killedHeavyMantis = false;
    this.killsHeavyMantis = 15;
    this.newDataHeavyMantis = false;
    this.killedTraitorLord = false;
    this.killsTraitorLord = 1;
    this.newDataTraitorLord = false;
    this.killedMantisHeavyFlyer = false;
    this.killsMantisHeavyFlyer = 16 /*0x10*/;
    this.newDataMantisHeavyFlyer = false;
    this.killedGardenZombie = false;
    this.killsGardenZombie = 20;
    this.newDataGardenZombie = false;
    this.killedRoyalGuard = false;
    this.killsRoyalGuard = 2;
    this.newDataRoyalGuard = false;
    this.killedWhiteRoyal = false;
    this.killsWhiteRoyal = 10;
    this.newDataWhiteRoyal = false;
    this.killedOblobble = false;
    this.killsOblobble = 3;
    this.newDataOblobble = false;
    this.killedZote = false;
    this.killsZote = 1;
    this.newDataZote = false;
    this.killedBlobble = false;
    this.killsBlobble = 15;
    this.newDataBlobble = false;
    this.killedColMosquito = false;
    this.killsColMosquito = 15;
    this.newDataColMosquito = false;
    this.killedColRoller = false;
    this.killsColRoller = 20;
    this.newDataColRoller = false;
    this.killedColFlyingSentry = false;
    this.killsColFlyingSentry = 25;
    this.newDataColFlyingSentry = false;
    this.killedColMiner = false;
    this.killsColMiner = 25;
    this.newDataColMiner = false;
    this.killedColShield = false;
    this.killsColShield = 25;
    this.newDataColShield = false;
    this.killedColWorm = false;
    this.killsColWorm = 20;
    this.newDataColWorm = false;
    this.killedColHopper = false;
    this.killsColHopper = 15;
    this.newDataColHopper = false;
    this.killedLobsterLancer = false;
    this.killsLobsterLancer = 1;
    this.newDataLobsterLancer = false;
    this.killedGhostAladar = false;
    this.killsGhostAladar = 1;
    this.newDataGhostAladar = false;
    this.killedGhostXero = false;
    this.killsGhostXero = 1;
    this.newDataGhostXero = false;
    this.killedGhostHu = false;
    this.killsGhostHu = 1;
    this.newDataGhostHu = false;
    this.killedGhostMarmu = false;
    this.killsGhostMarmu = 1;
    this.newDataGhostMarmu = false;
    this.killedGhostNoEyes = false;
    this.killsGhostNoEyes = 1;
    this.newDataGhostNoEyes = false;
    this.killedGhostMarkoth = false;
    this.killsGhostMarkoth = 1;
    this.newDataGhostMarkoth = false;
    this.killedGhostGalien = false;
    this.killsGhostGalien = 1;
    this.newDataGhostGalien = false;
    this.killedWhiteDefender = false;
    this.killsWhiteDefender = 1;
    this.newDataWhiteDefender = false;
    this.killedGreyPrince = false;
    this.killsGreyPrince = 1;
    this.newDataGreyPrince = false;
    this.killedZotelingBalloon = false;
    this.killsZotelingBalloon = 1;
    this.newDataZotelingBalloon = false;
    this.killedZotelingHopper = false;
    this.killsZotelingHopper = 1;
    this.newDataZotelingHopper = false;
    this.killedZotelingBuzzer = false;
    this.killsZotelingBuzzer = 1;
    this.newDataZotelingBuzzer = false;
    this.killedHollowKnight = false;
    this.killsHollowKnight = 1;
    this.newDataHollowKnight = false;
    this.killedFinalBoss = false;
    this.killsFinalBoss = 1;
    this.newDataFinalBoss = false;
    this.killedHunterMark = false;
    this.killsHunterMark = 1;
    this.newDataHunterMark = false;
    this.killedFlameBearerSmall = false;
    this.killsFlameBearerSmall = 3;
    this.newDataFlameBearerSmall = false;
    this.killedFlameBearerMed = false;
    this.killsFlameBearerMed = 4;
    this.newDataFlameBearerMed = false;
    this.killedFlameBearerLarge = false;
    this.killsFlameBearerLarge = 5;
    this.newDataFlameBearerLarge = false;
    this.killedGrimm = false;
    this.killsGrimm = 1;
    this.newDataGrimm = false;
    this.killedNightmareGrimm = false;
    this.killsNightmareGrimm = 1;
    this.newDataNightmareGrimm = false;
    this.killedBindingSeal = false;
    this.killsBindingSeal = 1;
    this.newDataBindingSeal = false;
    this.killedFatFluke = false;
    this.killsFatFluke = 8;
    this.newDataFatFluke = false;
    this.killedPaleLurker = false;
    this.killsPaleLurker = 1;
    this.newDataPaleLurker = false;
    this.killedNailBros = false;
    this.killsNailBros = 1;
    this.newDataNailBros = false;
    this.killedPaintmaster = false;
    this.killsPaintmaster = 1;
    this.newDataPaintmaster = false;
    this.killedNailsage = false;
    this.killsNailsage = 1;
    this.newDataNailsage = false;
    this.killedHollowKnightPrime = false;
    this.killsHollowKnightPrime = 1;
    this.newDataHollowKnightPrime = false;
    this.killedGodseekerMask = false;
    this.killsGodseekerMask = 1;
    this.newDataGodseekerMask = false;
    this.killedVoidIdol_1 = false;
    this.killsVoidIdol_1 = 1;
    this.newDataVoidIdol_1 = false;
    this.killedVoidIdol_2 = false;
    this.killsVoidIdol_2 = 1;
    this.newDataVoidIdol_2 = false;
    this.killedVoidIdol_3 = false;
    this.killsVoidIdol_3 = 1;
    this.newDataVoidIdol_3 = false;
    this.grubsCollected = 0;
    this.grubRewards = 0;
    this.finalGrubRewardCollected = false;
    this.fatGrubKing = false;
    this.falseKnightDefeated = false;
    this.falseKnightDreamDefeated = false;
    this.falseKnightOrbsCollected = false;
    this.mawlekDefeated = false;
    this.giantBuzzerDefeated = false;
    this.giantFlyDefeated = false;
    this.blocker1Defeated = false;
    this.blocker2Defeated = false;
    this.hornet1Defeated = false;
    this.collectorDefeated = false;
    this.hornetOutskirtsDefeated = false;
    this.mageLordDreamDefeated = false;
    this.mageLordOrbsCollected = false;
    this.infectedKnightDreamDefeated = false;
    this.infectedKnightOrbsCollected = false;
    this.whiteDefenderDefeated = false;
    this.whiteDefenderOrbsCollected = false;
    this.whiteDefenderDefeats = 0;
    this.greyPrinceDefeats = 0;
    this.greyPrinceDefeated = false;
    this.greyPrinceOrbsCollected = false;
    this.aladarSlugDefeated = 0;
    this.xeroDefeated = 0;
    this.elderHuDefeated = 0;
    this.mumCaterpillarDefeated = 0;
    this.noEyesDefeated = 0;
    this.markothDefeated = 0;
    this.galienDefeated = 0;
    this.XERO_encountered = false;
    this.ALADAR_encountered = false;
    this.HU_encountered = false;
    this.MUMCAT_encountered = false;
    this.NOEYES_encountered = false;
    this.MARKOTH_encountered = false;
    this.GALIEN_encountered = false;
    this.xeroPinned = false;
    this.aladarPinned = false;
    this.huPinned = false;
    this.mumCaterpillarPinned = false;
    this.noEyesPinned = false;
    this.markothPinned = false;
    this.galienPinned = false;
    this.currentInvPane = 0;
    this.showGeoUI = false;
    this.showHealthUI = false;
    this.promptFocus = false;
    this.seenFocusTablet = false;
    this.seenDreamNailPrompt = false;
    this.isFirstGame = true;
    this.enteredTutorialFirstTime = false;
    this.isInvincible = false;
    this.infiniteAirJump = false;
    this.invinciTest = false;
    this.hazardRespawnLocation = Vector3.zero;
    this.currentArea = 0;
    this.visitedDirtmouth = false;
    this.visitedCrossroads = false;
    this.visitedGreenpath = false;
    this.visitedFungus = false;
    this.visitedHive = false;
    this.visitedCrossroadsInfected = false;
    this.visitedRuins = false;
    this.visitedMines = false;
    this.visitedRoyalGardens = false;
    this.visitedFogCanyon = false;
    this.visitedDeepnest = false;
    this.visitedRestingGrounds = false;
    this.visitedWaterways = false;
    this.visitedAbyss = false;
    this.visitedOutskirts = false;
    this.visitedWhitePalace = false;
    this.visitedCliffs = false;
    this.visitedAbyssLower = false;
    this.visitedGodhome = false;
    this.visitedMines10 = false;
    this.scenesVisited = new List<string>();
    this.scenesMapped = new List<string>();
    this.scenesMapped.Add("Cinematic_Stag_travel");
    this.scenesMapped.Add("Room_Town_Stag_Station");
    this.scenesMapped.Add("Room_Charm_Shop");
    this.scenesMapped.Add("Room_Mender_House");
    this.scenesMapped.Add("Room_mapper");
    this.scenesMapped.Add("Room_nailmaster");
    this.scenesMapped.Add("Room_nailmaster_02");
    this.scenesMapped.Add("Room_nailmaster_03");
    this.scenesMapped.Add("Room_shop");
    this.scenesMapped.Add("Room_nailsmith");
    this.scenesMapped.Add("Room_temple");
    this.scenesMapped.Add("Room_ruinhouse");
    this.scenesMapped.Add("Room_Mansion");
    this.scenesMapped.Add("Room_Tram");
    this.scenesMapped.Add("Room_Tram_RG");
    this.scenesMapped.Add("Room_Bretta");
    this.scenesMapped.Add("Room_Fungus_Shaman");
    this.scenesMapped.Add("Room_Ouiji");
    this.scenesMapped.Add("Room_Jinn");
    this.scenesMapped.Add("Room_Colosseum_01");
    this.scenesMapped.Add("Room_Colosseum_02");
    this.scenesMapped.Add("Room_Colosseum_03");
    this.scenesMapped.Add("Room_Colosseum_Bronze");
    this.scenesMapped.Add("Room_Colosseum_Silver");
    this.scenesMapped.Add("Room_Colosseum_Gold");
    this.scenesMapped.Add("Room_Slug_Shrine");
    this.scenesMapped.Add("Crossroads_ShamanTemple");
    this.scenesMapped.Add("Ruins_House_01");
    this.scenesMapped.Add("Ruins_House_02");
    this.scenesMapped.Add("Ruins_House_03");
    this.scenesMapped.Add("Fungus1_35");
    this.scenesMapped.Add("Fungus1_36");
    this.scenesMapped.Add("Fungus3_archive");
    this.scenesMapped.Add("Fungus3_archive_02");
    this.scenesMapped.Add("Cliffs_03");
    this.scenesMapped.Add("RestingGrounds_07");
    this.scenesMapped.Add("Deepnest_45_v02");
    this.scenesMapped.Add("Deepnest_Spider_Town");
    this.scenesMapped.Add("Room_spider_small");
    this.scenesMapped.Add("Room_Wyrm");
    this.scenesMapped.Add("Abyss_Lighthouse_room");
    this.scenesMapped.Add("Room_Queen");
    this.scenesMapped.Add("White_Palace_01");
    this.scenesMapped.Add("White_Palace_02");
    this.scenesMapped.Add("White_Palace_03_hub");
    this.scenesMapped.Add("White_Palace_04");
    this.scenesMapped.Add("White_Palace_05");
    this.scenesMapped.Add("White_Palace_06");
    this.scenesMapped.Add("White_Palace_07");
    this.scenesMapped.Add("White_Palace_08");
    this.scenesMapped.Add("White_Palace_09");
    this.scenesMapped.Add("White_Palace_11");
    this.scenesMapped.Add("White_Palace_12");
    this.scenesMapped.Add("White_Palace_13");
    this.scenesMapped.Add("White_Palace_14");
    this.scenesMapped.Add("White_Palace_15");
    this.scenesMapped.Add("White_Palace_16");
    this.scenesMapped.Add("Dream_Nailcollection");
    this.scenesMapped.Add("Dream_01_False_Knight");
    this.scenesMapped.Add("Dream_03_Infected_Knight");
    this.scenesMapped.Add("Dream_02_Mage_Lord");
    this.scenesMapped.Add("Dream_Guardian");
    this.scenesMapped.Add("Dream_Guardian_Hegemol");
    this.scenesMapped.Add("Dream_Guardian_Lurien");
    this.scenesMapped.Add("Dream_Guardian_Monomon");
    this.scenesMapped.Add("Cutscene_Boss_Door");
    this.scenesMapped.Add("Dream_Backer_Shrine");
    this.scenesMapped.Add("Dream_Room_Believer_Shrine");
    this.scenesMapped.Add("Dream_Abyss");
    this.scenesMapped.Add("Dream_Final_Boss");
    this.scenesMapped.Add("Room_Final_Boss_Atrium");
    this.scenesMapped.Add("Room_Final_Boss_Core");
    this.scenesMapped.Add("Cinematic_Ending_A");
    this.scenesMapped.Add("Cinematic_Ending_B");
    this.scenesMapped.Add("Cinematic_Ending_C");
    this.scenesMapped.Add("Cinematic_Ending_D");
    this.scenesMapped.Add("Cinematic_Ending_E");
    this.scenesMapped.Add("End_Credits");
    this.scenesMapped.Add("Cinematic_MrMushroom");
    this.scenesMapped.Add("End_Game_Completion");
    this.scenesMapped.Add("PermaDeath");
    this.scenesMapped.Add("PermaDeath_Unlock");
    this.scenesMapped.Add("Deepnest_East_17");
    this.scenesEncounteredBench = new List<string>();
    this.scenesEncounteredCocoon = new List<string>();
    this.scenesGrubRescued = new List<string>();
    this.scenesFlameCollected = new List<string>();
    this.scenesEncounteredDreamPlant = new List<string>();
    this.scenesEncounteredDreamPlantC = new List<string>();
    this.hasMap = false;
    this.mapAllRooms = false;
    this.atMapPrompt = false;
    this.mapDirtmouth = true;
    this.mapCrossroads = false;
    this.mapGreenpath = false;
    this.mapFogCanyon = false;
    this.mapRoyalGardens = false;
    this.mapFungalWastes = false;
    this.mapCity = false;
    this.mapWaterways = false;
    this.mapMines = false;
    this.mapDeepnest = false;
    this.mapCliffs = false;
    this.mapOutskirts = false;
    this.mapRestingGrounds = false;
    this.mapAbyss = false;
    this.hasPin = false;
    this.hasPinBench = false;
    this.hasPinCocoon = false;
    this.hasPinDreamPlant = false;
    this.hasPinGuardian = false;
    this.hasPinBlackEgg = false;
    this.hasPinShop = false;
    this.hasPinSpa = false;
    this.hasPinStag = false;
    this.hasPinTram = false;
    this.hasPinGhost = false;
    this.hasPinGrub = false;
    this.hasMarker = false;
    this.hasMarker_r = false;
    this.hasMarker_b = false;
    this.hasMarker_y = false;
    this.hasMarker_w = false;
    this.spareMarkers_r = 6;
    this.spareMarkers_b = 6;
    this.spareMarkers_y = 6;
    this.spareMarkers_w = 6;
    this.placedMarkers_r = new List<Vector3>();
    this.placedMarkers_b = new List<Vector3>();
    this.placedMarkers_y = new List<Vector3>();
    this.placedMarkers_w = new List<Vector3>();
    this.environmentType = 0;
    this.previousDarkness = 0;
    this.openedTramLower = false;
    this.openedTramRestingGrounds = false;
    this.tramLowerPosition = 0;
    this.tramRestingGroundsPosition = 0;
    this.mineLiftOpened = false;
    this.menderDoorOpened = false;
    this.vesselFragStagNest = false;
    this.shamanPillar = false;
    this.crossroadsMawlekWall = false;
    this.eggTempleVisited = false;
    this.crossroadsInfected = false;
    this.falseKnightFirstPlop = false;
    this.falseKnightWallRepaired = false;
    this.falseKnightWallBroken = false;
    this.falseKnightGhostDeparted = false;
    this.spaBugsEncountered = false;
    this.hornheadVinePlat = false;
    this.infectedKnightEncountered = false;
    this.megaMossChargerEncountered = false;
    this.megaMossChargerDefeated = false;
    this.dreamerScene1 = false;
    this.slugEncounterComplete = false;
    this.defeatedDoubleBlockers = false;
    this.oneWayArchive = false;
    this.defeatedMegaJelly = false;
    this.summonedMonomon = false;
    this.sawWoundedQuirrel = false;
    this.encounteredMegaJelly = false;
    this.defeatedMantisLords = false;
    this.encounteredGatekeeper = false;
    this.deepnestWall = false;
    this.queensStationNonDisplay = false;
    this.cityBridge1 = false;
    this.cityBridge2 = false;
    this.cityLift1 = false;
    this.cityLift1_isUp = false;
    this.liftArrival = false;
    this.openedMageDoor_v2 = false;
    this.brokenMageWindow = false;
    this.brokenMageWindowGlass = false;
    this.mageLordEncountered = false;
    this.mageLordEncountered_2 = false;
    this.mageLordDefeated = false;
    this.ruins1_5_tripleDoor = false;
    this.openedWaterwaysManhole = false;
    this.openedCityGate = false;
    this.cityGateClosed = false;
    this.bathHouseOpened = false;
    this.bathHouseWall = false;
    this.cityLift2 = true;
    this.cityLift2_isUp = false;
    this.city2_sewerDoor = false;
    this.openedLoveDoor = false;
    this.watcherChandelier = false;
    this.completedQuakeArea = false;
    this.kingsStationNonDisplay = false;
    this.tollBenchCity = false;
    this.waterwaysGate = false;
    this.defeatedDungDefender = false;
    this.dungDefenderEncounterReady = false;
    this.flukeMotherEncountered = false;
    this.flukeMotherDefeated = false;
    this.waterwaysAcidDrained = false;
    this.dungDefenderWallBroken = false;
    this.dungDefenderSleeping = false;
    this.defeatedMegaBeamMiner = false;
    this.defeatedMegaBeamMiner2 = false;
    this.brokeMinersWall = false;
    this.encounteredMimicSpider = false;
    this.steppedBeyondBridge = false;
    this.deepnestBridgeCollapsed = false;
    this.spiderCapture = false;
    this.deepnest26b_switch = false;
    this.openedRestingGrounds02 = false;
    this.restingGroundsCryptWall = false;
    this.dreamNailConvo = false;
    this.gladeGhostsKilled = 0;
    this.openedGardensStagStation = false;
    this.extendedGramophone = false;
    this.tollBenchQueensGardens = false;
    this.blizzardEnded = false;
    this.encounteredHornet = false;
    this.savedByHornet = false;
    this.outskirtsWall = false;
    this.abyssGateOpened = false;
    this.abyssLighthouse = false;
    this.blueVineDoor = false;
    this.gotShadeCharm = false;
    this.tollBenchAbyss = false;
    this.fountainGeo = 0;
    this.fountainVesselSummoned = false;
    this.openedBlackEggPath = false;
    this.enteredDreamWorld = false;
    this.duskKnightDefeated = false;
    this.whitePalaceOrb_1 = false;
    this.whitePalaceOrb_2 = false;
    this.whitePalaceOrb_3 = false;
    this.whitePalace05_lever = false;
    this.whitePalaceMidWarp = false;
    this.whitePalaceSecretRoomVisited = false;
    this.tramOpenedDeepnest = false;
    this.tramOpenedCrossroads = false;
    this.openedBlackEggDoor = false;
    this.unchainedHollowKnight = false;
    this.flamesCollected = 0;
    this.flamesRequired = 3;
    this.nightmareLanternAppeared = false;
    this.nightmareLanternLit = false;
    this.troupeInTown = false;
    this.divineInTown = false;
    this.grimmChildLevel = 1;
    this.elderbugConvoGrimm = false;
    this.slyConvoGrimm = false;
    this.iseldaConvoGrimm = false;
    this.midwifeWeaverlingConvo = false;
    this.metGrimm = false;
    this.foughtGrimm = false;
    this.metBrum = false;
    this.defeatedNightmareGrimm = false;
    this.grimmchildAwoken = false;
    this.gotBrummsFlame = false;
    this.brummBrokeBrazier = false;
    this.destroyedNightmareLantern = false;
    this.gotGrimmNotch = false;
    this.nymmInTown = false;
    this.nymmSpoken = false;
    this.elderbugNymmConvo = false;
    this.slyNymmConvo = false;
    this.iseldaNymmConvo = false;
    this.elderbugTroupeLeftConvo = false;
    this.jijiGrimmConvo = false;
    this.nymmMissedEggOpen = false;
    this.elderbugBrettaLeft = false;
    this.metDivine = false;
    this.divineFinalConvo = false;
    this.gaveFragileHeart = false;
    this.gaveFragileGreed = false;
    this.gaveFragileStrength = false;
    this.pooedFragileHeart = false;
    this.pooedFragileGreed = false;
    this.pooedFragileStrength = false;
    this.divineEatenConvos = 0;
    this.completionPercentage = 0.0f;
    this.unlockedCompletionRate = false;
    this.disablePause = false;
    this.backerCredits = false;
    this.mapKeyPref = 0;
    this.playerStory = new List<string>();
    this.betaEnd = false;
    this.bossReturnEntryGate = "";
    this.bossDoorStateTier1 = BossSequenceDoor.Completion.None;
    this.bossDoorStateTier2 = BossSequenceDoor.Completion.None;
    this.bossDoorStateTier3 = BossSequenceDoor.Completion.None;
    this.bossDoorStateTier4 = BossSequenceDoor.Completion.None;
    this.bossDoorStateTier5 = BossSequenceDoor.Completion.None;
    this.bossStatueTargetLevel = -1;
    this.currentBossStatueCompletionKey = "";
    this.statueStateGruzMother = BossStatue.Completion.None;
    this.statueStateVengefly = BossStatue.Completion.None;
    this.statueStateBroodingMawlek = BossStatue.Completion.None;
    this.statueStateFalseKnight = BossStatue.Completion.None;
    this.statueStateFailedChampion = BossStatue.Completion.None;
    this.statueStateHornet1 = BossStatue.Completion.None;
    this.statueStateHornet2 = BossStatue.Completion.None;
    this.statueStateMegaMossCharger = BossStatue.Completion.None;
    this.statueStateMantisLords = BossStatue.Completion.None;
    this.statueStateOblobbles = BossStatue.Completion.None;
    this.statueStateGreyPrince = BossStatue.Completion.None;
    this.statueStateBrokenVessel = BossStatue.Completion.None;
    this.statueStateLostKin = BossStatue.Completion.None;
    this.statueStateNosk = BossStatue.Completion.None;
    this.statueStateFlukemarm = BossStatue.Completion.None;
    this.statueStateCollector = BossStatue.Completion.None;
    this.statueStateWatcherKnights = BossStatue.Completion.None;
    this.statueStateSoulMaster = BossStatue.Completion.None;
    this.statueStateSoulTyrant = BossStatue.Completion.None;
    this.statueStateGodTamer = BossStatue.Completion.None;
    this.statueStateCrystalGuardian1 = BossStatue.Completion.None;
    this.statueStateCrystalGuardian2 = BossStatue.Completion.None;
    this.statueStateUumuu = BossStatue.Completion.None;
    this.statueStateDungDefender = BossStatue.Completion.None;
    this.statueStateWhiteDefender = BossStatue.Completion.None;
    this.statueStateHiveKnight = BossStatue.Completion.None;
    this.statueStateTraitorLord = BossStatue.Completion.None;
    this.statueStateGrimm = BossStatue.Completion.None;
    this.statueStateNightmareGrimm = BossStatue.Completion.None;
    this.statueStateHollowKnight = BossStatue.Completion.None;
    this.statueStateElderHu = BossStatue.Completion.None;
    this.statueStateGalien = BossStatue.Completion.None;
    this.statueStateMarkoth = BossStatue.Completion.None;
    this.statueStateMarmu = BossStatue.Completion.None;
    this.statueStateNoEyes = BossStatue.Completion.None;
    this.statueStateXero = BossStatue.Completion.None;
    this.statueStateGorb = BossStatue.Completion.None;
    this.statueStateRadiance = new BossStatue.Completion()
    {
      hasBeenSeen = true
    };
    this.statueStateSly = BossStatue.Completion.None;
    this.statueStateNailmasters = BossStatue.Completion.None;
    this.statueStateMageKnight = BossStatue.Completion.None;
    this.statueStatePaintmaster = BossStatue.Completion.None;
    this.statueStateZote = BossStatue.Completion.None;
    this.statueStateNoskHornet = BossStatue.Completion.None;
    this.statueStateMantisLordsExtra = BossStatue.Completion.None;
    this.godseekerUnlocked = false;
    this.currentBossSequence = (BossSequenceController.BossSequenceData) null;
    this.bossRushMode = false;
    this.bossDoorCageUnlocked = false;
    this.blueRoomDoorUnlocked = false;
    this.blueRoomActivated = false;
    this.finalBossDoorUnlocked = false;
    this.hasGodfinder = false;
    this.unlockedNewBossStatue = true;
    this.scaredFlukeHermitEncountered = false;
    this.scaredFlukeHermitReturned = false;
    this.enteredGGAtrium = false;
    this.extraFlowerAppear = false;
    this.givenGodseekerFlower = false;
    this.givenOroFlower = false;
    this.givenWhiteLadyFlower = false;
    this.givenEmilitiaFlower = false;
    this.unlockedBossScenes = new List<string>();
    this.queuedGodfinderIcon = false;
    this.godseekerSpokenAwake = false;
    this.nailsmithCorpseAppeared = false;
    this.godseekerWaterwaysSeenState = -1;
    this.godseekerWaterwaysSpoken1 = false;
    this.godseekerWaterwaysSpoken2 = false;
    this.godseekerWaterwaysSpoken3 = false;
    this.bossDoorEntranceTextSeen = -1;
    this.seenDoor4Finale = false;
    this.zoteStatueWallBroken = false;
    this.seenGGWastes = false;
    this.ordealAchieved = false;
  }

  public void AddGGPlayerDataOverrides()
  {
    this.bossRushMode = true;
    this.atBench = false;
    this.respawnScene = "GG_Entrance_Cutscene";
    this.respawnMarkerName = "Death Respawn Marker";
    this.mapZone = MapZone.GODS_GLORY;
    this.respawnType = 0;
    this.respawnFacingRight = true;
    this.hazardRespawnFacingRight = true;
    this.maxHealthBase = this.maxHealthCap;
    this.MPReserveMax = this.MPReserveCap;
    this.heartPieceMax = true;
    this.nailDamage = 21;
    this.honedNail = true;
    this.nailSmithUpgrades = 4;
    this.canDash = true;
    this.canShadowDash = true;
    this.hasDash = true;
    this.hasShadowDash = true;
    this.hasWalljump = true;
    this.hasDoubleJump = true;
    this.hasSuperDash = true;
    this.hasDreamNail = true;
    this.hasDreamGate = true;
    this.dreamOrbs = 1;
    this.hasNailArt = true;
    this.hasDashSlash = true;
    this.hasCyclone = true;
    this.hasUpwardSlash = true;
    this.hasSpell = true;
    this.shadeFireballLevel = 2;
    this.shadeQuakeLevel = 2;
    this.shadeScreamLevel = 2;
    this.fireballLevel = 2;
    this.quakeLevel = 2;
    this.screamLevel = 2;
    this.grimmChildLevel = 4;
    this.hasAcidArmour = true;
    this.hasLantern = true;
    this.hasCharm = true;
    this.charmSlots = 11;
    this.equippedCharm_36 = true;
    if (!this.equippedCharms.Contains(36))
      this.equippedCharms.Add(36);
    this.charmCost_36 = 0;
    this.fragileGreed_unbreakable = true;
    this.fragileHealth_unbreakable = true;
    this.fragileStrength_unbreakable = true;
    this.gotShadeCharm = true;
    this.hasGodfinder = true;
    this.greyPrinceDefeats = 1;
    this.greyPrinceDefeated = true;
    this.seenDoor4Finale = true;
    foreach (FieldInfo field in this.GetType().GetFields())
    {
      if (field.FieldType == typeof (BossSequenceDoor.Completion))
      {
        BossSequenceDoor.Completion completion = (BossSequenceDoor.Completion) field.GetValue((object) this) with
        {
          unlocked = true
        };
        field.SetValue((object) this, (object) completion);
      }
      else if (field.FieldType == typeof (BossStatue.Completion))
      {
        if (!field.Name.IsAny("statueStateRadiance"))
        {
          BossStatue.Completion completion = (BossStatue.Completion) field.GetValue((object) this) with
          {
            isUnlocked = true,
            hasBeenSeen = true
          };
          field.SetValue((object) this, (object) completion);
        }
      }
      else
      {
        switch (field.Name.Split('_')[0])
        {
          case "gotCharm":
            field.SetValue((object) this, (object) true);
            continue;
          case "newCharm":
            field.SetValue((object) this, (object) false);
            continue;
          default:
            continue;
        }
      }
    }
  }

  internal void SetBoolSwappedArgs(bool value, string name) => this.SetBool(name, value);

  internal void SetFloatSwappedArgs(float value, string name) => this.SetFloat(name, value);

  internal void SetIntSwappedArgs(int value, string name) => this.SetInt(name, value);

  internal void SetStringSwappedArgs(string value, string name) => this.SetString(name, value);

  internal void SetVector3SwappedArgs(Vector3 value, string name) => this.SetVector3(name, value);

  internal void SetVariableSwappedArgs<T0>(T0 value, string name)
  {
    this.SetVariable<T0>(name, value);
  }

  public void SetBoolInternal(string boolName, bool value)
  {
    ReflectionHelper.SetFieldSafe<PlayerData, bool>(this, boolName, value);
  }

  public bool GetBoolInternal(string boolName)
  {
    return ReflectionHelper.GetField<PlayerData, bool, bool?>(this, boolName).GetValueOrDefault();
  }

  public void SetIntInternal(string intName, int value)
  {
    ReflectionHelper.SetFieldSafe<PlayerData, int>(this, intName, value);
  }

  public int GetIntInternal(string intName)
  {
    return ReflectionHelper.GetField<PlayerData, int, int?>(this, intName) ?? -9999;
  }

  public void SetFloatInternal(string floatName, float value)
  {
    ReflectionHelper.SetFieldSafe<PlayerData, float>(this, floatName, value);
  }

  public float GetFloatInternal(string floatName)
  {
    return ReflectionHelper.GetField<PlayerData, float, float?>(this, floatName) ?? -9999f;
  }

  public void SetStringInternal(string stringName, string value)
  {
    ReflectionHelper.SetFieldSafe<PlayerData, string>(this, stringName, value);
  }

  public string GetStringInternal(string stringName)
  {
    return ReflectionHelper.GetField<PlayerData, string, string>(this, stringName) ?? " ";
  }

  public void SetVector3Internal(string vector3Name, Vector3 value)
  {
    ReflectionHelper.SetFieldSafe<PlayerData, Vector3>(this, vector3Name, value);
  }

  public Vector3 GetVector3Internal(string vector3Name)
  {
    return ReflectionHelper.GetField<PlayerData, Vector3, Vector3?>(this, vector3Name) ?? Vector3.zero;
  }

  public void SetVariableInternal<T>(string variableName, T value)
  {
    ReflectionHelper.SetFieldSafe<PlayerData, T>(this, variableName, value);
  }

  public T GetVariableInternal<T>(string variableName)
  {
    try
    {
      return ReflectionHelper.GetField<PlayerData, T, T>(this, variableName);
    }
    catch
    {
      return default (T);
    }
  }

  private void TakeHealthInternal(int amount)
  {
    if (amount > 0 && this.GetInt("health") == this.GetInt("maxHealth") && this.GetInt("health") != this.CurrentMaxHealth)
      this.SetInt("health", this.CurrentMaxHealth);
    if (this.GetInt("healthBlue") > 0)
    {
      int amount1 = amount - this.GetInt("healthBlue");
      this.SetBool("damagedBlue", true);
      this.SetInt("healthBlue", this.GetInt("healthBlue") - amount);
      if (this.GetInt("healthBlue") < 0)
        this.SetInt("healthBlue", 0);
      if (amount1 <= 0)
        return;
      this.TakeHealthInternal(amount1);
    }
    else
    {
      this.SetBool("damagedBlue", false);
      if (this.GetInt("health") - amount <= 0)
        this.SetInt("health", 0);
      else
        this.SetInt("health", this.GetInt("health") - amount);
    }
  }

  public void orig_UpdateBlueHealth()
  {
    this.SetIntSwappedArgs(0, "healthBlue");
    if (this.GetBool("equippedCharm_8"))
      this.SetIntSwappedArgs(this.GetInt("healthBlue") + 2, "healthBlue");
    if (!this.GetBool("equippedCharm_9"))
      return;
    this.SetIntSwappedArgs(this.GetInt("healthBlue") + 4, "healthBlue");
  }

  public void orig_AddHealth(int amount)
  {
    if (this.GetInt("health") + amount >= this.GetInt("maxHealth"))
      this.SetIntSwappedArgs(this.GetInt("maxHealth"), "health");
    else
      this.SetIntSwappedArgs(this.GetInt("health") + amount, "health");
    if (this.GetInt("health") < this.CurrentMaxHealth)
      return;
    this.SetIntSwappedArgs(this.GetInt("maxHealth"), "health");
  }

  private enum MapBools
  {
    MapDirtmouth,
    MapCrossroads,
    MapGreenpath,
    MapFogCanyon,
    MapRoyalGardens,
    MapFungalWastes,
    MapCity,
    MapWaterways,
    MapMines,
    MapDeepnest,
    MapCliffs,
    MapOutskirts,
    MapRestingGrounds,
    MapAbyss,
  }
}
