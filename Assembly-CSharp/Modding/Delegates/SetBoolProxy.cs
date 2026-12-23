// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.SetBoolProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when anything in the game tries to set a bool
/// </summary>
/// <param name="name">The field being set</param>
/// <param name="orig">The original value the bool was being set to</param>
/// <returns>The bool, if overridden, else orig.</returns>
public delegate bool SetBoolProxy(string name, bool orig);
