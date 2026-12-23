// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.TakeHealthProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>Called when health is taken from the player</summary>
/// <param name="damage">Amount of Damage</param>
/// <returns>Modified Damaged</returns>
public delegate int TakeHealthProxy(int damage);
