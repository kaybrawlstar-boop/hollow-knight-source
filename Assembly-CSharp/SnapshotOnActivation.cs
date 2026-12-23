// Decompiled with JetBrains decompiler
// Type: SnapshotOnActivation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Audio;

#nullable disable
public class SnapshotOnActivation : MonoBehaviour
{
  public AudioMixerSnapshot activationSnapshot;
  public AudioMixerSnapshot deactivationSnapshot;
  public float transitionTime;

  private void OnEnable() => this.activationSnapshot.TransitionTo(this.transitionTime);

  private void OnDisable() => this.deactivationSnapshot.TransitionTo(this.transitionTime);
}
