// Decompiled with JetBrains decompiler
// Type: Modding.Converters.Vector2Converter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Modding.Converters;

/// <inheritdoc />
public class Vector2Converter : JsonConverter<Vector2>
{
  /// <inheritdoc />
  public override Vector2 ReadJson(Dictionary<string, object> token, object existingValue)
  {
    return new Vector2(Convert.ToSingle(token["x"]), Convert.ToSingle(token["y"]));
  }

  /// <inheritdoc />
  public override void WriteJson(JsonWriter writer, Vector2 value)
  {
    writer.WritePropertyName("x");
    writer.WriteValue(value.x);
    writer.WritePropertyName("y");
    writer.WriteValue(value.y);
  }
}
