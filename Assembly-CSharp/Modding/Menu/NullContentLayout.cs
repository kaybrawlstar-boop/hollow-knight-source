// Decompiled with JetBrains decompiler
// Type: Modding.Menu.NullContentLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Runtime.InteropServices;
using UnityEngine;

#nullable disable
namespace Modding.Menu;

/// <summary>A layout that does absolutely nothing.</summary>
[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct NullContentLayout : IContentLayout
{
  /// <inheritdoc />
  public void ModifyNext(RectTransform rt)
  {
  }
}
