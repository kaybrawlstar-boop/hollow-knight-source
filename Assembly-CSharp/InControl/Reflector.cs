// Decompiled with JetBrains decompiler
// Type: InControl.Reflector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace InControl;

public static class Reflector
{
  private static readonly string[] ignoreAssemblies = new string[12]
  {
    "Unity",
    "UnityEngine",
    "UnityEditor",
    "mscorlib",
    "Microsoft",
    "System",
    "Mono",
    "JetBrains",
    "nunit",
    "ExCSS",
    "ICSharpCode",
    "AssetStoreTools"
  };
  private static IEnumerable<Type> assemblyTypes;

  public static IEnumerable<Type> AllAssemblyTypes
  {
    get => Reflector.assemblyTypes ?? (Reflector.assemblyTypes = Reflector.GetAllAssemblyTypes());
  }

  private static bool IgnoreAssemblyWithName(string assemblyName)
  {
    foreach (string ignoreAssembly in Reflector.ignoreAssemblies)
    {
      if (assemblyName.StartsWith(ignoreAssembly))
        return true;
    }
    return false;
  }

  private static IEnumerable<Type> GetAllAssemblyTypes()
  {
    List<Type> allAssemblyTypes = new List<Type>();
    foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
    {
      if (!Reflector.IgnoreAssemblyWithName(assembly.GetName().Name))
      {
        Type[] collection = (Type[]) null;
        try
        {
          collection = assembly.GetTypes();
        }
        catch
        {
        }
        if (collection != null)
          allAssemblyTypes.AddRange((IEnumerable<Type>) collection);
      }
    }
    return (IEnumerable<Type>) allAssemblyTypes;
  }
}
