// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FadeAudio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Sets the Volume of the Audio Clip played by the AudioSource component on a Game Object.")]
public class FadeAudio : ComponentAction<AudioSource>
{
  [RequiredField]
  [CheckForComponent(typeof (AudioSource))]
  public FsmOwnerDefault gameObject;
  public FsmFloat startVolume;
  public FsmFloat endVolume;
  public FsmFloat time;
  private float timeElapsed;
  private float timePercentage;
  private bool fadingDown;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.startVolume = (FsmFloat) 1f;
    this.endVolume = (FsmFloat) 0.0f;
    this.time = (FsmFloat) 1f;
  }

  public override void OnEnter()
  {
    this.fadingDown = (double) this.startVolume.Value > (double) this.endVolume.Value;
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.audio.volume = this.startVolume.Value;
  }

  public override void OnExit()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.audio.volume = this.endVolume.Value;
  }

  public override void OnUpdate() => this.DoSetAudioVolume();

  private void DoSetAudioVolume()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.timeElapsed += Time.deltaTime;
    this.timePercentage = (float) ((double) this.timeElapsed / (double) this.time.Value * 100.0);
    this.audio.volume += (float) (((double) this.endVolume.Value - (double) this.startVolume.Value) * ((double) this.timePercentage / 100.0));
    if (this.fadingDown && (double) this.audio.volume <= (double) this.endVolume.Value)
    {
      this.audio.volume = this.endVolume.Value;
      this.Finish();
    }
    else if (!this.fadingDown && (double) this.audio.volume >= (double) this.endVolume.Value)
    {
      this.audio.volume = this.endVolume.Value;
      this.Finish();
    }
    this.timeElapsed = 0.0f;
  }
}
