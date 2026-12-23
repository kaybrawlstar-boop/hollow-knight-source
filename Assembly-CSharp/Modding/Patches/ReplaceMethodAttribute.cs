// Decompiled with JetBrains decompiler
// Type: Modding.Patches.ReplaceMethodAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using System;

#nullable disable
namespace Modding.Patches;

/// <inheritdoc />
/// <summary>MonoMod attribute for replacing a method call</summary>
[UsedImplicitly]
internal class ReplaceMethodAttribute : Attribute
{
  /// <inheritdoc />
  /// <summary>Replace method call with alternate method call</summary>
  public ReplaceMethodAttribute(
    string type1,
    string method1,
    string[] params1,
    string type2,
    string method2,
    string[] params2)
  {
  }
}
