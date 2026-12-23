// Decompiled with JetBrains decompiler
// Type: Modding.Converters.Vector3Converter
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
public class Vector3Converter : JsonConverter<Vector3>
{
  /// <inheritdoc />
  public override Vector3 ReadJson(Dictionary<string, object> token, object existingValue)
  {
    double single1 = (double) Convert.ToSingle(token["x"]);
    float single2 = Convert.ToSingle(token["y"]);
    float single3 = Convert.ToSingle(token["z"]);
    double y = (double) single2;
    double z = (double) single3;
    return new Vector3((float) single1, (float) y, (float) z);
  }

  /// <inheritdoc />
  public override void WriteJson(JsonWriter writer, Vector3 value)
  {
    writer.WritePropertyName("x");
    writer.WriteValue(value.x);
    writer.WritePropertyName("y");
    writer.WriteValue(value.y);
    writer.WritePropertyName("z");
    writer.WriteValue(value.z);
  }
}
