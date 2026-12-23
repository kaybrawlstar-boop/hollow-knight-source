// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.HitInstanceHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when a HitInstance is created in TakeDamage. The hit instance returned defines the hit behavior that will
///     happen. Overrides default behavior
/// </summary>
public delegate HitInstance HitInstanceHandler(Fsm owner, HitInstance hit);
