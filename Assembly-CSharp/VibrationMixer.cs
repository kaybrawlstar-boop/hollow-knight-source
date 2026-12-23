// Decompiled with JetBrains decompiler
// Type: VibrationMixer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
public abstract class VibrationMixer
{
  public abstract bool IsPaused { get; set; }

  public abstract VibrationEmission PlayEmission(
    VibrationData vibrationData,
    VibrationTarget vibrationTarget,
    bool isLooping,
    string tag);

  public abstract int PlayingEmissionCount { get; }

  public abstract VibrationEmission GetPlayingEmission(int playingEmissionIndex);

  public abstract void StopAllEmissions();

  public abstract void StopAllEmissionsWithTag(string tag);
}
