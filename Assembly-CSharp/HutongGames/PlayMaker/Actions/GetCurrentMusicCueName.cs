// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetCurrentMusicCueName
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Get's the name of the currently playing music cue.")]
public class GetCurrentMusicCueName : FsmStateAction
{
  public FsmString musicCueName;

  public override void Reset()
  {
    FsmString fsmString = new FsmString();
    fsmString.UseVariable = true;
    this.musicCueName = fsmString;
  }

  public override void OnEnter()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if ((Object) unsafeInstance == (Object) null)
    {
      this.musicCueName.Value = "";
    }
    else
    {
      MusicCue currentMusicCue = unsafeInstance.AudioManager.CurrentMusicCue;
      this.musicCueName.Value = !((Object) currentMusicCue == (Object) null) ? currentMusicCue.name : "";
    }
    this.Finish();
  }
}
