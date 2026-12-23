// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetHaloStrength
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.RenderSettings)]
[HutongGames.PlayMaker.Tooltip("Sets the size of light halos.")]
public class SetHaloStrength : FsmStateAction
{
  [RequiredField]
  public FsmFloat haloStrength;
  public bool everyFrame;

  public override void Reset()
  {
    this.haloStrength = (FsmFloat) 0.5f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetHaloStrength();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetHaloStrength();

  private void DoSetHaloStrength() => RenderSettings.haloStrength = this.haloStrength.Value;
}
