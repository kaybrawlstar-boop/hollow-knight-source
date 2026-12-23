// Decompiled with JetBrains decompiler
// Type: Modding.JsonConverterTypes
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Modding.Converters;
using Newtonsoft.Json;
using System.Collections.Generic;

#nullable disable
namespace Modding;

/// <summary>
/// Wrapper over converters used for Unity types with JSON.NET
/// </summary>
public static class JsonConverterTypes
{
  /// <summary>Converters used for serializing Unity vectors.</summary>
  public static List<JsonConverter> ConverterTypes { get; } = new List<JsonConverter>()
  {
    (JsonConverter) new Vector2Converter(),
    (JsonConverter) new Vector3Converter()
  };
}
