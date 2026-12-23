// Decompiled with JetBrains decompiler
// Type: GlobalEnums.PhysLayers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace GlobalEnums;

public enum PhysLayers
{
  DEFAULT = 0,
  IGNORE_RAYCAST = 2,
  WATER = 4,
  UI = 5,
  TERRAIN = 8,
  PLAYER = 9,
  TRANSITION_GATES = 10, // 0x0000000A
  ENEMIES = 11, // 0x0000000B
  PROJECTILES = 12, // 0x0000000C
  HERO_DETECTOR = 13, // 0x0000000D
  TERRAIN_DETECTOR = 14, // 0x0000000E
  ENEMY_DETECTOR = 15, // 0x0000000F
  ITEM = 16, // 0x00000010
  HERO_ATTACK = 17, // 0x00000011
  PARTICLE = 18, // 0x00000012
  INTERACTIVE_OBJECT = 19, // 0x00000013
  HERO_BOX = 20, // 0x00000014
  GRASS = 21, // 0x00000015
  ENEMY_ATTACK = 22, // 0x00000016
  DAMAGE_ALL = 23, // 0x00000017
  BOUNCER = 24, // 0x00000018
  SOFT_TERRAIN = 25, // 0x00000019
  CORPSE = 26, // 0x0000001A
  UGUI = 27, // 0x0000001B
  MAP_PIN = 30, // 0x0000001E
}
