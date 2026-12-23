// Decompiled with JetBrains decompiler
// Type: Modding.DeconstructUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using System.Collections.Generic;

#nullable disable
namespace Modding;

/// <summary>Used for Deconstruct when not given by .NET</summary>
[PublicAPI]
public static class DeconstructUtil
{
  /// <summary>Deconstructs a KeyValuePair into key and value</summary>
  /// <param name="self">The KeyValuePair</param>
  /// <param name="key">Output key</param>
  /// <param name="value">Output value</param>
  /// <typeparam name="TKey">Type of KeyValuePair Key</typeparam>
  /// <typeparam name="TValue">Type of KeyValuePair Value</typeparam>
  public static void Deconstruct<TKey, TValue>(
    this KeyValuePair<TKey, TValue> self,
    out TKey key,
    out TValue value)
  {
    key = self.Key;
    value = self.Value;
  }
}
