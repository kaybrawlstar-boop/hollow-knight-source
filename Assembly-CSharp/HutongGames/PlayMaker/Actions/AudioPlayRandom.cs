// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AudioPlayRandom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
public class AudioPlayRandom : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (AudioSource))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with an AudioSource component.")]
  public FsmGameObject gameObject;
  [CompoundArray("Audio Clips", "Audio Clip", "Weight")]
  public AudioClip[] audioClips;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat[] weights;
  public FsmFloat pitchMin = (FsmFloat) 1f;
  public FsmFloat pitchMax = (FsmFloat) 2f;
  private AudioSource audio;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.audioClips = new AudioClip[3];
    this.weights = new FsmFloat[3]
    {
      (FsmFloat) 1f,
      (FsmFloat) 1f,
      (FsmFloat) 1f
    };
    this.pitchMin = (FsmFloat) 1f;
    this.pitchMax = (FsmFloat) 1f;
  }

  public override void OnEnter()
  {
    this.DoPlayRandomClip();
    this.Finish();
  }

  private void DoPlayRandomClip()
  {
    if (this.audioClips.Length == 0)
      return;
    this.audio = this.gameObject.Value.GetComponent<AudioSource>();
    int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
    if (randomWeightedIndex == -1)
      return;
    AudioClip audioClip = this.audioClips[randomWeightedIndex];
    if (!((Object) audioClip != (Object) null))
      return;
    this.audio.pitch = Random.Range(this.pitchMin.Value, this.pitchMax.Value);
    this.audio.PlayOneShot(audioClip);
  }
}
