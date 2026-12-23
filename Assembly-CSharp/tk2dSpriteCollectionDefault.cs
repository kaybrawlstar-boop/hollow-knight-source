// Decompiled with JetBrains decompiler
// Type: tk2dSpriteCollectionDefault
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class tk2dSpriteCollectionDefault
{
  public bool additive;
  public Vector3 scale = new Vector3(1f, 1f, 1f);
  public tk2dSpriteCollectionDefinition.Anchor anchor = tk2dSpriteCollectionDefinition.Anchor.MiddleCenter;
  public tk2dSpriteCollectionDefinition.Pad pad;
  public tk2dSpriteCollectionDefinition.ColliderType colliderType;
}
