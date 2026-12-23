// Decompiled with JetBrains decompiler
// Type: Modding.Patches.RemoveMethodCall
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using System;

#nullable disable
namespace Modding.Patches;

/// <inheritdoc />
/// <summary>MonoMod attribute for removing method call</summary>
[UsedImplicitly]
public class RemoveMethodCall : Attribute
{
  /// <inheritdoc />
  /// <summary>Remove call to method</summary>
  /// <param name="type">Type full name</param>
  /// <param name="method">Method name</param>
  public RemoveMethodCall(string type, string method)
  {
  }
}
