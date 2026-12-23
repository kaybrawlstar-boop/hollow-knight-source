// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetFlareStrength
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.RenderSettings)]
[HutongGames.PlayMaker.Tooltip("Sets the intensity of all Flares in the scene.")]
public class SetFlareStrength : FsmStateAction
{
  [RequiredField]
  public FsmFloat flareStrength;
  public bool everyFrame;

  public override void Reset()
  {
    this.flareStrength = (FsmFloat) 0.2f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetFlareStrength();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetFlareStrength();

  private void DoSetFlareStrength() => RenderSettings.flareStrength = this.flareStrength.Value;
}
