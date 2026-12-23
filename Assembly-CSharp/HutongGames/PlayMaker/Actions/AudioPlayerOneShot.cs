// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AudioPlayerOneShot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Instantiate an Audio Player object and play a oneshot sound via its Audio Source.")]
public class AudioPlayerOneShot : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (AudioSource))]
  [HutongGames.PlayMaker.Tooltip("The object to spawn. Select Audio Player prefab.")]
  public FsmGameObject audioPlayer;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Object to use as the spawn point of Audio Player")]
  public FsmGameObject spawnPoint;
  [CompoundArray("Audio Clips", "Audio Clip", "Weight")]
  public AudioClip[] audioClips;
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat[] weights;
  public FsmFloat pitchMin = (FsmFloat) 1f;
  public FsmFloat pitchMax = (FsmFloat) 2f;
  public FsmFloat volume;
  public FsmFloat delay;
  public FsmGameObject storePlayer;
  private AudioSource audio;
  private float timer;

  public override void Reset()
  {
    this.spawnPoint = (FsmGameObject) null;
    this.audioClips = new AudioClip[3];
    this.weights = new FsmFloat[3]
    {
      (FsmFloat) 1f,
      (FsmFloat) 1f,
      (FsmFloat) 1f
    };
    this.pitchMin = (FsmFloat) 1f;
    this.pitchMax = (FsmFloat) 1f;
    this.volume = (FsmFloat) 1f;
    this.timer = 0.0f;
  }

  public override void OnEnter()
  {
    this.timer = 0.0f;
    if ((double) this.delay.Value != 0.0)
      return;
    this.DoPlayRandomClip();
    this.Finish();
  }

  public override void OnUpdate()
  {
    if ((double) this.delay.Value <= 0.0)
      return;
    if ((double) this.timer < (double) this.delay.Value)
    {
      this.timer += Time.deltaTime;
    }
    else
    {
      this.DoPlayRandomClip();
      this.Finish();
    }
  }

  private void DoPlayRandomClip()
  {
    if (this.audioClips.Length == 0)
      return;
    GameObject gameObject1 = this.audioPlayer.Value;
    GameObject gameObject2 = this.audioPlayer.Value.Spawn(this.spawnPoint.Value.transform.position, Quaternion.Euler(Vector3.up));
    this.audio = gameObject2.GetComponent<AudioSource>();
    this.storePlayer.Value = gameObject2;
    int randomWeightedIndex = ActionHelpers.GetRandomWeightedIndex(this.weights);
    if (randomWeightedIndex != -1)
    {
      AudioClip audioClip = this.audioClips[randomWeightedIndex];
      if ((Object) audioClip != (Object) null)
      {
        this.audio.pitch = Random.Range(this.pitchMin.Value, this.pitchMax.Value);
        this.audio.PlayOneShot(audioClip);
      }
    }
    this.audio.volume = this.volume.Value;
  }
}
