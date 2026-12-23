// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.GetIntProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when anything in the game tries to get an int
/// </summary>
/// <param name="name">The field being gotten</param>
/// <param name="orig">The original value of the field</param>
/// <returns>The int, if overridden, else orig.</returns>
public delegate int GetIntProxy(string name, int orig);
