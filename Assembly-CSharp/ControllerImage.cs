// Decompiled with JetBrains decompiler
// Type: ControllerImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System;
using UnityEngine;

#nullable disable
[Serializable]
public class ControllerImage
{
  [SerializeField]
  public string name;
  [SerializeField]
  public GamepadType gamepadType;
  [SerializeField]
  public Sprite sprite;
  [SerializeField]
  public ControllerButtonPositions buttonPositions;
  public float displayScale = 1f;
  public float offsetY;
  public bool canRemap = true;
}
