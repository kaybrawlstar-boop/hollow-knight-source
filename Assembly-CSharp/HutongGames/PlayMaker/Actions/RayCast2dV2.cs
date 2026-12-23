// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RayCast2dV2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Casts a Ray against all Colliders in the scene. A raycast is conceptually like a laser beam that is fired from a point in space along a particular direction. Any object making contact with the beam can be detected and reported. Use GetRaycastHit2dInfo to get more detailed info. CHERRYNOTE: Added ability to measure distance in units to hit point.")]
public class RayCast2dV2 : FsmStateAction
{
  [ActionSection("Setup")]
  [HutongGames.PlayMaker.Tooltip("Start ray at game object position. \nOr use From Position parameter.")]
  public FsmOwnerDefault fromGameObject;
  [HutongGames.PlayMaker.Tooltip("Start ray at a vector2 world position. \nOr use Game Object parameter.")]
  public FsmVector2 fromPosition;
  [HutongGames.PlayMaker.Tooltip("A vector2 direction vector")]
  public FsmVector2 direction;
  [HutongGames.PlayMaker.Tooltip("Cast the ray in world or local space. Note if no Game Object is specified, the direction is in world space.")]
  public Space space;
  [HutongGames.PlayMaker.Tooltip("The length of the ray. Set to -1 for infinity.")]
  public FsmFloat distance;
  [HutongGames.PlayMaker.Tooltip("Only include objects with a Z coordinate (depth) greater than this value. leave to none for no effect")]
  public FsmInt minDepth;
  [HutongGames.PlayMaker.Tooltip("Only include objects with a Z coordinate (depth) less than this value. leave to none")]
  public FsmInt maxDepth;
  [ActionSection("Result")]
  [HutongGames.PlayMaker.Tooltip("Event to send if the ray hits an object.")]
  [UIHint(UIHint.Variable)]
  public FsmEvent hitEvent;
  [HutongGames.PlayMaker.Tooltip("Set a bool variable to true if hit something, otherwise false.")]
  [UIHint(UIHint.Variable)]
  public FsmBool storeDidHit;
  [HutongGames.PlayMaker.Tooltip("Store the game object hit in a variable.")]
  [UIHint(UIHint.Variable)]
  public FsmGameObject storeHitObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the 2d position of the ray hit point and store it in a variable.")]
  public FsmVector2 storeHitPoint;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the 2d normal at the hit point and store it in a variable.")]
  public FsmVector2 storeHitNormal;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the distance along the ray to the hit point and store it in a variable.")]
  public FsmFloat storeHitDistance;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Get the distance in units... hopefully.")]
  public FsmFloat storeDistance;
  [ActionSection("Filter")]
  [HutongGames.PlayMaker.Tooltip("Set how often to cast a ray. 0 = once, don't repeat; 1 = everyFrame; 2 = every other frame... \nSince raycasts can get expensive use the highest repeat interval you can get away with.")]
  public FsmInt repeatInterval;
  [UIHint(UIHint.Layer)]
  [HutongGames.PlayMaker.Tooltip("Pick only from these layers.")]
  public FsmInt[] layerMask;
  [HutongGames.PlayMaker.Tooltip("Invert the mask, so you pick from all layers except those defined above.")]
  public FsmBool invertMask;
  [ActionSection("Debug")]
  [HutongGames.PlayMaker.Tooltip("The color to use for the debug line.")]
  public FsmColor debugColor;
  [HutongGames.PlayMaker.Tooltip("Draw a debug line. Note: Check Gizmos in the Game View to see it in game.")]
  public FsmBool debug;
  private Transform _trans;
  private int repeat;

  public override void Reset()
  {
    this.fromGameObject = (FsmOwnerDefault) null;
    FsmVector2 fsmVector2_1 = new FsmVector2();
    fsmVector2_1.UseVariable = true;
    this.fromPosition = fsmVector2_1;
    FsmVector2 fsmVector2_2 = new FsmVector2();
    fsmVector2_2.UseVariable = true;
    this.direction = fsmVector2_2;
    this.space = Space.Self;
    FsmInt fsmInt1 = new FsmInt();
    fsmInt1.UseVariable = true;
    this.minDepth = fsmInt1;
    FsmInt fsmInt2 = new FsmInt();
    fsmInt2.UseVariable = true;
    this.maxDepth = fsmInt2;
    this.distance = (FsmFloat) 100f;
    this.hitEvent = (FsmEvent) null;
    this.storeDidHit = (FsmBool) null;
    this.storeHitObject = (FsmGameObject) null;
    this.storeHitPoint = (FsmVector2) null;
    this.storeHitNormal = (FsmVector2) null;
    this.storeHitDistance = (FsmFloat) null;
    this.repeatInterval = (FsmInt) 1;
    this.layerMask = new FsmInt[0];
    this.invertMask = (FsmBool) false;
    this.debugColor = (FsmColor) Color.yellow;
    this.debug = (FsmBool) false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.fromGameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._trans = ownerDefaultTarget.transform;
    this.DoRaycast();
    if (this.repeatInterval.Value != 0)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    --this.repeat;
    if (this.repeat != 0)
      return;
    this.DoRaycast();
  }

  private void DoRaycast()
  {
    this.repeat = this.repeatInterval.Value;
    if ((double) this.distance.Value == 0.0)
      return;
    Vector2 origin = this.fromPosition.Value;
    if ((Object) this._trans != (Object) null)
    {
      origin.x += this._trans.position.x;
      origin.y += this._trans.position.y;
    }
    float num1 = float.PositiveInfinity;
    if ((double) this.distance.Value > 0.0)
      num1 = this.distance.Value;
    Vector2 normalized = this.direction.Value.normalized;
    if ((Object) this._trans != (Object) null && this.space == Space.Self)
    {
      Vector3 vector3 = this._trans.TransformDirection(new Vector3(this.direction.Value.x, this.direction.Value.y, 0.0f));
      normalized.x = vector3.x;
      normalized.y = vector3.y;
    }
    RaycastHit2D info;
    if (this.minDepth.IsNone && this.maxDepth.IsNone)
    {
      info = Physics2D.Raycast(origin, normalized, num1, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value));
    }
    else
    {
      float minDepth = this.minDepth.IsNone ? float.NegativeInfinity : (float) this.minDepth.Value;
      float maxDepth = this.maxDepth.IsNone ? float.PositiveInfinity : (float) this.maxDepth.Value;
      info = Physics2D.Raycast(origin, normalized, num1, ActionHelpers.LayerArrayToLayerMask(this.layerMask, this.invertMask.Value), minDepth, maxDepth);
    }
    PlayMakerUnity2d.RecordLastRaycastHitInfo(this.Fsm, info);
    bool flag = (Object) info.collider != (Object) null;
    this.storeDidHit.Value = flag;
    if (flag)
    {
      this.storeHitObject.Value = info.collider.gameObject;
      this.storeHitPoint.Value = info.point;
      this.storeHitNormal.Value = info.normal;
      this.storeHitDistance.Value = info.fraction;
      this.storeDistance.Value = info.distance;
      this.Fsm.Event(this.hitEvent);
    }
    if (!this.debug.Value)
      return;
    float num2 = Mathf.Min(num1, 1000f);
    Vector3 start = new Vector3(origin.x, origin.y, 0.0f);
    Debug.DrawLine(start, start + new Vector3(normalized.x, normalized.y, 0.0f) * num2, this.debugColor.Value);
  }
}
