// Decompiled with JetBrains decompiler
// Type: WorldNavigation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
public static class WorldNavigation
{
  public static readonly WorldNavigation.SceneItem[] Scenes;

  static WorldNavigation()
  {
    WorldNavigation.SceneItem[] sceneItemArray = new WorldNavigation.SceneItem[376];
    WorldNavigation.SceneItem sceneItem1 = new WorldNavigation.SceneItem();
    sceneItem1.Path = "Assets/Scenes/Tutorial_01.unity";
    sceneItem1.Name = "Tutorial_01";
    sceneItem1.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "top2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[0] = sceneItem1;
    WorldNavigation.SceneItem sceneItem2 = new WorldNavigation.SceneItem();
    sceneItem2.Path = "Assets/Scenes/Town.unity";
    sceneItem2.Name = "Town";
    sceneItem2.Transitions = new WorldNavigation.TransitionItem[12]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_bretta"
      },
      new WorldNavigation.TransitionItem() { Name = "door_jiji" },
      new WorldNavigation.TransitionItem() { Name = "door_sly" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_station"
      },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_mapper"
      },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "room_divine"
      },
      new WorldNavigation.TransitionItem() { Name = "room_grimm" }
    };
    sceneItemArray[1] = sceneItem2;
    WorldNavigation.SceneItem sceneItem3 = new WorldNavigation.SceneItem();
    sceneItem3.Path = "Assets/Scenes/Room_Town_Stag_Station.unity";
    sceneItem3.Name = "Room_Town_Stag_Station";
    sceneItem3.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[2] = sceneItem3;
    WorldNavigation.SceneItem sceneItem4 = new WorldNavigation.SceneItem();
    sceneItem4.Path = "Assets/Scenes/Room_Charm_Shop.unity";
    sceneItem4.Name = "Room_Charm_Shop";
    sceneItem4.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[3] = sceneItem4;
    WorldNavigation.SceneItem sceneItem5 = new WorldNavigation.SceneItem();
    sceneItem5.Path = "Assets/Scenes/Room_Mender_House.unity";
    sceneItem5.Name = "Room_Mender_House";
    sceneItem5.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[4] = sceneItem5;
    WorldNavigation.SceneItem sceneItem6 = new WorldNavigation.SceneItem();
    sceneItem6.Path = "Assets/Scenes/Room_mapper.unity";
    sceneItem6.Name = "Room_mapper";
    sceneItem6.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[5] = sceneItem6;
    WorldNavigation.SceneItem sceneItem7 = new WorldNavigation.SceneItem();
    sceneItem7.Path = "Assets/Scenes/Room_nailmaster.unity";
    sceneItem7.Name = "Room_nailmaster";
    sceneItem7.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[6] = sceneItem7;
    WorldNavigation.SceneItem sceneItem8 = new WorldNavigation.SceneItem();
    sceneItem8.Path = "Assets/Scenes/Room_nailmaster_02.unity";
    sceneItem8.Name = "Room_nailmaster_02";
    sceneItem8.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[7] = sceneItem8;
    WorldNavigation.SceneItem sceneItem9 = new WorldNavigation.SceneItem();
    sceneItem9.Path = "Assets/Scenes/Room_nailmaster_03.unity";
    sceneItem9.Name = "Room_nailmaster_03";
    sceneItem9.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[8] = sceneItem9;
    WorldNavigation.SceneItem sceneItem10 = new WorldNavigation.SceneItem();
    sceneItem10.Path = "Assets/Scenes/Room_nailsmith.unity";
    sceneItem10.Name = "Room_nailsmith";
    sceneItem10.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[9] = sceneItem10;
    WorldNavigation.SceneItem sceneItem11 = new WorldNavigation.SceneItem();
    sceneItem11.Path = "Assets/Scenes/Room_shop.unity";
    sceneItem11.Name = "Room_shop";
    sceneItem11.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[10] = sceneItem11;
    WorldNavigation.SceneItem sceneItem12 = new WorldNavigation.SceneItem();
    sceneItem12.Path = "Assets/Scenes/Room_Sly_Storeroom.unity";
    sceneItem12.Name = "Room_Sly_Storeroom";
    sceneItem12.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[11] = sceneItem12;
    WorldNavigation.SceneItem sceneItem13 = new WorldNavigation.SceneItem();
    sceneItem13.Path = "Assets/Scenes/Room_temple.unity";
    sceneItem13.Name = "Room_temple";
    sceneItem13.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[12] = sceneItem13;
    WorldNavigation.SceneItem sceneItem14 = new WorldNavigation.SceneItem();
    sceneItem14.Path = "Assets/Scenes/Room_ruinhouse.unity";
    sceneItem14.Name = "Room_ruinhouse";
    sceneItem14.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[13] = sceneItem14;
    WorldNavigation.SceneItem sceneItem15 = new WorldNavigation.SceneItem();
    sceneItem15.Path = "Assets/Scenes/Room_Mask_Maker.unity";
    sceneItem15.Name = "Room_Mask_Maker";
    sceneItem15.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[14] = sceneItem15;
    WorldNavigation.SceneItem sceneItem16 = new WorldNavigation.SceneItem();
    sceneItem16.Path = "Assets/Scenes/Room_Mansion.unity";
    sceneItem16.Name = "Room_Mansion";
    sceneItem16.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[15] = sceneItem16;
    WorldNavigation.SceneItem sceneItem17 = new WorldNavigation.SceneItem();
    sceneItem17.Path = "Assets/Scenes/Room_Tram.unity";
    sceneItem17.Name = "Room_Tram";
    sceneItem17.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[16 /*0x10*/] = sceneItem17;
    WorldNavigation.SceneItem sceneItem18 = new WorldNavigation.SceneItem();
    sceneItem18.Path = "Assets/Scenes/Room_Tram_RG.unity";
    sceneItem18.Name = "Room_Tram_RG";
    sceneItem18.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[17] = sceneItem18;
    WorldNavigation.SceneItem sceneItem19 = new WorldNavigation.SceneItem();
    sceneItem19.Path = "Assets/Scenes/Room_Bretta.unity";
    sceneItem19.Name = "Room_Bretta";
    sceneItem19.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[18] = sceneItem19;
    WorldNavigation.SceneItem sceneItem20 = new WorldNavigation.SceneItem();
    sceneItem20.Path = "Assets/Scenes/Room_Bretta_Basement.unity";
    sceneItem20.Name = "Room_Bretta_Basement";
    sceneItem20.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[19] = sceneItem20;
    WorldNavigation.SceneItem sceneItem21 = new WorldNavigation.SceneItem();
    sceneItem21.Path = "Assets/Scenes/Room_Fungus_Shaman.unity";
    sceneItem21.Name = "Room_Fungus_Shaman";
    sceneItem21.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[20] = sceneItem21;
    WorldNavigation.SceneItem sceneItem22 = new WorldNavigation.SceneItem();
    sceneItem22.Path = "Assets/Scenes/Room_Ouiji.unity";
    sceneItem22.Name = "Room_Ouiji";
    sceneItem22.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[21] = sceneItem22;
    WorldNavigation.SceneItem sceneItem23 = new WorldNavigation.SceneItem();
    sceneItem23.Path = "Assets/Scenes/Room_Jinn.unity";
    sceneItem23.Name = "Room_Jinn";
    sceneItem23.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[22] = sceneItem23;
    WorldNavigation.SceneItem sceneItem24 = new WorldNavigation.SceneItem();
    sceneItem24.Path = "Assets/Scenes/Room_Colosseum_01.unity";
    sceneItem24.Name = "Room_Colosseum_01";
    sceneItem24.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[23] = sceneItem24;
    WorldNavigation.SceneItem sceneItem25 = new WorldNavigation.SceneItem();
    sceneItem25.Path = "Assets/Scenes/Room_Colosseum_02.unity";
    sceneItem25.Name = "Room_Colosseum_02";
    sceneItem25.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "top2" }
    };
    sceneItemArray[24] = sceneItem25;
    WorldNavigation.SceneItem sceneItem26 = new WorldNavigation.SceneItem();
    sceneItem26.Path = "Assets/Scenes/Room_Colosseum_Bronze.unity";
    sceneItem26.Name = "Room_Colosseum_Bronze";
    sceneItem26.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1 (1)" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[25] = sceneItem26;
    WorldNavigation.SceneItem sceneItem27 = new WorldNavigation.SceneItem();
    sceneItem27.Path = "Assets/Scenes/Room_Colosseum_Silver.unity";
    sceneItem27.Name = "Room_Colosseum_Silver";
    sceneItem27.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1 (1)" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[26] = sceneItem27;
    WorldNavigation.SceneItem sceneItem28 = new WorldNavigation.SceneItem();
    sceneItem28.Path = "Assets/Scenes/Room_Colosseum_Gold.unity";
    sceneItem28.Name = "Room_Colosseum_Gold";
    sceneItem28.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1 (1)" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[27] = sceneItem28;
    WorldNavigation.SceneItem sceneItem29 = new WorldNavigation.SceneItem();
    sceneItem29.Path = "Assets/Scenes/Room_Colosseum_Spectate.unity";
    sceneItem29.Name = "Room_Colosseum_Spectate";
    sceneItem29.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[28] = sceneItem29;
    WorldNavigation.SceneItem sceneItem30 = new WorldNavigation.SceneItem();
    sceneItem30.Path = "Assets/Scenes/Room_Slug_Shrine.unity";
    sceneItem30.Name = "Room_Slug_Shrine";
    sceneItem30.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[29] = sceneItem30;
    WorldNavigation.SceneItem sceneItem31 = new WorldNavigation.SceneItem();
    sceneItem31.Path = "Assets/Scenes/Crossroads/Crossroads_01.unity";
    sceneItem31.Name = "Crossroads_01";
    sceneItem31.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[30] = sceneItem31;
    WorldNavigation.SceneItem sceneItem32 = new WorldNavigation.SceneItem();
    sceneItem32.Path = "Assets/Scenes/Crossroads/Crossroads_02.unity";
    sceneItem32.Name = "Crossroads_02";
    sceneItem32.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[31 /*0x1F*/] = sceneItem32;
    WorldNavigation.SceneItem sceneItem33 = new WorldNavigation.SceneItem();
    sceneItem33.Path = "Assets/Scenes/Crossroads/Crossroads_03.unity";
    sceneItem33.Name = "Crossroads_03";
    sceneItem33.Transitions = new WorldNavigation.TransitionItem[6]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[32 /*0x20*/] = sceneItem33;
    WorldNavigation.SceneItem sceneItem34 = new WorldNavigation.SceneItem();
    sceneItem34.Path = "Assets/Scenes/Crossroads/Crossroads_04.unity";
    sceneItem34.Name = "Crossroads_04";
    sceneItem34.Transitions = new WorldNavigation.TransitionItem[6]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_charmshop"
      },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_Mender_House"
      },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[33] = sceneItem34;
    WorldNavigation.SceneItem sceneItem35 = new WorldNavigation.SceneItem();
    sceneItem35.Path = "Assets/Scenes/Crossroads/Crossroads_05.unity";
    sceneItem35.Name = "Crossroads_05";
    sceneItem35.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[34] = sceneItem35;
    WorldNavigation.SceneItem sceneItem36 = new WorldNavigation.SceneItem();
    sceneItem36.Path = "Assets/Scenes/Crossroads/Crossroads_06.unity";
    sceneItem36.Name = "Crossroads_06";
    sceneItem36.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[35] = sceneItem36;
    WorldNavigation.SceneItem sceneItem37 = new WorldNavigation.SceneItem();
    sceneItem37.Path = "Assets/Scenes/Crossroads/Crossroads_07.unity";
    sceneItem37.Name = "Crossroads_07";
    sceneItem37.Transitions = new WorldNavigation.TransitionItem[6]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "left3" }
    };
    sceneItemArray[36] = sceneItem37;
    WorldNavigation.SceneItem sceneItem38 = new WorldNavigation.SceneItem();
    sceneItem38.Path = "Assets/Scenes/Crossroads/Crossroads_08.unity";
    sceneItem38.Name = "Crossroads_08";
    sceneItem38.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[37] = sceneItem38;
    WorldNavigation.SceneItem sceneItem39 = new WorldNavigation.SceneItem();
    sceneItem39.Path = "Assets/Scenes/Crossroads/Crossroads_09.unity";
    sceneItem39.Name = "Crossroads_09";
    sceneItem39.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[38] = sceneItem39;
    WorldNavigation.SceneItem sceneItem40 = new WorldNavigation.SceneItem();
    sceneItem40.Path = "Assets/Scenes/Crossroads/Crossroads_10.unity";
    sceneItem40.Name = "Crossroads_10";
    sceneItem40.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      }
    };
    sceneItemArray[39] = sceneItem40;
    WorldNavigation.SceneItem sceneItem41 = new WorldNavigation.SceneItem();
    sceneItem41.Path = "Assets/Scenes/Crossroads/Crossroads_11_alt.unity";
    sceneItem41.Name = "Crossroads_11_alt";
    sceneItem41.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[40] = sceneItem41;
    WorldNavigation.SceneItem sceneItem42 = new WorldNavigation.SceneItem();
    sceneItem42.Path = "Assets/Scenes/Crossroads/Crossroads_12.unity";
    sceneItem42.Name = "Crossroads_12";
    sceneItem42.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[41] = sceneItem42;
    WorldNavigation.SceneItem sceneItem43 = new WorldNavigation.SceneItem();
    sceneItem43.Path = "Assets/Scenes/Crossroads/Crossroads_13.unity";
    sceneItem43.Name = "Crossroads_13";
    sceneItem43.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[42] = sceneItem43;
    WorldNavigation.SceneItem sceneItem44 = new WorldNavigation.SceneItem();
    sceneItem44.Path = "Assets/Scenes/Crossroads/Crossroads_14.unity";
    sceneItem44.Name = "Crossroads_14";
    sceneItem44.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[43] = sceneItem44;
    WorldNavigation.SceneItem sceneItem45 = new WorldNavigation.SceneItem();
    sceneItem45.Path = "Assets/Scenes/Crossroads/Crossroads_15.unity";
    sceneItem45.Name = "Crossroads_15";
    sceneItem45.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[44] = sceneItem45;
    WorldNavigation.SceneItem sceneItem46 = new WorldNavigation.SceneItem();
    sceneItem46.Path = "Assets/Scenes/Crossroads/Crossroads_16.unity";
    sceneItem46.Name = "Crossroads_16";
    sceneItem46.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[45] = sceneItem46;
    WorldNavigation.SceneItem sceneItem47 = new WorldNavigation.SceneItem();
    sceneItem47.Path = "Assets/Scenes/Crossroads/Crossroads_18.unity";
    sceneItem47.Name = "Crossroads_18";
    sceneItem47.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[46] = sceneItem47;
    WorldNavigation.SceneItem sceneItem48 = new WorldNavigation.SceneItem();
    sceneItem48.Path = "Assets/Scenes/Crossroads/Crossroads_19.unity";
    sceneItem48.Name = "Crossroads_19";
    sceneItem48.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[47] = sceneItem48;
    WorldNavigation.SceneItem sceneItem49 = new WorldNavigation.SceneItem();
    sceneItem49.Path = "Assets/Scenes/Crossroads/Crossroads_21.unity";
    sceneItem49.Name = "Crossroads_21";
    sceneItem49.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[48 /*0x30*/] = sceneItem49;
    WorldNavigation.SceneItem sceneItem50 = new WorldNavigation.SceneItem();
    sceneItem50.Path = "Assets/Scenes/Crossroads/Crossroads_22.unity";
    sceneItem50.Name = "Crossroads_22";
    sceneItem50.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[49] = sceneItem50;
    WorldNavigation.SceneItem sceneItem51 = new WorldNavigation.SceneItem();
    sceneItem51.Path = "Assets/Scenes/Crossroads/Crossroads_25.unity";
    sceneItem51.Name = "Crossroads_25";
    sceneItem51.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[50] = sceneItem51;
    WorldNavigation.SceneItem sceneItem52 = new WorldNavigation.SceneItem();
    sceneItem52.Path = "Assets/Scenes/Crossroads/Crossroads_27.unity";
    sceneItem52.Name = "Crossroads_27";
    sceneItem52.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[51] = sceneItem52;
    WorldNavigation.SceneItem sceneItem53 = new WorldNavigation.SceneItem();
    sceneItem53.Path = "Assets/Scenes/Crossroads/Crossroads_30.unity";
    sceneItem53.Name = "Crossroads_30";
    sceneItem53.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[52] = sceneItem53;
    WorldNavigation.SceneItem sceneItem54 = new WorldNavigation.SceneItem();
    sceneItem54.Path = "Assets/Scenes/Crossroads/Crossroads_31.unity";
    sceneItem54.Name = "Crossroads_31";
    sceneItem54.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[53] = sceneItem54;
    WorldNavigation.SceneItem sceneItem55 = new WorldNavigation.SceneItem();
    sceneItem55.Path = "Assets/Scenes/Crossroads/Crossroads_33.unity";
    sceneItem55.Name = "Crossroads_33";
    sceneItem55.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[54] = sceneItem55;
    WorldNavigation.SceneItem sceneItem56 = new WorldNavigation.SceneItem();
    sceneItem56.Path = "Assets/Scenes/Crossroads/Crossroads_35.unity";
    sceneItem56.Name = "Crossroads_35";
    sceneItem56.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[55] = sceneItem56;
    WorldNavigation.SceneItem sceneItem57 = new WorldNavigation.SceneItem();
    sceneItem57.Path = "Assets/Scenes/Crossroads/Crossroads_36.unity";
    sceneItem57.Name = "Crossroads_36";
    sceneItem57.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[56] = sceneItem57;
    WorldNavigation.SceneItem sceneItem58 = new WorldNavigation.SceneItem();
    sceneItem58.Path = "Assets/Scenes/Crossroads/Crossroads_37.unity";
    sceneItem58.Name = "Crossroads_37";
    sceneItem58.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[57] = sceneItem58;
    WorldNavigation.SceneItem sceneItem59 = new WorldNavigation.SceneItem();
    sceneItem59.Path = "Assets/Scenes/Crossroads/Crossroads_38.unity";
    sceneItem59.Name = "Crossroads_38";
    sceneItem59.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[58] = sceneItem59;
    WorldNavigation.SceneItem sceneItem60 = new WorldNavigation.SceneItem();
    sceneItem60.Path = "Assets/Scenes/Crossroads/Crossroads_39.unity";
    sceneItem60.Name = "Crossroads_39";
    sceneItem60.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[59] = sceneItem60;
    WorldNavigation.SceneItem sceneItem61 = new WorldNavigation.SceneItem();
    sceneItem61.Path = "Assets/Scenes/Crossroads/Crossroads_40.unity";
    sceneItem61.Name = "Crossroads_40";
    sceneItem61.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[60] = sceneItem61;
    WorldNavigation.SceneItem sceneItem62 = new WorldNavigation.SceneItem();
    sceneItem62.Path = "Assets/Scenes/Crossroads/Crossroads_42.unity";
    sceneItem62.Name = "Crossroads_42";
    sceneItem62.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[61] = sceneItem62;
    WorldNavigation.SceneItem sceneItem63 = new WorldNavigation.SceneItem();
    sceneItem63.Path = "Assets/Scenes/Crossroads/Crossroads_43.unity";
    sceneItem63.Name = "Crossroads_43";
    sceneItem63.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[62] = sceneItem63;
    WorldNavigation.SceneItem sceneItem64 = new WorldNavigation.SceneItem();
    sceneItem64.Path = "Assets/Scenes/Crossroads/Crossroads_45.unity";
    sceneItem64.Name = "Crossroads_45";
    sceneItem64.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[63 /*0x3F*/] = sceneItem64;
    WorldNavigation.SceneItem sceneItem65 = new WorldNavigation.SceneItem();
    sceneItem65.Path = "Assets/Scenes/Crossroads/Crossroads_46.unity";
    sceneItem65.Name = "Crossroads_46";
    sceneItem65.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "door_tram" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[64 /*0x40*/] = sceneItem65;
    WorldNavigation.SceneItem sceneItem66 = new WorldNavigation.SceneItem();
    sceneItem66.Path = "Assets/Scenes/Crossroads/Crossroads_46b.unity";
    sceneItem66.Name = "Crossroads_46b";
    sceneItem66.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "door_tram" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[65] = sceneItem66;
    WorldNavigation.SceneItem sceneItem67 = new WorldNavigation.SceneItem();
    sceneItem67.Path = "Assets/Scenes/Crossroads/Crossroads_ShamanTemple.unity";
    sceneItem67.Name = "Crossroads_ShamanTemple";
    sceneItem67.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[66] = sceneItem67;
    WorldNavigation.SceneItem sceneItem68 = new WorldNavigation.SceneItem();
    sceneItem68.Path = "Assets/Scenes/Crossroads/Crossroads_47.unity";
    sceneItem68.Name = "Crossroads_47";
    sceneItem68.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      }
    };
    sceneItemArray[67] = sceneItem68;
    WorldNavigation.SceneItem sceneItem69 = new WorldNavigation.SceneItem();
    sceneItem69.Path = "Assets/Scenes/Crossroads/Crossroads_48.unity";
    sceneItem69.Name = "Crossroads_48";
    sceneItem69.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[68] = sceneItem69;
    WorldNavigation.SceneItem sceneItem70 = new WorldNavigation.SceneItem();
    sceneItem70.Path = "Assets/Scenes/Crossroads/Crossroads_49.unity";
    sceneItem70.Name = "Crossroads_49";
    sceneItem70.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "elev_entrance"
      },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[69] = sceneItem70;
    WorldNavigation.SceneItem sceneItem71 = new WorldNavigation.SceneItem();
    sceneItem71.Path = "Assets/Scenes/Crossroads/Crossroads_49b.unity";
    sceneItem71.Name = "Crossroads_49b";
    sceneItem71.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "elev_entrance"
      },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[70] = sceneItem71;
    WorldNavigation.SceneItem sceneItem72 = new WorldNavigation.SceneItem();
    sceneItem72.Path = "Assets/Scenes/Crossroads/Crossroads_50.unity";
    sceneItem72.Name = "Crossroads_50";
    sceneItem72.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[71] = sceneItem72;
    WorldNavigation.SceneItem sceneItem73 = new WorldNavigation.SceneItem();
    sceneItem73.Path = "Assets/Scenes/Crossroads/Crossroads_52.unity";
    sceneItem73.Name = "Crossroads_52";
    sceneItem73.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[72] = sceneItem73;
    WorldNavigation.SceneItem sceneItem74 = new WorldNavigation.SceneItem();
    sceneItem74.Path = "Assets/Scenes/City/Ruins_House_01.unity";
    sceneItem74.Name = "Ruins_House_01";
    sceneItem74.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[73] = sceneItem74;
    WorldNavigation.SceneItem sceneItem75 = new WorldNavigation.SceneItem();
    sceneItem75.Path = "Assets/Scenes/City/Ruins_House_02.unity";
    sceneItem75.Name = "Ruins_House_02";
    sceneItem75.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[74] = sceneItem75;
    WorldNavigation.SceneItem sceneItem76 = new WorldNavigation.SceneItem();
    sceneItem76.Path = "Assets/Scenes/City/Ruins_House_03.unity";
    sceneItem76.Name = "Ruins_House_03";
    sceneItem76.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[75] = sceneItem76;
    WorldNavigation.SceneItem sceneItem77 = new WorldNavigation.SceneItem();
    sceneItem77.Path = "Assets/Scenes/City/Ruins_Elevator.unity";
    sceneItem77.Name = "Ruins_Elevator";
    sceneItem77.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[76] = sceneItem77;
    WorldNavigation.SceneItem sceneItem78 = new WorldNavigation.SceneItem();
    sceneItem78.Path = "Assets/Scenes/City/Ruins_Bathhouse.unity";
    sceneItem78.Name = "Ruins_Bathhouse";
    sceneItem78.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[77] = sceneItem78;
    WorldNavigation.SceneItem sceneItem79 = new WorldNavigation.SceneItem();
    sceneItem79.Path = "Assets/Scenes/City/Ruins1_01.unity";
    sceneItem79.Name = "Ruins1_01";
    sceneItem79.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[78] = sceneItem79;
    WorldNavigation.SceneItem sceneItem80 = new WorldNavigation.SceneItem();
    sceneItem80.Path = "Assets/Scenes/City/Ruins1_02.unity";
    sceneItem80.Name = "Ruins1_02";
    sceneItem80.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[79] = sceneItem80;
    WorldNavigation.SceneItem sceneItem81 = new WorldNavigation.SceneItem();
    sceneItem81.Path = "Assets/Scenes/City/Ruins1_03.unity";
    sceneItem81.Name = "Ruins1_03";
    sceneItem81.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[80 /*0x50*/] = sceneItem81;
    WorldNavigation.SceneItem sceneItem82 = new WorldNavigation.SceneItem();
    sceneItem82.Path = "Assets/Scenes/City/Ruins1_04.unity";
    sceneItem82.Name = "Ruins1_04";
    sceneItem82.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[81] = sceneItem82;
    WorldNavigation.SceneItem sceneItem83 = new WorldNavigation.SceneItem();
    sceneItem83.Path = "Assets/Scenes/City/Ruins1_05.unity";
    sceneItem83.Name = "Ruins1_05";
    sceneItem83.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[82] = sceneItem83;
    WorldNavigation.SceneItem sceneItem84 = new WorldNavigation.SceneItem();
    sceneItem84.Path = "Assets/Scenes/City/Ruins1_05b.unity";
    sceneItem84.Name = "Ruins1_05b";
    sceneItem84.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[83] = sceneItem84;
    WorldNavigation.SceneItem sceneItem85 = new WorldNavigation.SceneItem();
    sceneItem85.Path = "Assets/Scenes/City/Ruins1_06.unity";
    sceneItem85.Name = "Ruins1_06";
    sceneItem85.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[84] = sceneItem85;
    WorldNavigation.SceneItem sceneItem86 = new WorldNavigation.SceneItem();
    sceneItem86.Path = "Assets/Scenes/City/Ruins1_09.unity";
    sceneItem86.Name = "Ruins1_09";
    sceneItem86.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[85] = sceneItem86;
    WorldNavigation.SceneItem sceneItem87 = new WorldNavigation.SceneItem();
    sceneItem87.Path = "Assets/Scenes/City/Ruins1_17.unity";
    sceneItem87.Name = "Ruins1_17";
    sceneItem87.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[86] = sceneItem87;
    WorldNavigation.SceneItem sceneItem88 = new WorldNavigation.SceneItem();
    sceneItem88.Path = "Assets/Scenes/City/Ruins1_18.unity";
    sceneItem88.Name = "Ruins1_18";
    sceneItem88.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[87] = sceneItem88;
    WorldNavigation.SceneItem sceneItem89 = new WorldNavigation.SceneItem();
    sceneItem89.Path = "Assets/Scenes/City/Ruins1_23.unity";
    sceneItem89.Name = "Ruins1_23";
    sceneItem89.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[88] = sceneItem89;
    WorldNavigation.SceneItem sceneItem90 = new WorldNavigation.SceneItem();
    sceneItem90.Path = "Assets/Scenes/City/Ruins1_24.unity";
    sceneItem90.Name = "Ruins1_24";
    sceneItem90.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[89] = sceneItem90;
    WorldNavigation.SceneItem sceneItem91 = new WorldNavigation.SceneItem();
    sceneItem91.Path = "Assets/Scenes/City/Ruins1_25.unity";
    sceneItem91.Name = "Ruins1_25";
    sceneItem91.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left3" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[90] = sceneItem91;
    WorldNavigation.SceneItem sceneItem92 = new WorldNavigation.SceneItem();
    sceneItem92.Path = "Assets/Scenes/City/Ruins1_27.unity";
    sceneItem92.Name = "Ruins1_27";
    sceneItem92.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[91] = sceneItem92;
    WorldNavigation.SceneItem sceneItem93 = new WorldNavigation.SceneItem();
    sceneItem93.Path = "Assets/Scenes/City/Ruins1_28.unity";
    sceneItem93.Name = "Ruins1_28";
    sceneItem93.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[92] = sceneItem93;
    WorldNavigation.SceneItem sceneItem94 = new WorldNavigation.SceneItem();
    sceneItem94.Path = "Assets/Scenes/City/Ruins1_29.unity";
    sceneItem94.Name = "Ruins1_29";
    sceneItem94.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[93] = sceneItem94;
    WorldNavigation.SceneItem sceneItem95 = new WorldNavigation.SceneItem();
    sceneItem95.Path = "Assets/Scenes/City/Ruins1_30.unity";
    sceneItem95.Name = "Ruins1_30";
    sceneItem95.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[94] = sceneItem95;
    WorldNavigation.SceneItem sceneItem96 = new WorldNavigation.SceneItem();
    sceneItem96.Path = "Assets/Scenes/City/Ruins1_31.unity";
    sceneItem96.Name = "Ruins1_31";
    sceneItem96.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[95] = sceneItem96;
    WorldNavigation.SceneItem sceneItem97 = new WorldNavigation.SceneItem();
    sceneItem97.Path = "Assets/Scenes/City/Ruins1_32.unity";
    sceneItem97.Name = "Ruins1_32";
    sceneItem97.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[96 /*0x60*/] = sceneItem97;
    WorldNavigation.SceneItem sceneItem98 = new WorldNavigation.SceneItem();
    sceneItem98.Path = "Assets/Scenes/City/Ruins2_01.unity";
    sceneItem98.Name = "Ruins2_01";
    sceneItem98.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[97] = sceneItem98;
    WorldNavigation.SceneItem sceneItem99 = new WorldNavigation.SceneItem();
    sceneItem99.Path = "Assets/Scenes/City/Ruins2_03.unity";
    sceneItem99.Name = "Ruins2_03";
    sceneItem99.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[98] = sceneItem99;
    WorldNavigation.SceneItem sceneItem100 = new WorldNavigation.SceneItem();
    sceneItem100.Path = "Assets/Scenes/City/Ruins2_04.unity";
    sceneItem100.Name = "Ruins2_04";
    sceneItem100.Transitions = new WorldNavigation.TransitionItem[8]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_Ruin_House_02"
      },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_Ruin_House_01"
      },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_Ruin_Elevator"
      },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_Ruin_House_03"
      },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[99] = sceneItem100;
    WorldNavigation.SceneItem sceneItem101 = new WorldNavigation.SceneItem();
    sceneItem101.Path = "Assets/Scenes/City/Ruins2_05.unity";
    sceneItem101.Name = "Ruins2_05";
    sceneItem101.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[100] = sceneItem101;
    WorldNavigation.SceneItem sceneItem102 = new WorldNavigation.SceneItem();
    sceneItem102.Path = "Assets/Scenes/City/Ruins2_06.unity";
    sceneItem102.Name = "Ruins2_06";
    sceneItem102.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[101] = sceneItem102;
    WorldNavigation.SceneItem sceneItem103 = new WorldNavigation.SceneItem();
    sceneItem103.Path = "Assets/Scenes/City/Ruins2_07.unity";
    sceneItem103.Name = "Ruins2_07";
    sceneItem103.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[102] = sceneItem103;
    WorldNavigation.SceneItem sceneItem104 = new WorldNavigation.SceneItem();
    sceneItem104.Path = "Assets/Scenes/City/Ruins2_08.unity";
    sceneItem104.Name = "Ruins2_08";
    sceneItem104.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      }
    };
    sceneItemArray[103] = sceneItem104;
    WorldNavigation.SceneItem sceneItem105 = new WorldNavigation.SceneItem();
    sceneItem105.Path = "Assets/Scenes/City/Ruins2_09.unity";
    sceneItem105.Name = "Ruins2_09";
    sceneItem105.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[104] = sceneItem105;
    WorldNavigation.SceneItem sceneItem106 = new WorldNavigation.SceneItem();
    sceneItem106.Path = "Assets/Scenes/City/Ruins2_10.unity";
    sceneItem106.Name = "Ruins2_10";
    sceneItem106.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "elev_entrance"
      }
    };
    sceneItemArray[105] = sceneItem106;
    WorldNavigation.SceneItem sceneItem107 = new WorldNavigation.SceneItem();
    sceneItem107.Path = "Assets/Scenes/City/Ruins2_10b.unity";
    sceneItem107.Name = "Ruins2_10b";
    sceneItem107.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem()
      {
        Name = "elev_entrance"
      },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[106] = sceneItem107;
    WorldNavigation.SceneItem sceneItem108 = new WorldNavigation.SceneItem();
    sceneItem108.Path = "Assets/Scenes/City/Ruins2_11.unity";
    sceneItem108.Name = "Ruins2_11";
    sceneItem108.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[107] = sceneItem108;
    WorldNavigation.SceneItem sceneItem109 = new WorldNavigation.SceneItem();
    sceneItem109.Path = "Assets/Scenes/City/Ruins2_Watcher_Room.unity";
    sceneItem109.Name = "Ruins2_Watcher_Room";
    sceneItem109.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      }
    };
    sceneItemArray[108] = sceneItem109;
    WorldNavigation.SceneItem sceneItem110 = new WorldNavigation.SceneItem();
    sceneItem110.Path = "Assets/Scenes/Fungus/Fungus1_01.unity";
    sceneItem110.Name = "Fungus1_01";
    sceneItem110.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[109] = sceneItem110;
    WorldNavigation.SceneItem sceneItem111 = new WorldNavigation.SceneItem();
    sceneItem111.Path = "Assets/Scenes/Fungus/Fungus1_01b.unity";
    sceneItem111.Name = "Fungus1_01b";
    sceneItem111.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[110] = sceneItem111;
    WorldNavigation.SceneItem sceneItem112 = new WorldNavigation.SceneItem();
    sceneItem112.Path = "Assets/Scenes/Fungus/Fungus1_02.unity";
    sceneItem112.Name = "Fungus1_02";
    sceneItem112.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[111] = sceneItem112;
    WorldNavigation.SceneItem sceneItem113 = new WorldNavigation.SceneItem();
    sceneItem113.Path = "Assets/Scenes/Fungus/Fungus1_03.unity";
    sceneItem113.Name = "Fungus1_03";
    sceneItem113.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[112 /*0x70*/] = sceneItem113;
    WorldNavigation.SceneItem sceneItem114 = new WorldNavigation.SceneItem();
    sceneItem114.Path = "Assets/Scenes/Fungus/Fungus1_04.unity";
    sceneItem114.Name = "Fungus1_04";
    sceneItem114.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[113] = sceneItem114;
    WorldNavigation.SceneItem sceneItem115 = new WorldNavigation.SceneItem();
    sceneItem115.Path = "Assets/Scenes/Fungus/Fungus1_05.unity";
    sceneItem115.Name = "Fungus1_05";
    sceneItem115.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[114] = sceneItem115;
    WorldNavigation.SceneItem sceneItem116 = new WorldNavigation.SceneItem();
    sceneItem116.Path = "Assets/Scenes/Fungus/Fungus1_06.unity";
    sceneItem116.Name = "Fungus1_06";
    sceneItem116.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[115] = sceneItem116;
    WorldNavigation.SceneItem sceneItem117 = new WorldNavigation.SceneItem();
    sceneItem117.Path = "Assets/Scenes/Fungus/Fungus1_07.unity";
    sceneItem117.Name = "Fungus1_07";
    sceneItem117.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[116] = sceneItem117;
    WorldNavigation.SceneItem sceneItem118 = new WorldNavigation.SceneItem();
    sceneItem118.Path = "Assets/Scenes/Fungus/Fungus1_08.unity";
    sceneItem118.Name = "Fungus1_08";
    sceneItem118.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[117] = sceneItem118;
    WorldNavigation.SceneItem sceneItem119 = new WorldNavigation.SceneItem();
    sceneItem119.Path = "Assets/Scenes/Fungus/Fungus1_09.unity";
    sceneItem119.Name = "Fungus1_09";
    sceneItem119.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[118] = sceneItem119;
    WorldNavigation.SceneItem sceneItem120 = new WorldNavigation.SceneItem();
    sceneItem120.Path = "Assets/Scenes/Fungus/Fungus1_10.unity";
    sceneItem120.Name = "Fungus1_10";
    sceneItem120.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[119] = sceneItem120;
    WorldNavigation.SceneItem sceneItem121 = new WorldNavigation.SceneItem();
    sceneItem121.Path = "Assets/Scenes/Fungus/Fungus1_11.unity";
    sceneItem121.Name = "Fungus1_11";
    sceneItem121.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[120] = sceneItem121;
    WorldNavigation.SceneItem sceneItem122 = new WorldNavigation.SceneItem();
    sceneItem122.Path = "Assets/Scenes/Fungus/Fungus1_12.unity";
    sceneItem122.Name = "Fungus1_12";
    sceneItem122.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[121] = sceneItem122;
    WorldNavigation.SceneItem sceneItem123 = new WorldNavigation.SceneItem();
    sceneItem123.Path = "Assets/Scenes/Fungus/Fungus1_13.unity";
    sceneItem123.Name = "Fungus1_13";
    sceneItem123.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[122] = sceneItem123;
    WorldNavigation.SceneItem sceneItem124 = new WorldNavigation.SceneItem();
    sceneItem124.Path = "Assets/Scenes/Fungus/Fungus1_14.unity";
    sceneItem124.Name = "Fungus1_14";
    sceneItem124.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[123] = sceneItem124;
    WorldNavigation.SceneItem sceneItem125 = new WorldNavigation.SceneItem();
    sceneItem125.Path = "Assets/Scenes/Fungus/Fungus1_15.unity";
    sceneItem125.Name = "Fungus1_15";
    sceneItem125.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[124] = sceneItem125;
    WorldNavigation.SceneItem sceneItem126 = new WorldNavigation.SceneItem();
    sceneItem126.Path = "Assets/Scenes/Fungus/Fungus1_16_alt.unity";
    sceneItem126.Name = "Fungus1_16_alt";
    sceneItem126.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[125] = sceneItem126;
    WorldNavigation.SceneItem sceneItem127 = new WorldNavigation.SceneItem();
    sceneItem127.Path = "Assets/Scenes/Fungus/Fungus1_17.unity";
    sceneItem127.Name = "Fungus1_17";
    sceneItem127.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[126] = sceneItem127;
    WorldNavigation.SceneItem sceneItem128 = new WorldNavigation.SceneItem();
    sceneItem128.Path = "Assets/Scenes/Fungus/Fungus1_19.unity";
    sceneItem128.Name = "Fungus1_19";
    sceneItem128.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[(int) sbyte.MaxValue] = sceneItem128;
    WorldNavigation.SceneItem sceneItem129 = new WorldNavigation.SceneItem();
    sceneItem129.Path = "Assets/Scenes/Fungus/Fungus1_20_v02.unity";
    sceneItem129.Name = "Fungus1_20_v02";
    sceneItem129.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[128 /*0x80*/] = sceneItem129;
    WorldNavigation.SceneItem sceneItem130 = new WorldNavigation.SceneItem();
    sceneItem130.Path = "Assets/Scenes/Fungus/Fungus1_21.unity";
    sceneItem130.Name = "Fungus1_21";
    sceneItem130.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[129] = sceneItem130;
    WorldNavigation.SceneItem sceneItem131 = new WorldNavigation.SceneItem();
    sceneItem131.Path = "Assets/Scenes/Fungus/Fungus1_22.unity";
    sceneItem131.Name = "Fungus1_22";
    sceneItem131.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[130] = sceneItem131;
    WorldNavigation.SceneItem sceneItem132 = new WorldNavigation.SceneItem();
    sceneItem132.Path = "Assets/Scenes/Fungus/Fungus1_23.unity";
    sceneItem132.Name = "Fungus1_23";
    sceneItem132.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[131] = sceneItem132;
    WorldNavigation.SceneItem sceneItem133 = new WorldNavigation.SceneItem();
    sceneItem133.Path = "Assets/Scenes/Fungus/Fungus1_24.unity";
    sceneItem133.Name = "Fungus1_24";
    sceneItem133.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[132] = sceneItem133;
    WorldNavigation.SceneItem sceneItem134 = new WorldNavigation.SceneItem();
    sceneItem134.Path = "Assets/Scenes/Fungus/Fungus1_25.unity";
    sceneItem134.Name = "Fungus1_25";
    sceneItem134.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[133] = sceneItem134;
    WorldNavigation.SceneItem sceneItem135 = new WorldNavigation.SceneItem();
    sceneItem135.Path = "Assets/Scenes/Fungus/Fungus1_26.unity";
    sceneItem135.Name = "Fungus1_26";
    sceneItem135.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_SlugShrine"
      }
    };
    sceneItemArray[134] = sceneItem135;
    WorldNavigation.SceneItem sceneItem136 = new WorldNavigation.SceneItem();
    sceneItem136.Path = "Assets/Scenes/Fungus/Fungus1_28.unity";
    sceneItem136.Name = "Fungus1_28";
    sceneItem136.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[135] = sceneItem136;
    WorldNavigation.SceneItem sceneItem137 = new WorldNavigation.SceneItem();
    sceneItem137.Path = "Assets/Scenes/Fungus/Fungus1_29.unity";
    sceneItem137.Name = "Fungus1_29";
    sceneItem137.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[136] = sceneItem137;
    WorldNavigation.SceneItem sceneItem138 = new WorldNavigation.SceneItem();
    sceneItem138.Path = "Assets/Scenes/Fungus/Fungus1_30.unity";
    sceneItem138.Name = "Fungus1_30";
    sceneItem138.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top3" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[137] = sceneItem138;
    WorldNavigation.SceneItem sceneItem139 = new WorldNavigation.SceneItem();
    sceneItem139.Path = "Assets/Scenes/Fungus/Fungus1_31.unity";
    sceneItem139.Name = "Fungus1_31";
    sceneItem139.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[138] = sceneItem139;
    WorldNavigation.SceneItem sceneItem140 = new WorldNavigation.SceneItem();
    sceneItem140.Path = "Assets/Scenes/Fungus/Fungus1_32.unity";
    sceneItem140.Name = "Fungus1_32";
    sceneItem140.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[139] = sceneItem140;
    WorldNavigation.SceneItem sceneItem141 = new WorldNavigation.SceneItem();
    sceneItem141.Path = "Assets/Scenes/Fungus/Fungus1_34.unity";
    sceneItem141.Name = "Fungus1_34";
    sceneItem141.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[140] = sceneItem141;
    WorldNavigation.SceneItem sceneItem142 = new WorldNavigation.SceneItem();
    sceneItem142.Path = "Assets/Scenes/Fungus/Fungus1_35.unity";
    sceneItem142.Name = "Fungus1_35";
    sceneItem142.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[141] = sceneItem142;
    WorldNavigation.SceneItem sceneItem143 = new WorldNavigation.SceneItem();
    sceneItem143.Path = "Assets/Scenes/Fungus/Fungus1_36.unity";
    sceneItem143.Name = "Fungus1_36";
    sceneItem143.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[142] = sceneItem143;
    WorldNavigation.SceneItem sceneItem144 = new WorldNavigation.SceneItem();
    sceneItem144.Path = "Assets/Scenes/Fungus/Fungus1_37.unity";
    sceneItem144.Name = "Fungus1_37";
    sceneItem144.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[143] = sceneItem144;
    WorldNavigation.SceneItem sceneItem145 = new WorldNavigation.SceneItem();
    sceneItem145.Path = "Assets/Scenes/Fungus/Fungus1_Slug.unity";
    sceneItem145.Name = "Fungus1_Slug";
    sceneItem145.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[144 /*0x90*/] = sceneItem145;
    WorldNavigation.SceneItem sceneItem146 = new WorldNavigation.SceneItem();
    sceneItem146.Path = "Assets/Scenes/Fungus/Fungus2_01.unity";
    sceneItem146.Name = "Fungus2_01";
    sceneItem146.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left3" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[145] = sceneItem146;
    WorldNavigation.SceneItem sceneItem147 = new WorldNavigation.SceneItem();
    sceneItem147.Path = "Assets/Scenes/Fungus/Fungus2_02.unity";
    sceneItem147.Name = "Fungus2_02";
    sceneItem147.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      }
    };
    sceneItemArray[146] = sceneItem147;
    WorldNavigation.SceneItem sceneItem148 = new WorldNavigation.SceneItem();
    sceneItem148.Path = "Assets/Scenes/Fungus/Fungus2_03.unity";
    sceneItem148.Name = "Fungus2_03";
    sceneItem148.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[147] = sceneItem148;
    WorldNavigation.SceneItem sceneItem149 = new WorldNavigation.SceneItem();
    sceneItem149.Path = "Assets/Scenes/Fungus/Fungus2_04.unity";
    sceneItem149.Name = "Fungus2_04";
    sceneItem149.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[148] = sceneItem149;
    WorldNavigation.SceneItem sceneItem150 = new WorldNavigation.SceneItem();
    sceneItem150.Path = "Assets/Scenes/Fungus/Fungus2_05.unity";
    sceneItem150.Name = "Fungus2_05";
    sceneItem150.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[149] = sceneItem150;
    WorldNavigation.SceneItem sceneItem151 = new WorldNavigation.SceneItem();
    sceneItem151.Path = "Assets/Scenes/Fungus/Fungus2_06.unity";
    sceneItem151.Name = "Fungus2_06";
    sceneItem151.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[150] = sceneItem151;
    WorldNavigation.SceneItem sceneItem152 = new WorldNavigation.SceneItem();
    sceneItem152.Path = "Assets/Scenes/Fungus/Fungus2_07.unity";
    sceneItem152.Name = "Fungus2_07";
    sceneItem152.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[151] = sceneItem152;
    WorldNavigation.SceneItem sceneItem153 = new WorldNavigation.SceneItem();
    sceneItem153.Path = "Assets/Scenes/Fungus/Fungus2_08.unity";
    sceneItem153.Name = "Fungus2_08";
    sceneItem153.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[152] = sceneItem153;
    WorldNavigation.SceneItem sceneItem154 = new WorldNavigation.SceneItem();
    sceneItem154.Path = "Assets/Scenes/Fungus/Fungus2_09.unity";
    sceneItem154.Name = "Fungus2_09";
    sceneItem154.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[153] = sceneItem154;
    WorldNavigation.SceneItem sceneItem155 = new WorldNavigation.SceneItem();
    sceneItem155.Path = "Assets/Scenes/Fungus/Fungus2_10.unity";
    sceneItem155.Name = "Fungus2_10";
    sceneItem155.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[154] = sceneItem155;
    WorldNavigation.SceneItem sceneItem156 = new WorldNavigation.SceneItem();
    sceneItem156.Path = "Assets/Scenes/Fungus/Fungus2_11.unity";
    sceneItem156.Name = "Fungus2_11";
    sceneItem156.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[155] = sceneItem156;
    WorldNavigation.SceneItem sceneItem157 = new WorldNavigation.SceneItem();
    sceneItem157.Path = "Assets/Scenes/Fungus/Fungus2_12.unity";
    sceneItem157.Name = "Fungus2_12";
    sceneItem157.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[156] = sceneItem157;
    WorldNavigation.SceneItem sceneItem158 = new WorldNavigation.SceneItem();
    sceneItem158.Path = "Assets/Scenes/Fungus/Fungus2_13.unity";
    sceneItem158.Name = "Fungus2_13";
    sceneItem158.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left3" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[157] = sceneItem158;
    WorldNavigation.SceneItem sceneItem159 = new WorldNavigation.SceneItem();
    sceneItem159.Path = "Assets/Scenes/Fungus/Fungus2_14.unity";
    sceneItem159.Name = "Fungus2_14";
    sceneItem159.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot3" }
    };
    sceneItemArray[158] = sceneItem159;
    WorldNavigation.SceneItem sceneItem160 = new WorldNavigation.SceneItem();
    sceneItem160.Path = "Assets/Scenes/Fungus/Fungus2_15.unity";
    sceneItem160.Name = "Fungus2_15";
    sceneItem160.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "top3" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top2" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[159] = sceneItem160;
    WorldNavigation.SceneItem sceneItem161 = new WorldNavigation.SceneItem();
    sceneItem161.Path = "Assets/Scenes/Fungus/Fungus2_17.unity";
    sceneItem161.Name = "Fungus2_17";
    sceneItem161.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[160 /*0xA0*/] = sceneItem161;
    WorldNavigation.SceneItem sceneItem162 = new WorldNavigation.SceneItem();
    sceneItem162.Path = "Assets/Scenes/Fungus/Fungus2_18.unity";
    sceneItem162.Name = "Fungus2_18";
    sceneItem162.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[161] = sceneItem162;
    WorldNavigation.SceneItem sceneItem163 = new WorldNavigation.SceneItem();
    sceneItem163.Path = "Assets/Scenes/Fungus/Fungus2_19.unity";
    sceneItem163.Name = "Fungus2_19";
    sceneItem163.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[162] = sceneItem163;
    WorldNavigation.SceneItem sceneItem164 = new WorldNavigation.SceneItem();
    sceneItem164.Path = "Assets/Scenes/Fungus/Fungus2_20.unity";
    sceneItem164.Name = "Fungus2_20";
    sceneItem164.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[163] = sceneItem164;
    WorldNavigation.SceneItem sceneItem165 = new WorldNavigation.SceneItem();
    sceneItem165.Path = "Assets/Scenes/Fungus/Fungus2_21.unity";
    sceneItem165.Name = "Fungus2_21";
    sceneItem165.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[164] = sceneItem165;
    WorldNavigation.SceneItem sceneItem166 = new WorldNavigation.SceneItem();
    sceneItem166.Path = "Assets/Scenes/Fungus/Fungus2_23.unity";
    sceneItem166.Name = "Fungus2_23";
    sceneItem166.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[165] = sceneItem166;
    WorldNavigation.SceneItem sceneItem167 = new WorldNavigation.SceneItem();
    sceneItem167.Path = "Assets/Scenes/Fungus/Fungus2_25.unity";
    sceneItem167.Name = "Fungus2_25";
    sceneItem167.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "top2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right1 (1)" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[166] = sceneItem167;
    WorldNavigation.SceneItem sceneItem168 = new WorldNavigation.SceneItem();
    sceneItem168.Path = "Assets/Scenes/Fungus/Fungus2_26.unity";
    sceneItem168.Name = "Fungus2_26";
    sceneItem168.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[167] = sceneItem168;
    WorldNavigation.SceneItem sceneItem169 = new WorldNavigation.SceneItem();
    sceneItem169.Path = "Assets/Scenes/Fungus/Fungus2_28.unity";
    sceneItem169.Name = "Fungus2_28";
    sceneItem169.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[168] = sceneItem169;
    WorldNavigation.SceneItem sceneItem170 = new WorldNavigation.SceneItem();
    sceneItem170.Path = "Assets/Scenes/Fungus/Fungus2_29.unity";
    sceneItem170.Name = "Fungus2_29";
    sceneItem170.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[169] = sceneItem170;
    WorldNavigation.SceneItem sceneItem171 = new WorldNavigation.SceneItem();
    sceneItem171.Path = "Assets/Scenes/Fungus/Fungus2_30.unity";
    sceneItem171.Name = "Fungus2_30";
    sceneItem171.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[170] = sceneItem171;
    WorldNavigation.SceneItem sceneItem172 = new WorldNavigation.SceneItem();
    sceneItem172.Path = "Assets/Scenes/Fungus/Fungus2_31.unity";
    sceneItem172.Name = "Fungus2_31";
    sceneItem172.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[171] = sceneItem172;
    WorldNavigation.SceneItem sceneItem173 = new WorldNavigation.SceneItem();
    sceneItem173.Path = "Assets/Scenes/Fungus/Fungus2_32.unity";
    sceneItem173.Name = "Fungus2_32";
    sceneItem173.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[172] = sceneItem173;
    WorldNavigation.SceneItem sceneItem174 = new WorldNavigation.SceneItem();
    sceneItem174.Path = "Assets/Scenes/Fungus/Fungus2_33.unity";
    sceneItem174.Name = "Fungus2_33";
    sceneItem174.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[173] = sceneItem174;
    WorldNavigation.SceneItem sceneItem175 = new WorldNavigation.SceneItem();
    sceneItem175.Path = "Assets/Scenes/Fungus/Fungus2_34.unity";
    sceneItem175.Name = "Fungus2_34";
    sceneItem175.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[174] = sceneItem175;
    WorldNavigation.SceneItem sceneItem176 = new WorldNavigation.SceneItem();
    sceneItem176.Path = "Assets/Scenes/Fungus/Fungus3_01.unity";
    sceneItem176.Name = "Fungus3_01";
    sceneItem176.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[175] = sceneItem176;
    WorldNavigation.SceneItem sceneItem177 = new WorldNavigation.SceneItem();
    sceneItem177.Path = "Assets/Scenes/Fungus/Fungus3_02.unity";
    sceneItem177.Name = "Fungus3_02";
    sceneItem177.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left3" }
    };
    sceneItemArray[176 /*0xB0*/] = sceneItem177;
    WorldNavigation.SceneItem sceneItem178 = new WorldNavigation.SceneItem();
    sceneItem178.Path = "Assets/Scenes/Fungus/Fungus3_03.unity";
    sceneItem178.Name = "Fungus3_03";
    sceneItem178.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[177] = sceneItem178;
    WorldNavigation.SceneItem sceneItem179 = new WorldNavigation.SceneItem();
    sceneItem179.Path = "Assets/Scenes/Fungus/Fungus3_04.unity";
    sceneItem179.Name = "Fungus3_04";
    sceneItem179.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[178] = sceneItem179;
    WorldNavigation.SceneItem sceneItem180 = new WorldNavigation.SceneItem();
    sceneItem180.Path = "Assets/Scenes/Fungus/Fungus3_05.unity";
    sceneItem180.Name = "Fungus3_05";
    sceneItem180.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[179] = sceneItem180;
    WorldNavigation.SceneItem sceneItem181 = new WorldNavigation.SceneItem();
    sceneItem181.Path = "Assets/Scenes/Fungus/Fungus3_08.unity";
    sceneItem181.Name = "Fungus3_08";
    sceneItem181.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[180] = sceneItem181;
    WorldNavigation.SceneItem sceneItem182 = new WorldNavigation.SceneItem();
    sceneItem182.Path = "Assets/Scenes/Fungus/Fungus3_10.unity";
    sceneItem182.Name = "Fungus3_10";
    sceneItem182.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[181] = sceneItem182;
    WorldNavigation.SceneItem sceneItem183 = new WorldNavigation.SceneItem();
    sceneItem183.Path = "Assets/Scenes/Fungus/Fungus3_11.unity";
    sceneItem183.Name = "Fungus3_11";
    sceneItem183.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[182] = sceneItem183;
    WorldNavigation.SceneItem sceneItem184 = new WorldNavigation.SceneItem();
    sceneItem184.Path = "Assets/Scenes/Fungus/Fungus3_13.unity";
    sceneItem184.Name = "Fungus3_13";
    sceneItem184.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left3" }
    };
    sceneItemArray[183] = sceneItem184;
    WorldNavigation.SceneItem sceneItem185 = new WorldNavigation.SceneItem();
    sceneItem185.Path = "Assets/Scenes/Fungus/Fungus3_21.unity";
    sceneItem185.Name = "Fungus3_21";
    sceneItem185.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[184] = sceneItem185;
    WorldNavigation.SceneItem sceneItem186 = new WorldNavigation.SceneItem();
    sceneItem186.Path = "Assets/Scenes/Fungus/Fungus3_22.unity";
    sceneItem186.Name = "Fungus3_22";
    sceneItem186.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[185] = sceneItem186;
    WorldNavigation.SceneItem sceneItem187 = new WorldNavigation.SceneItem();
    sceneItem187.Path = "Assets/Scenes/Fungus/Fungus3_23.unity";
    sceneItem187.Name = "Fungus3_23";
    sceneItem187.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[186] = sceneItem187;
    WorldNavigation.SceneItem sceneItem188 = new WorldNavigation.SceneItem();
    sceneItem188.Path = "Assets/Scenes/Fungus/Fungus3_24.unity";
    sceneItem188.Name = "Fungus3_24";
    sceneItem188.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[187] = sceneItem188;
    WorldNavigation.SceneItem sceneItem189 = new WorldNavigation.SceneItem();
    sceneItem189.Path = "Assets/Scenes/Fungus/Fungus3_25.unity";
    sceneItem189.Name = "Fungus3_25";
    sceneItem189.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[188] = sceneItem189;
    WorldNavigation.SceneItem sceneItem190 = new WorldNavigation.SceneItem();
    sceneItem190.Path = "Assets/Scenes/Fungus/Fungus3_25b.unity";
    sceneItem190.Name = "Fungus3_25b";
    sceneItem190.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[189] = sceneItem190;
    WorldNavigation.SceneItem sceneItem191 = new WorldNavigation.SceneItem();
    sceneItem191.Path = "Assets/Scenes/Fungus/Fungus3_26.unity";
    sceneItem191.Name = "Fungus3_26";
    sceneItem191.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left3" }
    };
    sceneItemArray[190] = sceneItem191;
    WorldNavigation.SceneItem sceneItem192 = new WorldNavigation.SceneItem();
    sceneItem192.Path = "Assets/Scenes/Fungus/Fungus3_27.unity";
    sceneItem192.Name = "Fungus3_27";
    sceneItem192.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[191] = sceneItem192;
    WorldNavigation.SceneItem sceneItem193 = new WorldNavigation.SceneItem();
    sceneItem193.Path = "Assets/Scenes/Fungus/Fungus3_28.unity";
    sceneItem193.Name = "Fungus3_28";
    sceneItem193.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[192 /*0xC0*/] = sceneItem193;
    WorldNavigation.SceneItem sceneItem194 = new WorldNavigation.SceneItem();
    sceneItem194.Path = "Assets/Scenes/Fungus/Fungus3_30.unity";
    sceneItem194.Name = "Fungus3_30";
    sceneItem194.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[193] = sceneItem194;
    WorldNavigation.SceneItem sceneItem195 = new WorldNavigation.SceneItem();
    sceneItem195.Path = "Assets/Scenes/Fungus/Fungus3_34.unity";
    sceneItem195.Name = "Fungus3_34";
    sceneItem195.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[194] = sceneItem195;
    WorldNavigation.SceneItem sceneItem196 = new WorldNavigation.SceneItem();
    sceneItem196.Path = "Assets/Scenes/Fungus/Fungus3_35.unity";
    sceneItem196.Name = "Fungus3_35";
    sceneItem196.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[195] = sceneItem196;
    WorldNavigation.SceneItem sceneItem197 = new WorldNavigation.SceneItem();
    sceneItem197.Path = "Assets/Scenes/Fungus/Fungus3_39.unity";
    sceneItem197.Name = "Fungus3_39";
    sceneItem197.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[196] = sceneItem197;
    WorldNavigation.SceneItem sceneItem198 = new WorldNavigation.SceneItem();
    sceneItem198.Path = "Assets/Scenes/Fungus/Fungus3_40.unity";
    sceneItem198.Name = "Fungus3_40";
    sceneItem198.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      }
    };
    sceneItemArray[197] = sceneItem198;
    WorldNavigation.SceneItem sceneItem199 = new WorldNavigation.SceneItem();
    sceneItem199.Path = "Assets/Scenes/Fungus/Fungus3_44.unity";
    sceneItem199.Name = "Fungus3_44";
    sceneItem199.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[198] = sceneItem199;
    WorldNavigation.SceneItem sceneItem200 = new WorldNavigation.SceneItem();
    sceneItem200.Path = "Assets/Scenes/Fungus/Fungus3_47.unity";
    sceneItem200.Name = "Fungus3_47";
    sceneItem200.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[199] = sceneItem200;
    WorldNavigation.SceneItem sceneItem201 = new WorldNavigation.SceneItem();
    sceneItem201.Path = "Assets/Scenes/Fungus/Fungus3_48.unity";
    sceneItem201.Name = "Fungus3_48";
    sceneItem201.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[200] = sceneItem201;
    WorldNavigation.SceneItem sceneItem202 = new WorldNavigation.SceneItem();
    sceneItem202.Path = "Assets/Scenes/Fungus/Fungus3_49.unity";
    sceneItem202.Name = "Fungus3_49";
    sceneItem202.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[201] = sceneItem202;
    WorldNavigation.SceneItem sceneItem203 = new WorldNavigation.SceneItem();
    sceneItem203.Path = "Assets/Scenes/Fungus/Fungus3_50.unity";
    sceneItem203.Name = "Fungus3_50";
    sceneItem203.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[202] = sceneItem203;
    WorldNavigation.SceneItem sceneItem204 = new WorldNavigation.SceneItem();
    sceneItem204.Path = "Assets/Scenes/Fungus/Fungus3_archive.unity";
    sceneItem204.Name = "Fungus3_archive";
    sceneItem204.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[203] = sceneItem204;
    WorldNavigation.SceneItem sceneItem205 = new WorldNavigation.SceneItem();
    sceneItem205.Path = "Assets/Scenes/Fungus/Fungus3_archive_02.unity";
    sceneItem205.Name = "Fungus3_archive_02";
    sceneItem205.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      }
    };
    sceneItemArray[204] = sceneItem205;
    WorldNavigation.SceneItem sceneItem206 = new WorldNavigation.SceneItem();
    sceneItem206.Path = "Assets/Scenes/Cliffs/Cliffs_01.unity";
    sceneItem206.Name = "Cliffs_01";
    sceneItem206.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right4" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right3" }
    };
    sceneItemArray[205] = sceneItem206;
    WorldNavigation.SceneItem sceneItem207 = new WorldNavigation.SceneItem();
    sceneItem207.Path = "Assets/Scenes/Cliffs/Cliffs_02.unity";
    sceneItem207.Name = "Cliffs_02";
    sceneItem207.Transitions = new WorldNavigation.TransitionItem[6]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[206] = sceneItem207;
    WorldNavigation.SceneItem sceneItem208 = new WorldNavigation.SceneItem();
    sceneItem208.Path = "Assets/Scenes/Cliffs/Cliffs_03.unity";
    sceneItem208.Name = "Cliffs_03";
    sceneItem208.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[207] = sceneItem208;
    WorldNavigation.SceneItem sceneItem209 = new WorldNavigation.SceneItem();
    sceneItem209.Path = "Assets/Scenes/Cliffs/Cliffs_04.unity";
    sceneItem209.Name = "Cliffs_04";
    sceneItem209.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[208 /*0xD0*/] = sceneItem209;
    WorldNavigation.SceneItem sceneItem210 = new WorldNavigation.SceneItem();
    sceneItem210.Path = "Assets/Scenes/Cliffs/Cliffs_05.unity";
    sceneItem210.Name = "Cliffs_05";
    sceneItem210.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[209] = sceneItem210;
    WorldNavigation.SceneItem sceneItem211 = new WorldNavigation.SceneItem();
    sceneItem211.Path = "Assets/Scenes/Cliffs/Cliffs_06.unity";
    sceneItem211.Name = "Cliffs_06";
    sceneItem211.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[210] = sceneItem211;
    WorldNavigation.SceneItem sceneItem212 = new WorldNavigation.SceneItem();
    sceneItem212.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_02.unity";
    sceneItem212.Name = "RestingGrounds_02";
    sceneItem212.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[211] = sceneItem212;
    WorldNavigation.SceneItem sceneItem213 = new WorldNavigation.SceneItem();
    sceneItem213.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_04.unity";
    sceneItem213.Name = "RestingGrounds_04";
    sceneItem213.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[212] = sceneItem213;
    WorldNavigation.SceneItem sceneItem214 = new WorldNavigation.SceneItem();
    sceneItem214.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_05.unity";
    sceneItem214.Name = "RestingGrounds_05";
    sceneItem214.Transitions = new WorldNavigation.TransitionItem[6]
    {
      new WorldNavigation.TransitionItem() { Name = "left3" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[213] = sceneItem214;
    WorldNavigation.SceneItem sceneItem215 = new WorldNavigation.SceneItem();
    sceneItem215.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_06.unity";
    sceneItem215.Name = "RestingGrounds_06";
    sceneItem215.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[214] = sceneItem215;
    WorldNavigation.SceneItem sceneItem216 = new WorldNavigation.SceneItem();
    sceneItem216.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_07.unity";
    sceneItem216.Name = "RestingGrounds_07";
    sceneItem216.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      }
    };
    sceneItemArray[215] = sceneItem216;
    WorldNavigation.SceneItem sceneItem217 = new WorldNavigation.SceneItem();
    sceneItem217.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_08.unity";
    sceneItem217.Name = "RestingGrounds_08";
    sceneItem217.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[216] = sceneItem217;
    WorldNavigation.SceneItem sceneItem218 = new WorldNavigation.SceneItem();
    sceneItem218.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_09.unity";
    sceneItem218.Name = "RestingGrounds_09";
    sceneItem218.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      }
    };
    sceneItemArray[217] = sceneItem218;
    WorldNavigation.SceneItem sceneItem219 = new WorldNavigation.SceneItem();
    sceneItem219.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_10.unity";
    sceneItem219.Name = "RestingGrounds_10";
    sceneItem219.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "top2" }
    };
    sceneItemArray[218] = sceneItem219;
    WorldNavigation.SceneItem sceneItem220 = new WorldNavigation.SceneItem();
    sceneItem220.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_12.unity";
    sceneItem220.Name = "RestingGrounds_12";
    sceneItem220.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_Mansion"
      },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[219] = sceneItem220;
    WorldNavigation.SceneItem sceneItem221 = new WorldNavigation.SceneItem();
    sceneItem221.Path = "Assets/Scenes/Resting Grounds/RestingGrounds_17.unity";
    sceneItem221.Name = "RestingGrounds_17";
    sceneItem221.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[220] = sceneItem221;
    WorldNavigation.SceneItem sceneItem222 = new WorldNavigation.SceneItem();
    sceneItem222.Path = "Assets/Scenes/Mines/Mines_01.unity";
    sceneItem222.Name = "Mines_01";
    sceneItem222.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[221] = sceneItem222;
    WorldNavigation.SceneItem sceneItem223 = new WorldNavigation.SceneItem();
    sceneItem223.Path = "Assets/Scenes/Mines/Mines_02.unity";
    sceneItem223.Name = "Mines_02";
    sceneItem223.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top2" }
    };
    sceneItemArray[222] = sceneItem223;
    WorldNavigation.SceneItem sceneItem224 = new WorldNavigation.SceneItem();
    sceneItem224.Path = "Assets/Scenes/Mines/Mines_03.unity";
    sceneItem224.Name = "Mines_03";
    sceneItem224.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[223] = sceneItem224;
    WorldNavigation.SceneItem sceneItem225 = new WorldNavigation.SceneItem();
    sceneItem225.Path = "Assets/Scenes/Mines/Mines_04.unity";
    sceneItem225.Name = "Mines_04";
    sceneItem225.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left3" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[224 /*0xE0*/] = sceneItem225;
    WorldNavigation.SceneItem sceneItem226 = new WorldNavigation.SceneItem();
    sceneItem226.Path = "Assets/Scenes/Mines/Mines_05.unity";
    sceneItem226.Name = "Mines_05";
    sceneItem226.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[225] = sceneItem226;
    WorldNavigation.SceneItem sceneItem227 = new WorldNavigation.SceneItem();
    sceneItem227.Path = "Assets/Scenes/Mines/Mines_06.unity";
    sceneItem227.Name = "Mines_06";
    sceneItem227.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[226] = sceneItem227;
    WorldNavigation.SceneItem sceneItem228 = new WorldNavigation.SceneItem();
    sceneItem228.Path = "Assets/Scenes/Mines/Mines_07.unity";
    sceneItem228.Name = "Mines_07";
    sceneItem228.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[227] = sceneItem228;
    WorldNavigation.SceneItem sceneItem229 = new WorldNavigation.SceneItem();
    sceneItem229.Path = "Assets/Scenes/Mines/Mines_10.unity";
    sceneItem229.Name = "Mines_10";
    sceneItem229.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[228] = sceneItem229;
    WorldNavigation.SceneItem sceneItem230 = new WorldNavigation.SceneItem();
    sceneItem230.Path = "Assets/Scenes/Mines/Mines_11.unity";
    sceneItem230.Name = "Mines_11";
    sceneItem230.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[229] = sceneItem230;
    WorldNavigation.SceneItem sceneItem231 = new WorldNavigation.SceneItem();
    sceneItem231.Path = "Assets/Scenes/Mines/Mines_13.unity";
    sceneItem231.Name = "Mines_13";
    sceneItem231.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[230] = sceneItem231;
    WorldNavigation.SceneItem sceneItem232 = new WorldNavigation.SceneItem();
    sceneItem232.Path = "Assets/Scenes/Mines/Mines_16.unity";
    sceneItem232.Name = "Mines_16";
    sceneItem232.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[231] = sceneItem232;
    WorldNavigation.SceneItem sceneItem233 = new WorldNavigation.SceneItem();
    sceneItem233.Path = "Assets/Scenes/Mines/Mines_17.unity";
    sceneItem233.Name = "Mines_17";
    sceneItem233.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[232] = sceneItem233;
    WorldNavigation.SceneItem sceneItem234 = new WorldNavigation.SceneItem();
    sceneItem234.Path = "Assets/Scenes/Mines/Mines_18.unity";
    sceneItem234.Name = "Mines_18";
    sceneItem234.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[233] = sceneItem234;
    WorldNavigation.SceneItem sceneItem235 = new WorldNavigation.SceneItem();
    sceneItem235.Path = "Assets/Scenes/Mines/Mines_19.unity";
    sceneItem235.Name = "Mines_19";
    sceneItem235.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[234] = sceneItem235;
    WorldNavigation.SceneItem sceneItem236 = new WorldNavigation.SceneItem();
    sceneItem236.Path = "Assets/Scenes/Mines/Mines_20.unity";
    sceneItem236.Name = "Mines_20";
    sceneItem236.Transitions = new WorldNavigation.TransitionItem[6]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "left3" }
    };
    sceneItemArray[235] = sceneItem236;
    WorldNavigation.SceneItem sceneItem237 = new WorldNavigation.SceneItem();
    sceneItem237.Path = "Assets/Scenes/Mines/Mines_23.unity";
    sceneItem237.Name = "Mines_23";
    sceneItem237.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[236] = sceneItem237;
    WorldNavigation.SceneItem sceneItem238 = new WorldNavigation.SceneItem();
    sceneItem238.Path = "Assets/Scenes/Mines/Mines_24.unity";
    sceneItem238.Name = "Mines_24";
    sceneItem238.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[237] = sceneItem238;
    WorldNavigation.SceneItem sceneItem239 = new WorldNavigation.SceneItem();
    sceneItem239.Path = "Assets/Scenes/Mines/Mines_25.unity";
    sceneItem239.Name = "Mines_25";
    sceneItem239.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[238] = sceneItem239;
    WorldNavigation.SceneItem sceneItem240 = new WorldNavigation.SceneItem();
    sceneItem240.Path = "Assets/Scenes/Mines/Mines_28.unity";
    sceneItem240.Name = "Mines_28";
    sceneItem240.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[239] = sceneItem240;
    WorldNavigation.SceneItem sceneItem241 = new WorldNavigation.SceneItem();
    sceneItem241.Path = "Assets/Scenes/Mines/Mines_29.unity";
    sceneItem241.Name = "Mines_29";
    sceneItem241.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[240 /*0xF0*/] = sceneItem241;
    WorldNavigation.SceneItem sceneItem242 = new WorldNavigation.SceneItem();
    sceneItem242.Path = "Assets/Scenes/Mines/Mines_30.unity";
    sceneItem242.Name = "Mines_30";
    sceneItem242.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[241] = sceneItem242;
    WorldNavigation.SceneItem sceneItem243 = new WorldNavigation.SceneItem();
    sceneItem243.Path = "Assets/Scenes/Mines/Mines_31.unity";
    sceneItem243.Name = "Mines_31";
    sceneItem243.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[242] = sceneItem243;
    WorldNavigation.SceneItem sceneItem244 = new WorldNavigation.SceneItem();
    sceneItem244.Path = "Assets/Scenes/Mines/Mines_32.unity";
    sceneItem244.Name = "Mines_32";
    sceneItem244.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[243] = sceneItem244;
    WorldNavigation.SceneItem sceneItem245 = new WorldNavigation.SceneItem();
    sceneItem245.Path = "Assets/Scenes/Mines/Mines_33.unity";
    sceneItem245.Name = "Mines_33";
    sceneItem245.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[244] = sceneItem245;
    WorldNavigation.SceneItem sceneItem246 = new WorldNavigation.SceneItem();
    sceneItem246.Path = "Assets/Scenes/Mines/Mines_34.unity";
    sceneItem246.Name = "Mines_34";
    sceneItem246.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[245] = sceneItem246;
    WorldNavigation.SceneItem sceneItem247 = new WorldNavigation.SceneItem();
    sceneItem247.Path = "Assets/Scenes/Mines/Mines_35.unity";
    sceneItem247.Name = "Mines_35";
    sceneItem247.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[246] = sceneItem247;
    WorldNavigation.SceneItem sceneItem248 = new WorldNavigation.SceneItem();
    sceneItem248.Path = "Assets/Scenes/Mines/Mines_36.unity";
    sceneItem248.Name = "Mines_36";
    sceneItem248.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[247] = sceneItem248;
    WorldNavigation.SceneItem sceneItem249 = new WorldNavigation.SceneItem();
    sceneItem249.Path = "Assets/Scenes/Mines/Mines_37.unity";
    sceneItem249.Name = "Mines_37";
    sceneItem249.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[248] = sceneItem249;
    WorldNavigation.SceneItem sceneItem250 = new WorldNavigation.SceneItem();
    sceneItem250.Path = "Assets/Scenes/Deepnest/Deepnest_01.unity";
    sceneItem250.Name = "Deepnest_01";
    sceneItem250.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[249] = sceneItem250;
    WorldNavigation.SceneItem sceneItem251 = new WorldNavigation.SceneItem();
    sceneItem251.Path = "Assets/Scenes/Deepnest/Deepnest_01b.unity";
    sceneItem251.Name = "Deepnest_01b";
    sceneItem251.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "top2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[250] = sceneItem251;
    WorldNavigation.SceneItem sceneItem252 = new WorldNavigation.SceneItem();
    sceneItem252.Path = "Assets/Scenes/Deepnest/Deepnest_02.unity";
    sceneItem252.Name = "Deepnest_02";
    sceneItem252.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[251] = sceneItem252;
    WorldNavigation.SceneItem sceneItem253 = new WorldNavigation.SceneItem();
    sceneItem253.Path = "Assets/Scenes/Deepnest/Deepnest_03.unity";
    sceneItem253.Name = "Deepnest_03";
    sceneItem253.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[252] = sceneItem253;
    WorldNavigation.SceneItem sceneItem254 = new WorldNavigation.SceneItem();
    sceneItem254.Path = "Assets/Scenes/Deepnest/Deepnest_09.unity";
    sceneItem254.Name = "Deepnest_09";
    sceneItem254.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      }
    };
    sceneItemArray[253] = sceneItem254;
    WorldNavigation.SceneItem sceneItem255 = new WorldNavigation.SceneItem();
    sceneItem255.Path = "Assets/Scenes/Deepnest/Deepnest_10.unity";
    sceneItem255.Name = "Deepnest_10";
    sceneItem255.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "door2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right3" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[254] = sceneItem255;
    WorldNavigation.SceneItem sceneItem256 = new WorldNavigation.SceneItem();
    sceneItem256.Path = "Assets/Scenes/Deepnest/Deepnest_14.unity";
    sceneItem256.Name = "Deepnest_14";
    sceneItem256.Transitions = new WorldNavigation.TransitionItem[7]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "left1 (2)" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1 (1)" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1 (3)" }
    };
    sceneItemArray[(int) byte.MaxValue] = sceneItem256;
    WorldNavigation.SceneItem sceneItem257 = new WorldNavigation.SceneItem();
    sceneItem257.Path = "Assets/Scenes/Deepnest/Deepnest_16.unity";
    sceneItem257.Name = "Deepnest_16";
    sceneItem257.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[256 /*0x0100*/] = sceneItem257;
    WorldNavigation.SceneItem sceneItem258 = new WorldNavigation.SceneItem();
    sceneItem258.Path = "Assets/Scenes/Deepnest/Deepnest_17.unity";
    sceneItem258.Name = "Deepnest_17";
    sceneItem258.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[257] = sceneItem258;
    WorldNavigation.SceneItem sceneItem259 = new WorldNavigation.SceneItem();
    sceneItem259.Path = "Assets/Scenes/Deepnest/Deepnest_26.unity";
    sceneItem259.Name = "Deepnest_26";
    sceneItem259.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "right1 (1)" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right1 (2)" },
      new WorldNavigation.TransitionItem() { Name = "right1 (3)" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[258] = sceneItem259;
    WorldNavigation.SceneItem sceneItem260 = new WorldNavigation.SceneItem();
    sceneItem260.Path = "Assets/Scenes/Deepnest/Deepnest_30.unity";
    sceneItem260.Name = "Deepnest_30";
    sceneItem260.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[259] = sceneItem260;
    WorldNavigation.SceneItem sceneItem261 = new WorldNavigation.SceneItem();
    sceneItem261.Path = "Assets/Scenes/Deepnest/Deepnest_31.unity";
    sceneItem261.Name = "Deepnest_31";
    sceneItem261.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[260] = sceneItem261;
    WorldNavigation.SceneItem sceneItem262 = new WorldNavigation.SceneItem();
    sceneItem262.Path = "Assets/Scenes/Deepnest/Deepnest_32.unity";
    sceneItem262.Name = "Deepnest_32";
    sceneItem262.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[261] = sceneItem262;
    WorldNavigation.SceneItem sceneItem263 = new WorldNavigation.SceneItem();
    sceneItem263.Path = "Assets/Scenes/Deepnest/Deepnest_33.unity";
    sceneItem263.Name = "Deepnest_33";
    sceneItem263.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "top2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[262] = sceneItem263;
    WorldNavigation.SceneItem sceneItem264 = new WorldNavigation.SceneItem();
    sceneItem264.Path = "Assets/Scenes/Deepnest/Deepnest_34.unity";
    sceneItem264.Name = "Deepnest_34";
    sceneItem264.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[263] = sceneItem264;
    WorldNavigation.SceneItem sceneItem265 = new WorldNavigation.SceneItem();
    sceneItem265.Path = "Assets/Scenes/Deepnest/Deepnest_35.unity";
    sceneItem265.Name = "Deepnest_35";
    sceneItem265.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[264] = sceneItem265;
    WorldNavigation.SceneItem sceneItem266 = new WorldNavigation.SceneItem();
    sceneItem266.Path = "Assets/Scenes/Deepnest/Deepnest_36.unity";
    sceneItem266.Name = "Deepnest_36";
    sceneItem266.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[265] = sceneItem266;
    WorldNavigation.SceneItem sceneItem267 = new WorldNavigation.SceneItem();
    sceneItem267.Path = "Assets/Scenes/Deepnest/Deepnest_37.unity";
    sceneItem267.Name = "Deepnest_37";
    sceneItem267.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[266] = sceneItem267;
    WorldNavigation.SceneItem sceneItem268 = new WorldNavigation.SceneItem();
    sceneItem268.Path = "Assets/Scenes/Deepnest/Deepnest_38.unity";
    sceneItem268.Name = "Deepnest_38";
    sceneItem268.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[267] = sceneItem268;
    WorldNavigation.SceneItem sceneItem269 = new WorldNavigation.SceneItem();
    sceneItem269.Path = "Assets/Scenes/Deepnest/Deepnest_39.unity";
    sceneItem269.Name = "Deepnest_39";
    sceneItem269.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[268] = sceneItem269;
    WorldNavigation.SceneItem sceneItem270 = new WorldNavigation.SceneItem();
    sceneItem270.Path = "Assets/Scenes/Deepnest/Deepnest_40.unity";
    sceneItem270.Name = "Deepnest_40";
    sceneItem270.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[269] = sceneItem270;
    WorldNavigation.SceneItem sceneItem271 = new WorldNavigation.SceneItem();
    sceneItem271.Path = "Assets/Scenes/Deepnest/Deepnest_41.unity";
    sceneItem271.Name = "Deepnest_41";
    sceneItem271.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[270] = sceneItem271;
    WorldNavigation.SceneItem sceneItem272 = new WorldNavigation.SceneItem();
    sceneItem272.Path = "Assets/Scenes/Deepnest/Deepnest_42.unity";
    sceneItem272.Name = "Deepnest_42";
    sceneItem272.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[271] = sceneItem272;
    WorldNavigation.SceneItem sceneItem273 = new WorldNavigation.SceneItem();
    sceneItem273.Path = "Assets/Scenes/Deepnest/Deepnest_43.unity";
    sceneItem273.Name = "Deepnest_43";
    sceneItem273.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[272] = sceneItem273;
    WorldNavigation.SceneItem sceneItem274 = new WorldNavigation.SceneItem();
    sceneItem274.Path = "Assets/Scenes/Deepnest/Deepnest_44.unity";
    sceneItem274.Name = "Deepnest_44";
    sceneItem274.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[273] = sceneItem274;
    WorldNavigation.SceneItem sceneItem275 = new WorldNavigation.SceneItem();
    sceneItem275.Path = "Assets/Scenes/Deepnest/Deepnest_45_v02.unity";
    sceneItem275.Name = "Deepnest_45_v02";
    sceneItem275.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[274] = sceneItem275;
    WorldNavigation.SceneItem sceneItem276 = new WorldNavigation.SceneItem();
    sceneItem276.Path = "Assets/Scenes/Deepnest/Deepnest_Spider_Town.unity";
    sceneItem276.Name = "Deepnest_Spider_Town";
    sceneItem276.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      }
    };
    sceneItemArray[275] = sceneItem276;
    WorldNavigation.SceneItem sceneItem277 = new WorldNavigation.SceneItem();
    sceneItem277.Path = "Assets/Scenes/Room_spider_small.unity";
    sceneItem277.Name = "Room_spider_small";
    sceneItem277.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[276] = sceneItem277;
    WorldNavigation.SceneItem sceneItem278 = new WorldNavigation.SceneItem();
    sceneItem278.Path = "Assets/Scenes/Deepnest/Deepnest_East_01.unity";
    sceneItem278.Name = "Deepnest_East_01";
    sceneItem278.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[277] = sceneItem278;
    WorldNavigation.SceneItem sceneItem279 = new WorldNavigation.SceneItem();
    sceneItem279.Path = "Assets/Scenes/Deepnest/Deepnest_East_02.unity";
    sceneItem279.Name = "Deepnest_East_02";
    sceneItem279.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[278] = sceneItem279;
    WorldNavigation.SceneItem sceneItem280 = new WorldNavigation.SceneItem();
    sceneItem280.Path = "Assets/Scenes/Deepnest/Deepnest_East_03.unity";
    sceneItem280.Name = "Deepnest_East_03";
    sceneItem280.Transitions = new WorldNavigation.TransitionItem[6]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top2" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[279] = sceneItem280;
    WorldNavigation.SceneItem sceneItem281 = new WorldNavigation.SceneItem();
    sceneItem281.Path = "Assets/Scenes/Deepnest/Deepnest_East_04.unity";
    sceneItem281.Name = "Deepnest_East_04";
    sceneItem281.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[280] = sceneItem281;
    WorldNavigation.SceneItem sceneItem282 = new WorldNavigation.SceneItem();
    sceneItem282.Path = "Assets/Scenes/Deepnest/Deepnest_East_06.unity";
    sceneItem282.Name = "Deepnest_East_06";
    sceneItem282.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[281] = sceneItem282;
    WorldNavigation.SceneItem sceneItem283 = new WorldNavigation.SceneItem();
    sceneItem283.Path = "Assets/Scenes/Deepnest/Deepnest_East_07.unity";
    sceneItem283.Name = "Deepnest_East_07";
    sceneItem283.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[282] = sceneItem283;
    WorldNavigation.SceneItem sceneItem284 = new WorldNavigation.SceneItem();
    sceneItem284.Path = "Assets/Scenes/Deepnest/Deepnest_East_08.unity";
    sceneItem284.Name = "Deepnest_East_08";
    sceneItem284.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[283] = sceneItem284;
    WorldNavigation.SceneItem sceneItem285 = new WorldNavigation.SceneItem();
    sceneItem285.Path = "Assets/Scenes/Deepnest/Deepnest_East_09.unity";
    sceneItem285.Name = "Deepnest_East_09";
    sceneItem285.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[284] = sceneItem285;
    WorldNavigation.SceneItem sceneItem286 = new WorldNavigation.SceneItem();
    sceneItem286.Path = "Assets/Scenes/Deepnest/Deepnest_East_10.unity";
    sceneItem286.Name = "Deepnest_East_10";
    sceneItem286.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[285] = sceneItem286;
    WorldNavigation.SceneItem sceneItem287 = new WorldNavigation.SceneItem();
    sceneItem287.Path = "Assets/Scenes/Deepnest/Deepnest_East_11.unity";
    sceneItem287.Name = "Deepnest_East_11";
    sceneItem287.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[286] = sceneItem287;
    WorldNavigation.SceneItem sceneItem288 = new WorldNavigation.SceneItem();
    sceneItem288.Path = "Assets/Scenes/Deepnest/Deepnest_East_12.unity";
    sceneItem288.Name = "Deepnest_East_12";
    sceneItem288.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_cutsceneReturn"
      }
    };
    sceneItemArray[287] = sceneItem288;
    WorldNavigation.SceneItem sceneItem289 = new WorldNavigation.SceneItem();
    sceneItem289.Path = "Assets/Scenes/Deepnest/Deepnest_East_13.unity";
    sceneItem289.Name = "Deepnest_East_13";
    sceneItem289.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[288] = sceneItem289;
    WorldNavigation.SceneItem sceneItem290 = new WorldNavigation.SceneItem();
    sceneItem290.Path = "Assets/Scenes/Deepnest/Deepnest_East_14.unity";
    sceneItem290.Name = "Deepnest_East_14";
    sceneItem290.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "top2" }
    };
    sceneItemArray[289] = sceneItem290;
    WorldNavigation.SceneItem sceneItem291 = new WorldNavigation.SceneItem();
    sceneItem291.Path = "Assets/Scenes/Deepnest/Deepnest_East_15.unity";
    sceneItem291.Name = "Deepnest_East_15";
    sceneItem291.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[290] = sceneItem291;
    WorldNavigation.SceneItem sceneItem292 = new WorldNavigation.SceneItem();
    sceneItem292.Path = "Assets/Scenes/Deepnest/Deepnest_East_16.unity";
    sceneItem292.Name = "Deepnest_East_16";
    sceneItem292.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[291] = sceneItem292;
    WorldNavigation.SceneItem sceneItem293 = new WorldNavigation.SceneItem();
    sceneItem293.Path = "Assets/Scenes/Deepnest/Deepnest_East_17.unity";
    sceneItem293.Name = "Deepnest_East_17";
    sceneItem293.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[292] = sceneItem293;
    WorldNavigation.SceneItem sceneItem294 = new WorldNavigation.SceneItem();
    sceneItem294.Path = "Assets/Scenes/Deepnest/Deepnest_East_18.unity";
    sceneItem294.Name = "Deepnest_East_18";
    sceneItem294.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[293] = sceneItem294;
    WorldNavigation.SceneItem sceneItem295 = new WorldNavigation.SceneItem();
    sceneItem295.Path = "Assets/Scenes/Deepnest/Deepnest_East_Hornet.unity";
    sceneItem295.Name = "Deepnest_East_Hornet";
    sceneItem295.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[294] = sceneItem295;
    WorldNavigation.SceneItem sceneItem296 = new WorldNavigation.SceneItem();
    sceneItem296.Path = "Assets/Scenes/Room_Wyrm.unity";
    sceneItem296.Name = "Room_Wyrm";
    sceneItem296.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[295] = sceneItem296;
    WorldNavigation.SceneItem sceneItem297 = new WorldNavigation.SceneItem();
    sceneItem297.Path = "Assets/Scenes/Abyss/Abyss_01.unity";
    sceneItem297.Name = "Abyss_01";
    sceneItem297.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left3" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[296] = sceneItem297;
    WorldNavigation.SceneItem sceneItem298 = new WorldNavigation.SceneItem();
    sceneItem298.Path = "Assets/Scenes/Abyss/Abyss_02.unity";
    sceneItem298.Name = "Abyss_02";
    sceneItem298.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[297] = sceneItem298;
    WorldNavigation.SceneItem sceneItem299 = new WorldNavigation.SceneItem();
    sceneItem299.Path = "Assets/Scenes/Abyss/Abyss_03.unity";
    sceneItem299.Name = "Abyss_03";
    sceneItem299.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "door_tram" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_tram_arrive"
      }
    };
    sceneItemArray[298] = sceneItem299;
    WorldNavigation.SceneItem sceneItem300 = new WorldNavigation.SceneItem();
    sceneItem300.Path = "Assets/Scenes/Abyss/Abyss_03_b.unity";
    sceneItem300.Name = "Abyss_03_b";
    sceneItem300.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "door_tram" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_tram_arrive"
      }
    };
    sceneItemArray[299] = sceneItem300;
    WorldNavigation.SceneItem sceneItem301 = new WorldNavigation.SceneItem();
    sceneItem301.Path = "Assets/Scenes/Abyss/Abyss_03_c.unity";
    sceneItem301.Name = "Abyss_03_c";
    sceneItem301.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "door_tram" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_tram_arrive"
      }
    };
    sceneItemArray[300] = sceneItem301;
    WorldNavigation.SceneItem sceneItem302 = new WorldNavigation.SceneItem();
    sceneItem302.Path = "Assets/Scenes/Abyss/Abyss_04.unity";
    sceneItem302.Name = "Abyss_04";
    sceneItem302.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[301] = sceneItem302;
    WorldNavigation.SceneItem sceneItem303 = new WorldNavigation.SceneItem();
    sceneItem303.Path = "Assets/Scenes/Abyss/Abyss_05.unity";
    sceneItem303.Name = "Abyss_05";
    sceneItem303.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[302] = sceneItem303;
    WorldNavigation.SceneItem sceneItem304 = new WorldNavigation.SceneItem();
    sceneItem304.Path = "Assets/Scenes/Abyss/Abyss_06_Core.unity";
    sceneItem304.Name = "Abyss_06_Core";
    sceneItem304.Transitions = new WorldNavigation.TransitionItem[7]
    {
      new WorldNavigation.TransitionItem() { Name = "left3" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem()
      {
        Name = "left1 extra"
      }
    };
    sceneItemArray[303] = sceneItem304;
    WorldNavigation.SceneItem sceneItem305 = new WorldNavigation.SceneItem();
    sceneItem305.Path = "Assets/Scenes/Abyss/Abyss_08.unity";
    sceneItem305.Name = "Abyss_08";
    sceneItem305.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[304] = sceneItem305;
    WorldNavigation.SceneItem sceneItem306 = new WorldNavigation.SceneItem();
    sceneItem306.Path = "Assets/Scenes/Abyss/Abyss_09.unity";
    sceneItem306.Name = "Abyss_09";
    sceneItem306.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right3" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[305] = sceneItem306;
    WorldNavigation.SceneItem sceneItem307 = new WorldNavigation.SceneItem();
    sceneItem307.Path = "Assets/Scenes/Abyss/Abyss_10.unity";
    sceneItem307.Name = "Abyss_10";
    sceneItem307.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[306] = sceneItem307;
    WorldNavigation.SceneItem sceneItem308 = new WorldNavigation.SceneItem();
    sceneItem308.Path = "Assets/Scenes/Abyss/Abyss_12.unity";
    sceneItem308.Name = "Abyss_12";
    sceneItem308.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[307] = sceneItem308;
    WorldNavigation.SceneItem sceneItem309 = new WorldNavigation.SceneItem();
    sceneItem309.Path = "Assets/Scenes/Abyss/Abyss_15.unity";
    sceneItem309.Name = "Abyss_15";
    sceneItem309.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[308] = sceneItem309;
    WorldNavigation.SceneItem sceneItem310 = new WorldNavigation.SceneItem();
    sceneItem310.Path = "Assets/Scenes/Abyss/Abyss_16.unity";
    sceneItem310.Name = "Abyss_16";
    sceneItem310.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[309] = sceneItem310;
    WorldNavigation.SceneItem sceneItem311 = new WorldNavigation.SceneItem();
    sceneItem311.Path = "Assets/Scenes/Abyss/Abyss_17.unity";
    sceneItem311.Name = "Abyss_17";
    sceneItem311.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[310] = sceneItem311;
    WorldNavigation.SceneItem sceneItem312 = new WorldNavigation.SceneItem();
    sceneItem312.Path = "Assets/Scenes/Abyss/Abyss_18.unity";
    sceneItem312.Name = "Abyss_18";
    sceneItem312.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[311] = sceneItem312;
    WorldNavigation.SceneItem sceneItem313 = new WorldNavigation.SceneItem();
    sceneItem313.Path = "Assets/Scenes/Abyss/Abyss_19.unity";
    sceneItem313.Name = "Abyss_19";
    sceneItem313.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "bot2" }
    };
    sceneItemArray[312] = sceneItem313;
    WorldNavigation.SceneItem sceneItem314 = new WorldNavigation.SceneItem();
    sceneItem314.Path = "Assets/Scenes/Abyss/Abyss_20.unity";
    sceneItem314.Name = "Abyss_20";
    sceneItem314.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top2" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[313] = sceneItem314;
    WorldNavigation.SceneItem sceneItem315 = new WorldNavigation.SceneItem();
    sceneItem315.Path = "Assets/Scenes/Abyss/Abyss_21.unity";
    sceneItem315.Name = "Abyss_21";
    sceneItem315.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[314] = sceneItem315;
    WorldNavigation.SceneItem sceneItem316 = new WorldNavigation.SceneItem();
    sceneItem316.Path = "Assets/Scenes/Abyss/Abyss_22.unity";
    sceneItem316.Name = "Abyss_22";
    sceneItem316.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_stagExit"
      }
    };
    sceneItemArray[315] = sceneItem316;
    WorldNavigation.SceneItem sceneItem317 = new WorldNavigation.SceneItem();
    sceneItem317.Path = "Assets/Scenes/Abyss/Abyss_Lighthouse_room.unity";
    sceneItem317.Name = "Abyss_Lighthouse_room";
    sceneItem317.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[316] = sceneItem317;
    WorldNavigation.SceneItem sceneItem318 = new WorldNavigation.SceneItem();
    sceneItem318.Path = "Assets/Scenes/Room_Queen.unity";
    sceneItem318.Name = "Room_Queen";
    sceneItem318.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[317] = sceneItem318;
    WorldNavigation.SceneItem sceneItem319 = new WorldNavigation.SceneItem();
    sceneItem319.Path = "Assets/Scenes/Waterways/Waterways_01.unity";
    sceneItem319.Name = "Waterways_01";
    sceneItem319.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[318] = sceneItem319;
    WorldNavigation.SceneItem sceneItem320 = new WorldNavigation.SceneItem();
    sceneItem320.Path = "Assets/Scenes/Waterways/Waterways_02.unity";
    sceneItem320.Name = "Waterways_02";
    sceneItem320.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "top2" },
      new WorldNavigation.TransitionItem() { Name = "top3" }
    };
    sceneItemArray[319] = sceneItem320;
    WorldNavigation.SceneItem sceneItem321 = new WorldNavigation.SceneItem();
    sceneItem321.Path = "Assets/Scenes/Waterways/Waterways_03.unity";
    sceneItem321.Name = "Waterways_03";
    sceneItem321.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[320] = sceneItem321;
    WorldNavigation.SceneItem sceneItem322 = new WorldNavigation.SceneItem();
    sceneItem322.Path = "Assets/Scenes/Waterways/Waterways_04.unity";
    sceneItem322.Name = "Waterways_04";
    sceneItem322.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[321] = sceneItem322;
    WorldNavigation.SceneItem sceneItem323 = new WorldNavigation.SceneItem();
    sceneItem323.Path = "Assets/Scenes/Waterways/Waterways_04b.unity";
    sceneItem323.Name = "Waterways_04b";
    sceneItem323.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[322] = sceneItem323;
    WorldNavigation.SceneItem sceneItem324 = new WorldNavigation.SceneItem();
    sceneItem324.Path = "Assets/Scenes/Waterways/Waterways_05.unity";
    sceneItem324.Name = "Waterways_05";
    sceneItem324.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[323] = sceneItem324;
    WorldNavigation.SceneItem sceneItem325 = new WorldNavigation.SceneItem();
    sceneItem325.Path = "Assets/Scenes/Waterways/Waterways_06.unity";
    sceneItem325.Name = "Waterways_06";
    sceneItem325.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[324] = sceneItem325;
    WorldNavigation.SceneItem sceneItem326 = new WorldNavigation.SceneItem();
    sceneItem326.Path = "Assets/Scenes/Waterways/Waterways_07.unity";
    sceneItem326.Name = "Waterways_07";
    sceneItem326.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[325] = sceneItem326;
    WorldNavigation.SceneItem sceneItem327 = new WorldNavigation.SceneItem();
    sceneItem327.Path = "Assets/Scenes/Waterways/Waterways_08.unity";
    sceneItem327.Name = "Waterways_08";
    sceneItem327.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[326] = sceneItem327;
    WorldNavigation.SceneItem sceneItem328 = new WorldNavigation.SceneItem();
    sceneItem328.Path = "Assets/Scenes/Waterways/Waterways_09.unity";
    sceneItem328.Name = "Waterways_09";
    sceneItem328.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[327] = sceneItem328;
    WorldNavigation.SceneItem sceneItem329 = new WorldNavigation.SceneItem();
    sceneItem329.Path = "Assets/Scenes/Waterways/Waterways_12.unity";
    sceneItem329.Name = "Waterways_12";
    sceneItem329.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[328] = sceneItem329;
    WorldNavigation.SceneItem sceneItem330 = new WorldNavigation.SceneItem();
    sceneItem330.Path = "Assets/Scenes/Waterways/Waterways_13.unity";
    sceneItem330.Name = "Waterways_13";
    sceneItem330.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[329] = sceneItem330;
    WorldNavigation.SceneItem sceneItem331 = new WorldNavigation.SceneItem();
    sceneItem331.Path = "Assets/Scenes/Waterways/Waterways_14.unity";
    sceneItem331.Name = "Waterways_14";
    sceneItem331.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "bot2" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[330] = sceneItem331;
    WorldNavigation.SceneItem sceneItem332 = new WorldNavigation.SceneItem();
    sceneItem332.Path = "Assets/Scenes/Waterways/Waterways_15.unity";
    sceneItem332.Name = "Waterways_15";
    sceneItem332.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[331] = sceneItem332;
    WorldNavigation.SceneItem sceneItem333 = new WorldNavigation.SceneItem();
    sceneItem333.Path = "Assets/Scenes/White Palace/White_Palace_01.unity";
    sceneItem333.Name = "White_Palace_01";
    sceneItem333.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[332] = sceneItem333;
    WorldNavigation.SceneItem sceneItem334 = new WorldNavigation.SceneItem();
    sceneItem334.Path = "Assets/Scenes/White Palace/White_Palace_02.unity";
    sceneItem334.Name = "White_Palace_02";
    sceneItem334.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[333] = sceneItem334;
    WorldNavigation.SceneItem sceneItem335 = new WorldNavigation.SceneItem();
    sceneItem335.Path = "Assets/Scenes/White Palace/White_Palace_03_hub.unity";
    sceneItem335.Name = "White_Palace_03_hub";
    sceneItem335.Transitions = new WorldNavigation.TransitionItem[7]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "doorWarp" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[334] = sceneItem335;
    WorldNavigation.SceneItem sceneItem336 = new WorldNavigation.SceneItem();
    sceneItem336.Path = "Assets/Scenes/White Palace/White_Palace_04.unity";
    sceneItem336.Name = "White_Palace_04";
    sceneItem336.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[335] = sceneItem336;
    WorldNavigation.SceneItem sceneItem337 = new WorldNavigation.SceneItem();
    sceneItem337.Path = "Assets/Scenes/White Palace/White_Palace_05.unity";
    sceneItem337.Name = "White_Palace_05";
    sceneItem337.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[336] = sceneItem337;
    WorldNavigation.SceneItem sceneItem338 = new WorldNavigation.SceneItem();
    sceneItem338.Path = "Assets/Scenes/White Palace/White_Palace_06.unity";
    sceneItem338.Name = "White_Palace_06";
    sceneItem338.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[337] = sceneItem338;
    WorldNavigation.SceneItem sceneItem339 = new WorldNavigation.SceneItem();
    sceneItem339.Path = "Assets/Scenes/White Palace/White_Palace_07.unity";
    sceneItem339.Name = "White_Palace_07";
    sceneItem339.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[338] = sceneItem339;
    WorldNavigation.SceneItem sceneItem340 = new WorldNavigation.SceneItem();
    sceneItem340.Path = "Assets/Scenes/White Palace/White_Palace_08.unity";
    sceneItem340.Name = "White_Palace_08";
    sceneItem340.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[339] = sceneItem340;
    WorldNavigation.SceneItem sceneItem341 = new WorldNavigation.SceneItem();
    sceneItem341.Path = "Assets/Scenes/White Palace/White_Palace_09.unity";
    sceneItem341.Name = "White_Palace_09";
    sceneItem341.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[340] = sceneItem341;
    WorldNavigation.SceneItem sceneItem342 = new WorldNavigation.SceneItem();
    sceneItem342.Path = "Assets/Scenes/White Palace/White_Palace_11.unity";
    sceneItem342.Name = "White_Palace_11";
    sceneItem342.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "doorWarp" },
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "door2" }
    };
    sceneItemArray[341] = sceneItem342;
    WorldNavigation.SceneItem sceneItem343 = new WorldNavigation.SceneItem();
    sceneItem343.Path = "Assets/Scenes/White Palace/White_Palace_12.unity";
    sceneItem343.Name = "White_Palace_12";
    sceneItem343.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[342] = sceneItem343;
    WorldNavigation.SceneItem sceneItem344 = new WorldNavigation.SceneItem();
    sceneItem344.Path = "Assets/Scenes/White Palace/White_Palace_13.unity";
    sceneItem344.Name = "White_Palace_13";
    sceneItem344.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left3" },
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[343] = sceneItem344;
    WorldNavigation.SceneItem sceneItem345 = new WorldNavigation.SceneItem();
    sceneItem345.Path = "Assets/Scenes/White Palace/White_Palace_14.unity";
    sceneItem345.Name = "White_Palace_14";
    sceneItem345.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[344] = sceneItem345;
    WorldNavigation.SceneItem sceneItem346 = new WorldNavigation.SceneItem();
    sceneItem346.Path = "Assets/Scenes/White Palace/White_Palace_15.unity";
    sceneItem346.Name = "White_Palace_15";
    sceneItem346.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[345] = sceneItem346;
    WorldNavigation.SceneItem sceneItem347 = new WorldNavigation.SceneItem();
    sceneItem347.Path = "Assets/Scenes/White Palace/White_Palace_16.unity";
    sceneItem347.Name = "White_Palace_16";
    sceneItem347.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left2" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[346] = sceneItem347;
    WorldNavigation.SceneItem sceneItem348 = new WorldNavigation.SceneItem();
    sceneItem348.Path = "Assets/Scenes/White Palace/White_Palace_17.unity";
    sceneItem348.Name = "White_Palace_17";
    sceneItem348.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[347] = sceneItem348;
    WorldNavigation.SceneItem sceneItem349 = new WorldNavigation.SceneItem();
    sceneItem349.Path = "Assets/Scenes/White Palace/White_Palace_18.unity";
    sceneItem349.Name = "White_Palace_18";
    sceneItem349.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "top1" },
      new WorldNavigation.TransitionItem() { Name = "right1" }
    };
    sceneItemArray[348] = sceneItem349;
    WorldNavigation.SceneItem sceneItem350 = new WorldNavigation.SceneItem();
    sceneItem350.Path = "Assets/Scenes/White Palace/White_Palace_19.unity";
    sceneItem350.Name = "White_Palace_19";
    sceneItem350.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[349] = sceneItem350;
    WorldNavigation.SceneItem sceneItem351 = new WorldNavigation.SceneItem();
    sceneItem351.Path = "Assets/Scenes/White Palace/White_Palace_20.unity";
    sceneItem351.Name = "White_Palace_20";
    sceneItem351.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[350] = sceneItem351;
    WorldNavigation.SceneItem sceneItem352 = new WorldNavigation.SceneItem();
    sceneItem352.Path = "Assets/Scenes/Hive/Hive_01.unity";
    sceneItem352.Name = "Hive_01";
    sceneItem352.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right2" }
    };
    sceneItemArray[351] = sceneItem352;
    WorldNavigation.SceneItem sceneItem353 = new WorldNavigation.SceneItem();
    sceneItem353.Path = "Assets/Scenes/Hive/Hive_02.unity";
    sceneItem353.Name = "Hive_02";
    sceneItem353.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "left3" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[352] = sceneItem353;
    WorldNavigation.SceneItem sceneItem354 = new WorldNavigation.SceneItem();
    sceneItem354.Path = "Assets/Scenes/Hive/Hive_03.unity";
    sceneItem354.Name = "Hive_03";
    sceneItem354.Transitions = new WorldNavigation.TransitionItem[5]
    {
      new WorldNavigation.TransitionItem() { Name = "right3" },
      new WorldNavigation.TransitionItem() { Name = "right2" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[353] = sceneItem354;
    WorldNavigation.SceneItem sceneItem355 = new WorldNavigation.SceneItem();
    sceneItem355.Path = "Assets/Scenes/Hive/Hive_04.unity";
    sceneItem355.Name = "Hive_04";
    sceneItem355.Transitions = new WorldNavigation.TransitionItem[3]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left2" }
    };
    sceneItemArray[354] = sceneItem355;
    WorldNavigation.SceneItem sceneItem356 = new WorldNavigation.SceneItem();
    sceneItem356.Path = "Assets/Scenes/Hive/Hive_05.unity";
    sceneItem356.Name = "Hive_05";
    sceneItem356.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[355] = sceneItem356;
    WorldNavigation.SceneItem sceneItem357 = new WorldNavigation.SceneItem();
    sceneItem357.Path = "Assets/Scenes/Grimm/Grimm_Divine.unity";
    sceneItem357.Name = "Grimm_Divine";
    sceneItem357.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[356] = sceneItem357;
    WorldNavigation.SceneItem sceneItem358 = new WorldNavigation.SceneItem();
    sceneItem358.Path = "Assets/Scenes/Grimm/Grimm_Main_Tent.unity";
    sceneItem358.Name = "Grimm_Main_Tent";
    sceneItem358.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[357] = sceneItem358;
    WorldNavigation.SceneItem sceneItem359 = new WorldNavigation.SceneItem();
    sceneItem359.Path = "Assets/Scenes/Grimm/Grimm_Nightmare.unity";
    sceneItem359.Name = "Grimm_Nightmare";
    sceneItem359.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[358] = sceneItem359;
    WorldNavigation.SceneItem sceneItem360 = new WorldNavigation.SceneItem();
    sceneItem360.Path = "Assets/Scenes/Dream/Dream_Nailcollection.unity";
    sceneItem360.Name = "Dream_Nailcollection";
    sceneItem360.Transitions = new WorldNavigation.TransitionItem[4]
    {
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn3"
      },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn"
      },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn2"
      },
      new WorldNavigation.TransitionItem()
      {
        Name = "door_dreamReturn4"
      }
    };
    sceneItemArray[359] = sceneItem360;
    WorldNavigation.SceneItem sceneItem361 = new WorldNavigation.SceneItem();
    sceneItem361.Path = "Assets/Scenes/Dream/Dream_01_False_Knight.unity";
    sceneItem361.Name = "Dream_01_False_Knight";
    sceneItem361.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[360] = sceneItem361;
    WorldNavigation.SceneItem sceneItem362 = new WorldNavigation.SceneItem();
    sceneItem362.Path = "Assets/Scenes/Dream/Dream_02_Mage_Lord.unity";
    sceneItem362.Name = "Dream_02_Mage_Lord";
    sceneItem362.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[361] = sceneItem362;
    WorldNavigation.SceneItem sceneItem363 = new WorldNavigation.SceneItem();
    sceneItem363.Path = "Assets/Scenes/Dream/Dream_03_Infected_Knight.unity";
    sceneItem363.Name = "Dream_03_Infected_Knight";
    sceneItem363.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[362] = sceneItem363;
    WorldNavigation.SceneItem sceneItem364 = new WorldNavigation.SceneItem();
    sceneItem364.Path = "Assets/Scenes/Dream/Dream_04_White_Defender.unity";
    sceneItem364.Name = "Dream_04_White_Defender";
    sceneItem364.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[363] = sceneItem364;
    WorldNavigation.SceneItem sceneItem365 = new WorldNavigation.SceneItem();
    sceneItem365.Path = "Assets/Scenes/Dream/Dream_Mighty_Zote.unity";
    sceneItem365.Name = "Dream_Mighty_Zote";
    sceneItem365.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[364] = sceneItem365;
    WorldNavigation.SceneItem sceneItem366 = new WorldNavigation.SceneItem();
    sceneItem366.Path = "Assets/Scenes/Dream/Dream_Guardian_Hegemol.unity";
    sceneItem366.Name = "Dream_Guardian_Hegemol";
    sceneItem366.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[365] = sceneItem366;
    WorldNavigation.SceneItem sceneItem367 = new WorldNavigation.SceneItem();
    sceneItem367.Path = "Assets/Scenes/Dream/Dream_Guardian_Lurien.unity";
    sceneItem367.Name = "Dream_Guardian_Lurien";
    sceneItem367.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[366] = sceneItem367;
    WorldNavigation.SceneItem sceneItem368 = new WorldNavigation.SceneItem();
    sceneItem368.Path = "Assets/Scenes/Dream/Dream_Guardian_Monomon.unity";
    sceneItem368.Name = "Dream_Guardian_Monomon";
    sceneItem368.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[367] = sceneItem368;
    WorldNavigation.SceneItem sceneItem369 = new WorldNavigation.SceneItem();
    sceneItem369.Path = "Assets/Scenes/Dream/Dream_Backer_Shrine.unity";
    sceneItem369.Name = "Dream_Backer_Shrine";
    sceneItem369.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" },
      new WorldNavigation.TransitionItem() { Name = "door2" }
    };
    sceneItemArray[368] = sceneItem369;
    WorldNavigation.SceneItem sceneItem370 = new WorldNavigation.SceneItem();
    sceneItem370.Path = "Assets/Scenes/Dream/Dream_Room_Believer_Shrine.unity";
    sceneItem370.Name = "Dream_Room_Believer_Shrine";
    sceneItem370.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[369] = sceneItem370;
    WorldNavigation.SceneItem sceneItem371 = new WorldNavigation.SceneItem();
    sceneItem371.Path = "Assets/Scenes/Dream/Dream_Abyss.unity";
    sceneItem371.Name = "Dream_Abyss";
    sceneItem371.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[370] = sceneItem371;
    WorldNavigation.SceneItem sceneItem372 = new WorldNavigation.SceneItem();
    sceneItem372.Path = "Assets/Scenes/Dream/Dream_Final_Boss.unity";
    sceneItem372.Name = "Dream_Final_Boss";
    sceneItem372.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "door1" }
    };
    sceneItemArray[371] = sceneItem372;
    WorldNavigation.SceneItem sceneItem373 = new WorldNavigation.SceneItem();
    sceneItem373.Path = "Assets/Scenes/Room_Final_Boss_Atrium.unity";
    sceneItem373.Name = "Room_Final_Boss_Atrium";
    sceneItem373.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[372] = sceneItem373;
    WorldNavigation.SceneItem sceneItem374 = new WorldNavigation.SceneItem();
    sceneItem374.Path = "Assets/Scenes/Room_Final_Boss_Core.unity";
    sceneItem374.Name = "Room_Final_Boss_Core";
    sceneItem374.Transitions = new WorldNavigation.TransitionItem[1]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" }
    };
    sceneItemArray[373] = sceneItem374;
    WorldNavigation.SceneItem sceneItem375 = new WorldNavigation.SceneItem();
    sceneItem375.Path = "Assets/Scenes/Testing/_test_charms.unity";
    sceneItem375.Name = "_test_charms";
    sceneItem375.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "right1" },
      new WorldNavigation.TransitionItem() { Name = "bot1" }
    };
    sceneItemArray[374] = sceneItem375;
    WorldNavigation.SceneItem sceneItem376 = new WorldNavigation.SceneItem();
    sceneItem376.Path = "Assets/Scenes/Testing/_test_dream.unity";
    sceneItem376.Name = "_test_dream";
    sceneItem376.Transitions = new WorldNavigation.TransitionItem[2]
    {
      new WorldNavigation.TransitionItem() { Name = "left1" },
      new WorldNavigation.TransitionItem() { Name = "top1" }
    };
    sceneItemArray[375] = sceneItem376;
    WorldNavigation.Scenes = sceneItemArray;
  }

  [Serializable]
  public class SceneItem
  {
    public string Path;
    public string Name;
    public WorldNavigation.TransitionItem[] Transitions;
  }

  [Serializable]
  public class TransitionItem
  {
    public string Name;
  }
}
