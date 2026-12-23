// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetAudioClip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Sets the Audio Clip played by the AudioSource component on a Game Object.")]
public class SetAudioClip : ComponentAction<AudioSource>
{
  [RequiredField]
  [CheckForComponent(typeof (AudioSource))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the AudioSource component.")]
  public FsmOwnerDefault gameObject;
  [ObjectType(typeof (AudioClip))]
  [HutongGames.PlayMaker.Tooltip("The AudioClip to set.")]
  public FsmObject audioClip;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.audioClip = (FsmObject) null;
  }

  public override void OnEnter()
  {
    if (this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      this.audio.clip = this.audioClip.Value as AudioClip;
    this.Finish();
  }
}
