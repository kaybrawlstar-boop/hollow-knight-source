// Decompiled with JetBrains decompiler
// Type: VibrationPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class VibrationPlayer : MonoBehaviour
{
  [SerializeField]
  private VibrationData data;
  [SerializeField]
  private VibrationTarget target;
  [SerializeField]
  private bool playAutomatically;
  [SerializeField]
  private bool isLooping;
  [SerializeField]
  private string vibrationTag;
  private VibrationEmission emission;

  public VibrationData VibrationData
  {
    get => this.data;
    set
    {
      if (this.data.LowFidelityVibration == value.LowFidelityVibration && !((Object) this.data.HighFidelityVibration != (Object) value.HighFidelityVibration) && !((Object) this.data.GamepadVibration != (Object) value.GamepadVibration))
        return;
      this.data = value;
      this.Stop();
    }
  }

  public VibrationTarget Target
  {
    get => this.target;
    set
    {
      if (this.target.Motors == value.Motors)
        return;
      this.target = value;
      if (this.emission == null)
        return;
      this.emission.Target = this.target;
    }
  }

  public bool PlayAutomatically
  {
    get => this.playAutomatically;
    set => this.playAutomatically = value;
  }

  public bool IsLooping
  {
    get => this.isLooping;
    set
    {
      this.isLooping = value;
      if (this.emission == null)
        return;
      this.emission.IsLooping = this.isLooping;
    }
  }

  public string VibrationTag
  {
    get => this.vibrationTag;
    set
    {
      this.vibrationTag = value;
      if (this.emission == null)
        return;
      this.emission.Tag = this.vibrationTag;
    }
  }

  protected void OnEnable()
  {
    if (!this.playAutomatically)
      return;
    this.Play();
  }

  protected void OnDisable() => this.Stop();

  public void Play()
  {
    if (this.emission != null)
      this.emission.Stop();
    this.emission = VibrationManager.PlayVibrationClipOneShot(this.data, new VibrationTarget?(this.target), this.isLooping, this.vibrationTag);
  }

  public void Stop()
  {
    if (this.emission == null)
      return;
    this.emission.Stop();
    this.emission = (VibrationEmission) null;
  }
}
