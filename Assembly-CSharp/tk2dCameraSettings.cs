// Decompiled with JetBrains decompiler
// Type: tk2dCameraSettings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class tk2dCameraSettings
{
  public tk2dCameraSettings.ProjectionType projection;
  public float orthographicSize = 10f;
  public float orthographicPixelsPerMeter = 100f;
  public tk2dCameraSettings.OrthographicOrigin orthographicOrigin = tk2dCameraSettings.OrthographicOrigin.Center;
  public tk2dCameraSettings.OrthographicType orthographicType;
  public TransparencySortMode transparencySortMode;
  public float fieldOfView = 60f;
  public Rect rect = new Rect(0.0f, 0.0f, 1f, 1f);

  public enum ProjectionType
  {
    Orthographic,
    Perspective,
  }

  public enum OrthographicType
  {
    PixelsPerMeter,
    OrthographicSize,
  }

  public enum OrthographicOrigin
  {
    BottomLeft,
    Center,
  }
}
