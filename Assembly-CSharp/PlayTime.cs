// Decompiled with JetBrains decompiler
// Type: PlayTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
public struct PlayTime
{
  public float RawTime;

  private TimeSpan time => TimeSpan.FromSeconds((double) this.RawTime);

  public float Hours => (float) Math.Floor(this.time.TotalHours);

  public float Minutes => (float) this.time.Minutes;

  public float Seconds => (float) this.time.Seconds;

  public bool HasHours => this.time.TotalHours >= 1.0;

  public bool HasMinutes => this.time.TotalMinutes >= 1.0;
}
