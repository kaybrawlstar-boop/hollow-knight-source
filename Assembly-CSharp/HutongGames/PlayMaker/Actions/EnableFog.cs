// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.EnableFog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.RenderSettings)]
[HutongGames.PlayMaker.Tooltip("Enables/Disables Fog in the scene.")]
public class EnableFog : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("Set to True to enable, False to disable.")]
  public FsmBool enableFog;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if the Enable Fog setting is changing.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.enableFog = (FsmBool) true;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    RenderSettings.fog = this.enableFog.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => RenderSettings.fog = this.enableFog.Value;
}
