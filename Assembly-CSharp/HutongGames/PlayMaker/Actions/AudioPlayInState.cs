// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AudioPlayInState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Plays the Audio Clip set with Set Audio Clip or in the Audio Source inspector on a Game Object. Stops audio when state exited.")]
public class AudioPlayInState : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (AudioSource))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with an AudioSource component.")]
  public FsmOwnerDefault gameObject;
  [HasFloatSlider(0.0f, 1f)]
  [HutongGames.PlayMaker.Tooltip("Set the volume.")]
  public FsmFloat volume;
  private AudioSource audio;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.volume = (FsmFloat) 1f;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if (!((Object) ownerDefaultTarget != (Object) null))
      return;
    this.audio = ownerDefaultTarget.GetComponent<AudioSource>();
    if (!((Object) this.audio != (Object) null))
      return;
    if (!this.audio.isPlaying)
      this.audio.Play();
    if (this.volume.IsNone)
      return;
    this.audio.volume = this.volume.Value;
  }

  public override void OnExit()
  {
    if (!((Object) this.audio != (Object) null))
      return;
    this.audio.Stop();
  }
}
