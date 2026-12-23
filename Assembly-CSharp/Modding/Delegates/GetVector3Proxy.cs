// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.GetVector3Proxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Delegates;

/// <summary>
///     Called when anything in the game tries to get a Vector3
/// </summary>
/// <param name="name">The name of the Vector3 field</param>
/// <param name="orig">The original value of the field</param>
/// <returns>The value to override the vector to</returns>
public delegate Vector3 GetVector3Proxy(string name, Vector3 orig);
