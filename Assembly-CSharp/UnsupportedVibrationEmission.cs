// Decompiled with JetBrains decompiler
// Type: UnsupportedVibrationEmission
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
public class UnsupportedVibrationEmission : VibrationEmission
{
  private VibrationTarget target;
  private bool isLooping;
  private string tag;

  public UnsupportedVibrationEmission(VibrationTarget target, bool isLooping, string tag)
  {
    this.target = target;
    this.isLooping = isLooping;
    this.tag = tag;
  }

  public override VibrationTarget Target
  {
    get => this.target;
    set => this.target = value;
  }

  public override bool IsLooping
  {
    get => this.isLooping;
    set => this.isLooping = value;
  }

  public override bool IsPlaying => false;

  public override string Tag
  {
    get => this.tag;
    set => this.tag = value ?? "";
  }

  public override void Stop()
  {
  }
}
