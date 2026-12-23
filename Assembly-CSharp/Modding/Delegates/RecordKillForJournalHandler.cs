// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.RecordKillForJournalHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when an enemy dies and a journal kill is recorded. You may use the "playerDataName" string or one of the
///     additional pre-formatted player data strings to look up values in playerData.
/// </summary>
public delegate void RecordKillForJournalHandler(
  EnemyDeathEffects enemyDeathEffects,
  string playerDataName,
  string killedBoolPlayerDataLookupKey,
  string killCountIntPlayerDataLookupKey,
  string newDataBoolPlayerDataLookupKey);
