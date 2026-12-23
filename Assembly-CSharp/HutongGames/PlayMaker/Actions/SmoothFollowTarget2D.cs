// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SmoothFollowTarget2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Camera)]
[HutongGames.PlayMaker.Tooltip("Follows a target GameObject smoothly in 2D space")]
public class SmoothFollowTarget2D : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Camera to control.")]
  [CheckForComponent(typeof (Camera))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The GameObject to follow.")]
  public FsmGameObject targetObject;
  [RequiredField]
  public float dampTime;
  private Camera camera;
  private GameObject target;
  private Transform transform;

  public override void Reset() => this.dampTime = 0.1f;

  public override void OnEnter()
  {
    this.camera = this.Fsm.GetOwnerDefaultTarget(this.gameObject).GetComponent<Camera>();
    if (this.targetObject == null || (Object) this.camera == (Object) null)
      return;
    this.target = this.targetObject.Value;
  }

  public override void OnUpdate()
  {
    Vector3 target = this.camera.transform.position + (this.target.transform.position - this.camera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, this.camera.WorldToViewportPoint(this.target.transform.position).z)));
    Vector3 zero = Vector3.zero;
    this.camera.transform.position = Vector3.SmoothDamp(this.camera.transform.position, target, ref zero, this.dampTime);
  }
}
