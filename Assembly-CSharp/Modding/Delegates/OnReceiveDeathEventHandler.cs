// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.OnReceiveDeathEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when an enemy recieves a death event. It looks like this event may be called multiple times on an enemy, so
///     check "eventAlreadyReceived" to see if the event has been fired more than once.
/// </summary>
public delegate void OnReceiveDeathEventHandler(
  EnemyDeathEffects enemyDeathEffects,
  bool eventAlreadyReceived,
  ref float? attackDirection,
  ref bool resetDeathEvent,
  ref bool spellBurn,
  ref bool isWatery);
