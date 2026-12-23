// Decompiled with JetBrains decompiler
// Type: Modding.Utils.AssemblyExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace Modding.Utils;

/// <summary>
/// Class containing extensions used by the Modding API for interacting with assemblies.
/// </summary>
public static class AssemblyExtensions
{
  /// <summary>
  /// Returns a collection containing the types in the provided assembly.
  /// If some types cannot be loaded (e.g. they derive from a type in an uninstalled mod),
  /// then only the successfully loaded types are returned.
  /// </summary>
  public static IEnumerable<System.Type> GetTypesSafely(this Assembly asm)
  {
    try
    {
      return (IEnumerable<System.Type>) asm.GetTypes();
    }
    catch (ReflectionTypeLoadException ex)
    {
      return ((IEnumerable<System.Type>) ex.Types).Where<System.Type>((Func<System.Type, bool>) (x => x != null));
    }
  }

  /// <summary>
  /// Load an image from the assembly's embedded resources, and return a Sprite.
  /// </summary>
  /// <param name="asm">The assembly to load from.</param>
  /// <param name="path">The path to the image.</param>
  /// <param name="pixelsPerUnit">The pixels per unit. Changing this value will scale the size of the sprite accordingly.</param>
  /// <returns>A Sprite object.</returns>
  public static Sprite LoadEmbeddedSprite(this Assembly asm, string path, float pixelsPerUnit = 64f)
  {
    using (Stream manifestResourceStream = asm.GetManifestResourceStream(path))
    {
      byte[] numArray = new byte[manifestResourceStream.Length];
      manifestResourceStream.Read(numArray, 0, numArray.Length);
      Texture2D texture2D = new Texture2D(2, 2);
      texture2D.LoadImage(numArray, true);
      return Sprite.Create(texture2D, new Rect(0.0f, 0.0f, (float) texture2D.width, (float) texture2D.height), Vector2.one * 0.5f, pixelsPerUnit);
    }
  }
}
