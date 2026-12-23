// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CheckCollisionSide
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Physics)]
[HutongGames.PlayMaker.Tooltip("Detect additional collisions between the Owner of this FSM and other object with additional raycasting.")]
public class CheckCollisionSide : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmBool topHit;
  [UIHint(UIHint.Variable)]
  public FsmBool rightHit;
  [UIHint(UIHint.Variable)]
  public FsmBool bottomHit;
  [UIHint(UIHint.Variable)]
  public FsmBool leftHit;
  public FsmEvent topHitEvent;
  public FsmEvent rightHitEvent;
  public FsmEvent bottomHitEvent;
  public FsmEvent leftHitEvent;
  public bool otherLayer;
  public int otherLayerNumber;
  public FsmBool ignoreTriggers;
  private PlayMakerUnity2DProxy _proxy;
  private Collider2D col2d;
  private const float RAYCAST_LENGTH = 0.08f;
  private List<Vector2> topRays;
  private List<Vector2> rightRays;
  private List<Vector2> bottomRays;
  private List<Vector2> leftRays;
  private bool checkUp;
  private bool checkDown;
  private bool checkLeft;
  private bool checkRight;

  public override void Reset()
  {
    this.checkUp = false;
    this.checkDown = false;
    this.checkLeft = false;
    this.checkRight = false;
  }

  public override void OnEnter()
  {
    this.col2d = this.Fsm.GameObject.GetComponent<Collider2D>();
    this.topRays = new List<Vector2>(3);
    this.rightRays = new List<Vector2>(3);
    this.bottomRays = new List<Vector2>(3);
    this.leftRays = new List<Vector2>(3);
    this._proxy = this.Owner.GetComponent<PlayMakerUnity2DProxy>();
    if ((Object) this._proxy == (Object) null)
      this._proxy = this.Owner.AddComponent<PlayMakerUnity2DProxy>();
    this._proxy.AddOnCollisionStay2dDelegate(new PlayMakerUnity2DProxy.OnCollisionStay2dDelegate(this.DoCollisionStay2D));
    this.checkUp = !this.topHit.IsNone || this.topHitEvent != null;
    this.checkRight = !this.rightHit.IsNone || this.rightHitEvent != null;
    this.checkDown = !this.bottomHit.IsNone || this.bottomHitEvent != null;
    if (!this.leftHit.IsNone || this.leftHitEvent != null)
      this.checkLeft = true;
    else
      this.checkLeft = false;
  }

  public override void OnExit()
  {
    this._proxy.RemoveOnCollisionStay2dDelegate(new PlayMakerUnity2DProxy.OnCollisionStay2dDelegate(this.DoCollisionStay2D));
  }

  public override void OnUpdate()
  {
    if (!this.topHit.Value && !this.bottomHit.Value && !this.rightHit.Value && !this.leftHit.Value)
      return;
    if (!this.otherLayer)
      this.CheckTouching((LayerMask) 8);
    else
      this.CheckTouching((LayerMask) this.otherLayerNumber);
  }

  public new void DoCollisionStay2D(Collision2D collision)
  {
    if (!this.otherLayer)
    {
      if (collision.gameObject.layer != 8)
        return;
      this.CheckTouching((LayerMask) 8);
    }
    else
      this.CheckTouching((LayerMask) this.otherLayerNumber);
  }

  public new void DoCollisionExit2D(Collision2D collision)
  {
    this.topHit.Value = false;
    this.rightHit.Value = false;
    this.bottomHit.Value = false;
    this.leftHit.Value = false;
  }

  private void CheckTouching(LayerMask layer)
  {
    if (this.checkUp)
    {
      this.topRays.Clear();
      this.topRays.Add(new Vector2(this.col2d.bounds.min.x, this.col2d.bounds.max.y));
      this.topRays.Add(new Vector2(this.col2d.bounds.center.x, this.col2d.bounds.max.y));
      this.topRays.Add((Vector2) this.col2d.bounds.max);
      this.topHit.Value = false;
      for (int index = 0; index < 3; ++index)
      {
        RaycastHit2D raycastHit2D = Physics2D.Raycast(this.topRays[index], Vector2.up, 0.08f, 1 << (int) layer);
        if ((Object) raycastHit2D.collider != (Object) null && (!this.ignoreTriggers.Value || !raycastHit2D.collider.isTrigger))
        {
          this.topHit.Value = true;
          this.Fsm.Event(this.topHitEvent);
          break;
        }
      }
    }
    if (this.checkRight)
    {
      this.rightRays.Clear();
      this.rightRays.Add((Vector2) this.col2d.bounds.max);
      this.rightRays.Add(new Vector2(this.col2d.bounds.max.x, this.col2d.bounds.center.y));
      this.rightRays.Add(new Vector2(this.col2d.bounds.max.x, this.col2d.bounds.min.y));
      this.rightHit.Value = false;
      for (int index = 0; index < 3; ++index)
      {
        RaycastHit2D raycastHit2D = Physics2D.Raycast(this.rightRays[index], Vector2.right, 0.08f, 1 << (int) layer);
        if ((Object) raycastHit2D.collider != (Object) null && (!this.ignoreTriggers.Value || !raycastHit2D.collider.isTrigger))
        {
          this.rightHit.Value = true;
          this.Fsm.Event(this.rightHitEvent);
          break;
        }
      }
    }
    if (this.checkDown)
    {
      this.bottomRays.Clear();
      this.bottomRays.Add(new Vector2(this.col2d.bounds.max.x, this.col2d.bounds.min.y));
      this.bottomRays.Add(new Vector2(this.col2d.bounds.center.x, this.col2d.bounds.min.y));
      this.bottomRays.Add((Vector2) this.col2d.bounds.min);
      this.bottomHit.Value = false;
      for (int index = 0; index < 3; ++index)
      {
        RaycastHit2D raycastHit2D = Physics2D.Raycast(this.bottomRays[index], -Vector2.up, 0.08f, 1 << (int) layer);
        if ((Object) raycastHit2D.collider != (Object) null && (!this.ignoreTriggers.Value || !raycastHit2D.collider.isTrigger))
        {
          this.bottomHit.Value = true;
          this.Fsm.Event(this.bottomHitEvent);
          break;
        }
      }
    }
    if (!this.checkLeft)
      return;
    this.leftRays.Clear();
    this.leftRays.Add((Vector2) this.col2d.bounds.min);
    this.leftRays.Add(new Vector2(this.col2d.bounds.min.x, this.col2d.bounds.center.y));
    this.leftRays.Add(new Vector2(this.col2d.bounds.min.x, this.col2d.bounds.max.y));
    this.leftHit.Value = false;
    for (int index = 0; index < 3; ++index)
    {
      RaycastHit2D raycastHit2D = Physics2D.Raycast(this.leftRays[index], -Vector2.right, 0.08f, 1 << (int) layer);
      if ((Object) raycastHit2D.collider != (Object) null && (!this.ignoreTriggers.Value || !raycastHit2D.collider.isTrigger))
      {
        this.leftHit.Value = true;
        this.Fsm.Event(this.leftHitEvent);
        break;
      }
    }
  }

  public enum CollisionSide
  {
    top,
    left,
    right,
    bottom,
    other,
  }
}
