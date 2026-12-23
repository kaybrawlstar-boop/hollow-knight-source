// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.GetFloatProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when anything in the game tries to get a float
/// </summary>
/// <param name="name">The field being set</param>
/// <param name="orig">The original value</param>
/// <returns>The value, if overrode, else null.</returns>
public delegate float GetFloatProxy(string name, float orig);
