// Decompiled with JetBrains decompiler
// Type: Modding.Delegates.SlashHitHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Delegates;

/// <summary>Called whenever nail strikes something</summary>
/// <param name="otherCollider">What the nail is colliding with</param>
/// <param name="slash">The NailSlash gameObject</param>
public delegate void SlashHitHandler(Collider2D otherCollider, GameObject slash);
