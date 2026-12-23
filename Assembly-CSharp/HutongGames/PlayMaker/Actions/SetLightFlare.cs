// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetLightFlare
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Lights)]
[HutongGames.PlayMaker.Tooltip("Sets the Flare effect used by a Light.")]
public class SetLightFlare : ComponentAction<Light>
{
  [RequiredField]
  [CheckForComponent(typeof (Light))]
  public FsmOwnerDefault gameObject;
  public Flare lightFlare;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.lightFlare = (Flare) null;
  }

  public override void OnEnter()
  {
    this.DoSetLightRange();
    this.Finish();
  }

  private void DoSetLightRange()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.light.flare = this.lightFlare;
  }
}
