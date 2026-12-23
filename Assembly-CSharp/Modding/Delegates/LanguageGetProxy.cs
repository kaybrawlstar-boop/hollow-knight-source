// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.LanguageGetProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called whenever localization specific strings are requested
/// </summary>
/// <param name="key">The key within the sheet</param>
/// <param name="sheetTitle">The title of the sheet</param>
/// <param name="orig">The original localized value</param>
/// <returns>The modified localization, return *current* to keep as-is.</returns>
public delegate string LanguageGetProxy(string key, string sheetTitle, string orig);
