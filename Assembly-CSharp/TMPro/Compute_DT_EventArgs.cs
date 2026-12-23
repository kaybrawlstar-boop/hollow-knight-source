// Decompiled with JetBrains decompiler
// Type: TMPro.Compute_DT_EventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace TMPro;

public class Compute_DT_EventArgs
{
  public Compute_DistanceTransform_EventTypes EventType;
  public float ProgressPercentage;
  public Color[] Colors;

  public Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, float progress)
  {
    this.EventType = type;
    this.ProgressPercentage = progress;
  }

  public Compute_DT_EventArgs(Compute_DistanceTransform_EventTypes type, Color[] colors)
  {
    this.EventType = type;
    this.Colors = colors;
  }
}
