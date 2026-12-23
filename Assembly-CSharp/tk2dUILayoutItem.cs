// Decompiled with JetBrains decompiler
// Type: tk2dUILayoutItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class tk2dUILayoutItem
{
  public tk2dBaseSprite sprite;
  public tk2dUIMask UIMask;
  public tk2dUILayout layout;
  public GameObject gameObj;
  public bool snapLeft;
  public bool snapRight;
  public bool snapTop;
  public bool snapBottom;
  public bool fixedSize;
  public float fillPercentage = -1f;
  public float sizeProportion = 1f;
  public bool inLayoutList;
  public int childDepth;
  public Vector3 oldPos = Vector3.zero;

  public static tk2dUILayoutItem FixedSizeLayoutItem()
  {
    return new tk2dUILayoutItem() { fixedSize = true };
  }
}
