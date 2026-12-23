// Decompiled with JetBrains decompiler
// Type: VibrationEmission
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
public abstract class VibrationEmission
{
  public abstract VibrationTarget Target { get; set; }

  public abstract bool IsLooping { get; set; }

  public abstract string Tag { get; set; }

  public abstract bool IsPlaying { get; }

  public abstract void Stop();
}
