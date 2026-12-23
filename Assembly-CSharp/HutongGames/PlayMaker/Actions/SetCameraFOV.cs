// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetCameraFOV
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Camera)]
[HutongGames.PlayMaker.Tooltip("Sets Field of View used by the Camera.")]
public class SetCameraFOV : ComponentAction<Camera>
{
  [RequiredField]
  [CheckForComponent(typeof (Camera))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  public FsmFloat fieldOfView;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.fieldOfView = (FsmFloat) 50f;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetCameraFOV();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetCameraFOV();

  private void DoSetCameraFOV()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.camera.fieldOfView = this.fieldOfView.Value;
  }
}
