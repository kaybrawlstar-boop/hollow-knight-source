// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.SetVariableProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when anything in the game tries to set a generic variable
/// </summary>
/// <param name="type">The type of the variable</param>
/// <param name="name">The name of the field being set</param>
/// <param name="value">The original value the field was being set to</param>
/// <returns>The new value of the field</returns>
public delegate object SetVariableProxy(Type type, string name, object value);
