// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetGameVolume
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Audio)]
[HutongGames.PlayMaker.Tooltip("Sets the global sound volume.")]
public class SetGameVolume : FsmStateAction
{
  [RequiredField]
  [HasFloatSlider(0.0f, 1f)]
  public FsmFloat volume;
  public bool everyFrame;

  public override void Reset()
  {
    this.volume = (FsmFloat) 1f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    AudioListener.volume = this.volume.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => AudioListener.volume = this.volume.Value;
}
