// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ApplyMusicCue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[ActionTarget(typeof (MusicCue), "musicCue", false)]
[HutongGames.PlayMaker.Tooltip("Plays music cues.")]
public class ApplyMusicCue : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("Music cue to play.")]
  [ObjectType(typeof (MusicCue))]
  public FsmObject musicCue;
  [HutongGames.PlayMaker.Tooltip("Delay before starting transition")]
  public FsmFloat delayTime;
  [HutongGames.PlayMaker.Tooltip("Transition duration.")]
  public FsmFloat transitionTime;

  public override void Reset()
  {
    this.musicCue = (FsmObject) null;
    this.delayTime = (FsmFloat) 0.0f;
    this.transitionTime = (FsmFloat) 0.0f;
  }

  public override void OnEnter()
  {
    MusicCue musicCue = this.musicCue.Value as MusicCue;
    GameManager instance = GameManager.instance;
    if (!((Object) musicCue == (Object) null))
    {
      if ((Object) instance == (Object) null)
        Debug.LogErrorFormat((Object) this.Owner, "Failed to play music cue, because the game manager is not ready");
      else
        instance.AudioManager.ApplyMusicCue(musicCue, this.delayTime.Value, this.transitionTime.Value, false);
    }
    this.Finish();
  }
}
