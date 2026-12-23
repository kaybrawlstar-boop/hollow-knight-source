// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.MousePick2d
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Perform a Mouse Pick on a 2d scene and stores the results. Use Ray Distance to set how close the camera must be to pick the 2d object.")]
public class MousePick2d : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store if a GameObject was picked in a Bool variable. True if a GameObject was picked, otherwise false.")]
  public FsmBool storeDidPickObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the picked GameObject in a variable.")]
  public FsmGameObject storeGameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the picked point in a variable.")]
  public FsmVector2 storePoint;
  [UIHint(UIHint.Layer)]
  [HutongGames.PlayMaker.Tooltip("Pick only from these layers.")]
  public FsmInt[] layerMask;
  [HutongGames.PlayMaker.Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
  public FsmBool invertMask;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.storeDidPickObject = (FsmBool) null;
    this.storeGameObject = (FsmGameObject) null;
    this.storePoint = (FsmVector2) null;
    this.layerMask = new FsmInt[0];
    this.invertMask = (FsmBool) false;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoMousePick2d();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoMousePick2d();

  private void DoMousePick2d()
  {
    RaycastHit2D rayIntersection = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(Input.mousePosition), float.PositiveInfinity, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
    bool flag = (Object) rayIntersection.collider != (Object) null;
    this.storeDidPickObject.Value = flag;
    if (flag)
    {
      this.storeGameObject.Value = rayIntersection.collider.gameObject;
      this.storePoint.Value = rayIntersection.point;
    }
    else
    {
      this.storeGameObject.Value = (GameObject) null;
      this.storePoint.Value = (Vector2) Vector3.zero;
    }
  }
}
