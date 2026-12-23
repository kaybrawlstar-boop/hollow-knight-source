// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.TransitionToAudioSnapshot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Audio;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Transition to an audio snapshot. Easy and fun.")]
public class TransitionToAudioSnapshot : ComponentAction<AudioSource>
{
  [ObjectType(typeof (AudioMixerSnapshot))]
  public FsmObject snapshot;
  public FsmFloat transitionTime;

  public override void Reset()
  {
    this.snapshot = (FsmObject) null;
    this.transitionTime = (FsmFloat) 1f;
  }

  public override void OnEnter()
  {
    AudioMixerSnapshot audioMixerSnapshot = this.snapshot.Value as AudioMixerSnapshot;
    if ((Object) audioMixerSnapshot != (Object) null)
      audioMixerSnapshot.TransitionTo(this.transitionTime.Value);
    this.Finish();
  }
}
