// Decompiled with JetBrains decompiler
// Type: StaticVariableList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class StaticVariableList
{
  public static Dictionary<string, object> variables;

  public static void Clear()
  {
    if (StaticVariableList.variables == null)
      return;
    StaticVariableList.variables.Clear();
  }

  public static void SetValue<T>(string variableName, T value)
  {
    if (StaticVariableList.variables == null)
      StaticVariableList.variables = new Dictionary<string, object>();
    StaticVariableList.variables[variableName] = (object) value;
  }

  public static T GetValue<T>(string variableName)
  {
    if (StaticVariableList.variables != null && StaticVariableList.variables.ContainsKey(variableName))
      return (T) StaticVariableList.variables[variableName];
    Debug.LogError((object) $"Attempt to get {variableName} from static variable list failed!");
    return default (T);
  }

  public static bool Exists(string variableName)
  {
    return StaticVariableList.variables != null && StaticVariableList.variables.ContainsKey(variableName);
  }
}
