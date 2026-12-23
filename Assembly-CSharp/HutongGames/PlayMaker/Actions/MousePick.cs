// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.MousePick
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Perform a Mouse Pick on the scene from the Main Camera and stores the results. Use Ray Distance to set how close the camera must be to pick the object.")]
public class MousePick : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Set the length of the ray to cast from the Main Camera.")]
  public FsmFloat rayDistance = (FsmFloat) 100f;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Set Bool variable true if an object was picked, false if not.")]
  public FsmBool storeDidPickObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the picked GameObject.")]
  public FsmGameObject storeGameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the point of contact.")]
  public FsmVector3 storePoint;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the normal at the point of contact.")]
  public FsmVector3 storeNormal;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the distance to the point of contact.")]
  public FsmFloat storeDistance;
  [UIHint(UIHint.Layer)]
  [HutongGames.PlayMaker.Tooltip("Pick only from these layers.")]
  public FsmInt[] layerMask;
  [HutongGames.PlayMaker.Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
  public FsmBool invertMask;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.rayDistance = (FsmFloat) 100f;
    this.storeDidPickObject = (FsmBool) null;
    this.storeGameObject = (FsmGameObject) null;
    this.storePoint = (FsmVector3) null;
    this.storeNormal = (FsmVector3) null;
    this.storeDistance = (FsmFloat) null;
    this.layerMask = new FsmInt[0];
    this.invertMask = (FsmBool) false;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoMousePick();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoMousePick();

  private void DoMousePick()
  {
    RaycastHit raycastHit = ActionHelpers.MousePick(this.rayDistance.Value, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
    bool flag = (Object) raycastHit.collider != (Object) null;
    this.storeDidPickObject.Value = flag;
    if (flag)
    {
      this.storeGameObject.Value = raycastHit.collider.gameObject;
      this.storeDistance.Value = raycastHit.distance;
      this.storePoint.Value = raycastHit.point;
      this.storeNormal.Value = raycastHit.normal;
    }
    else
    {
      this.storeGameObject.Value = (GameObject) null;
      this.storeDistance.Value = float.PositiveInfinity;
      this.storePoint.Value = Vector3.zero;
      this.storeNormal.Value = Vector3.zero;
    }
  }
}
