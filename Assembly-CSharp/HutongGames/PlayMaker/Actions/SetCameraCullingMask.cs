// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetCameraCullingMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Camera)]
[HutongGames.PlayMaker.Tooltip("Sets the Culling Mask used by the Camera.")]
public class SetCameraCullingMask : ComponentAction<Camera>
{
  [RequiredField]
  [CheckForComponent(typeof (Camera))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Cull these layers.")]
  [UIHint(UIHint.Layer)]
  public FsmInt[] cullingMask;
  [HutongGames.PlayMaker.Tooltip("Invert the mask, so you cull all layers except those defined above.")]
  public FsmBool invertMask;
  public bool everyFrame;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.cullingMask = new FsmInt[0];
    this.invertMask = (FsmBool) false;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoSetCameraCullingMask();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoSetCameraCullingMask();

  private void DoSetCameraCullingMask()
  {
    if (!this.UpdateCache(this.Fsm.GetOwnerDefaultTarget(this.gameObject)))
      return;
    this.camera.cullingMask = ActionHelpers.LayerArrayToLayerMask(this.cullingMask, this.invertMask.Value);
  }
}
