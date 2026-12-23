// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetCurrentMusicCue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Get's the currently playing music cue.")]
public class GetCurrentMusicCue : FsmStateAction
{
  [ObjectType(typeof (MusicCue))]
  public FsmObject musicCue;

  public override void Reset()
  {
    FsmObject fsmObject = new FsmObject();
    fsmObject.UseVariable = true;
    this.musicCue = fsmObject;
  }

  public override void OnEnter()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    this.musicCue.Value = !((Object) unsafeInstance == (Object) null) ? (Object) unsafeInstance.AudioManager.CurrentMusicCue : (Object) null;
    this.Finish();
  }
}
