// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.SetStringProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when anything in the game tries to set a string
/// </summary>
/// <param name="name">The name of the field</param>
/// <param name="res">The original set value of the string</param>
/// <returns>The modified value of the set</returns>
public delegate string SetStringProxy(string name, string res);
