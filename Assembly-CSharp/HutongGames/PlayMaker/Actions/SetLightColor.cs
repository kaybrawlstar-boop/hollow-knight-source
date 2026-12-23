// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetLightColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Lights)]
[HutongGames.PlayMaker.Tooltip("Sets the Color of a Light.")]
public class SetLightColor : ComponentAction<Light>
{
  [RequiredField]
  [CheckForComponent(typeof (Light))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmColor lightColor;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.lightColor = (FsmColor) Color.white;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetLightColor();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetLightColor();

  private void DoSetLightColor()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.light.color = this.lightColor.Value;
  }
}
