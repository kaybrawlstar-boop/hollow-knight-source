// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetLightIntensity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Lights)]
[HutongGames.PlayMaker.Tooltip("Sets the Intensity of a Light.")]
public class SetLightIntensity : ComponentAction<Light>
{
  [RequiredField]
  [CheckForComponent(typeof (Light))]
  public FsmOwnerDefault gameObject;
  public FsmFloat lightIntensity;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.lightIntensity = (FsmFloat) 1f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetLightIntensity();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetLightIntensity();

  private void DoSetLightIntensity()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.light.intensity = this.lightIntensity.Value;
  }
}
