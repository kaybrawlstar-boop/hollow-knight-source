// Decompiled with JetBrains decompiler
// Type: RegionSetAudio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Audio;

#nullable disable
public class RegionSetAudio : MonoBehaviour
{
  public AudioMixerSnapshot atmosSnapshotEnter;
  public AudioMixerSnapshot enviroSnapshotEnter;
  public AudioMixerSnapshot atmosSnapshotExit;
  public AudioMixerSnapshot enviroSnapshotExit;
  public float transitionTime;
  private bool entered;

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (this.entered)
      return;
    if ((Object) this.atmosSnapshotEnter != (Object) null)
      this.atmosSnapshotEnter.TransitionTo(this.transitionTime);
    if ((Object) this.enviroSnapshotEnter != (Object) null)
      this.enviroSnapshotEnter.TransitionTo(this.transitionTime);
    this.entered = true;
  }

  private void OnTriggerStay2D(Collider2D otherCollider)
  {
    if (this.entered)
      return;
    if ((Object) this.atmosSnapshotEnter != (Object) null)
      this.atmosSnapshotEnter.TransitionTo(this.transitionTime);
    if ((Object) this.enviroSnapshotEnter != (Object) null)
      this.enviroSnapshotEnter.TransitionTo(this.transitionTime);
    this.entered = true;
  }

  private void OnTriggerExit2D(Collider2D otherCollider)
  {
    if (!this.entered)
      return;
    if ((Object) this.atmosSnapshotExit != (Object) null)
      this.atmosSnapshotExit.TransitionTo(this.transitionTime);
    if ((Object) this.enviroSnapshotExit != (Object) null)
      this.enviroSnapshotExit.TransitionTo(this.transitionTime);
    this.entered = false;
  }
}
