// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetSkybox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.RenderSettings)]
[HutongGames.PlayMaker.Tooltip("Sets the global Skybox.")]
public class SetSkybox : FsmStateAction
{
  public FsmMaterial skybox;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if the Skybox is changing.")]
  public bool everyFrame;

  public override void Reset() => this.skybox = (FsmMaterial) null;

  public override void OnEnter()
  {
    RenderSettings.skybox = this.skybox.Value;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => RenderSettings.skybox = this.skybox.Value;
}
