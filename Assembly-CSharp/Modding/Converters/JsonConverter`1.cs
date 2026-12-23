// Decompiled with JetBrains decompiler
// Type: Modding.Converters.JsonConverter`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

#nullable disable
namespace Modding.Converters;

/// <inheritdoc />
public abstract class JsonConverter<TClass> : JsonConverter
{
  /// <inheritdoc />
  public override bool CanConvert(Type objectType) => typeof (TClass) == objectType;

  /// <inheritdoc />
  public override object ReadJson(
    JsonReader reader,
    Type objectType,
    object existingValue,
    JsonSerializer serializer)
  {
    if (!(typeof (TClass) == objectType))
      return serializer.Deserialize(reader);
    Dictionary<string, object> token = new Dictionary<string, object>();
    reader.Read();
    while (reader.TokenType == JsonToken.PropertyName)
    {
      string key = (string) reader.Value;
      reader.Read();
      token.Add(key, reader.Value);
      reader.Read();
    }
    return (object) this.ReadJson(token, existingValue);
  }

  /// <inheritdoc />
  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    writer.WriteStartObject();
    this.WriteJson(writer, (TClass) value);
    writer.WriteEndObject();
  }

  /// <summary>Read from token</summary>
  /// <param name="token">JSON object</param>
  /// <param name="existingValue">Existing value</param>
  /// <returns></returns>
  [PublicAPI]
  public abstract TClass ReadJson(Dictionary<string, object> token, object existingValue);

  /// <summary>Write value into token</summary>
  /// <param name="writer">JSON Writer</param>
  /// <param name="value">Value to be written</param>
  [PublicAPI]
  public abstract void WriteJson(JsonWriter writer, TClass value);
}
