// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.AudioPlayerOneShotSingle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Instantiate an Audio Player object and play a oneshot sound via its Audio Source.")]
public class AudioPlayerOneShotSingle : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The object to spawn. Select Audio Player prefab.")]
  public FsmGameObject audioPlayer;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Object to use as the spawn point of Audio Player")]
  public FsmGameObject spawnPoint;
  [ObjectType(typeof (AudioClip))]
  public FsmObject audioClip;
  public FsmFloat pitchMin;
  public FsmFloat pitchMax;
  public FsmFloat volume = (FsmFloat) 1f;
  public FsmFloat delay;
  public FsmGameObject storePlayer;
  private AudioSource audio;
  private float timer;

  public override void Reset()
  {
    this.spawnPoint = (FsmGameObject) null;
    this.pitchMin = (FsmFloat) 1f;
    this.pitchMax = (FsmFloat) 1f;
    this.volume = (FsmFloat) 1f;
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
    if (this.audioPlayer.IsNone || this.spawnPoint.IsNone || !((Object) this.spawnPoint.Value != (Object) null))
      return;
    GameObject gameObject1 = this.audioPlayer.Value;
    Vector3 position = this.spawnPoint.Value.transform.position;
    Vector3 up = Vector3.up;
    if ((Object) this.audioPlayer.Value != (Object) null)
    {
      GameObject gameObject2 = this.audioPlayer.Value.Spawn(position, Quaternion.Euler(up));
      this.audio = gameObject2.GetComponent<AudioSource>();
      this.storePlayer.Value = gameObject2;
      AudioClip clip = this.audioClip.Value as AudioClip;
      this.audio.pitch = Random.Range(this.pitchMin.Value, this.pitchMax.Value);
      this.audio.volume = this.volume.Value;
      if (!((Object) clip != (Object) null))
        return;
      this.audio.PlayOneShot(clip);
    }
    else
      Debug.LogError((object) "AudioPlayer object not set!");
  }
}
