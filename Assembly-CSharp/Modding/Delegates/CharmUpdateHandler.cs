// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.CharmUpdateHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>Called after player values for charms have been set</summary>
/// <param name="data">Current PlayerData</param>
/// <param name="controller">Current HeroController</param>
public delegate void CharmUpdateHandler(PlayerData data, HeroController controller);
