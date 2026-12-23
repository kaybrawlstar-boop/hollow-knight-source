// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetAudioLoop
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Sets looping on the AudioSource component on a Game Object.")]
public class SetAudioLoop : ComponentAction<AudioSource>
{
  [RequiredField]
  [CheckForComponent(typeof (AudioSource))]
  public FsmOwnerDefault gameObject;
  public FsmBool loop;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.loop = (FsmBool) false;
  }

  public override void OnEnter()
  {
    if (this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      this.audio.loop = this.loop.Value;
    this.Finish();
  }
}
