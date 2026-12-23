// Decompiled with JetBrains decompiler
// Type: PlayAudioEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class PlayAudioEvent : FsmStateAction
{
  [ObjectType(typeof (AudioClip))]
  public FsmObject audioClip;
  public FsmFloat pitchMin;
  public FsmFloat pitchMax;
  public FsmFloat volume;
  [ObjectType(typeof (AudioSource))]
  public FsmObject audioPlayerPrefab;
  public FsmOwnerDefault spawnPoint;
  public FsmVector3 spawnPosition;

  public override void Reset()
  {
    this.audioClip = (FsmObject) null;
    this.pitchMin = (FsmFloat) 1f;
    this.pitchMax = (FsmFloat) 1f;
    this.volume = (FsmFloat) 1f;
  }

  public override void OnEnter()
  {
    AudioEvent audioEvent = new AudioEvent()
    {
      Clip = this.audioClip.Value as AudioClip,
      PitchMin = this.pitchMin.Value,
      PitchMax = this.pitchMax.Value,
      Volume = this.volume.Value
    };
    if (!(bool) this.audioPlayerPrefab.Value)
      return;
    Vector3 position = this.spawnPosition.Value;
    GameObject safe = this.spawnPoint.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
      position += safe.transform.position;
    audioEvent.SpawnAndPlayOneShot(this.audioPlayerPrefab.Value as AudioSource, position);
  }
}
