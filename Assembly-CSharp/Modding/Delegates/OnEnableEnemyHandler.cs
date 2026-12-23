// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.OnEnableEnemyHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when an enemy is enabled. Check this isDead flag to see if they're already dead. If you return true, this
///     will mark the enemy as already dead on load. Default behavior is to return the value inside "isAlreadyDead".
/// </summary>
public delegate bool OnEnableEnemyHandler(GameObject enemy, bool isAlreadyDead);
