// Decompiled with JetBrains decompiler
// Type: Modding.Patches.ShouldSerializeContractResolver
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Reflection;

#nullable disable
namespace Modding.Patches;

/// <inheritdoc />
public class ShouldSerializeContractResolver : DefaultContractResolver
{
  /// <summary>Instance to cache reflection calls.</summary>
  public static readonly ShouldSerializeContractResolver Instance = new ShouldSerializeContractResolver();

  /// <inheritdoc />
  protected override JsonProperty CreateProperty(
    MemberInfo member,
    MemberSerialization memberSerialization)
  {
    JsonProperty property = base.CreateProperty(member, memberSerialization);
    if (member?.DeclaringType?.Assembly.FullName.StartsWith("UnityEngine").GetValueOrDefault())
      property.Ignored = true;
    return property;
  }
}
