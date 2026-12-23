// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FaceDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Object will flip to face the direction it is moving on X Axis.")]
public class FaceDirection : RigidBody2dActionBase
{
  [RequiredField]
  [CheckForComponent(typeof (Rigidbody2D))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Does the target's sprite face right?")]
  public FsmBool spriteFacesRight;
  public bool playNewAnimation;
  public FsmString newAnimationClip;
  public bool everyFrame;
  public bool pauseBetweenTurns;
  public FsmFloat pauseTime;
  private FsmGameObject target;
  private tk2dSpriteAnimator _sprite;
  private float xScale;
  private float pauseTimer;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.spriteFacesRight = (FsmBool) false;
    this.everyFrame = false;
    this.playNewAnimation = false;
    this.newAnimationClip = (FsmString) null;
  }

  public override void OnEnter()
  {
    this.CacheRigidBody2d(this.Fsm.GetOwnerDefaultTarget(this.gameObject));
    this.target = (FsmGameObject) this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    this._sprite = this.target.Value.GetComponent<tk2dSpriteAnimator>();
    this.xScale = this.target.Value.transform.localScale.x;
    if ((double) this.xScale < 0.0)
      this.xScale *= -1f;
    this.DoFace();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoFace();

  private void DoFace()
  {
    if ((Object) this.rb2d == (Object) null)
      return;
    Vector2 velocity = this.rb2d.velocity;
    Vector3 localScale = this.target.Value.transform.localScale;
    float x = velocity.x;
    if ((double) this.pauseTimer <= 0.0 || !this.pauseBetweenTurns)
    {
      if ((double) x > 0.0)
      {
        if (this.spriteFacesRight.Value)
        {
          if ((double) localScale.x != (double) this.xScale)
          {
            this.pauseTimer = this.pauseTime.Value;
            localScale.x = this.xScale;
            if (this.playNewAnimation)
            {
              this._sprite.Play(this.newAnimationClip.Value);
              this._sprite.PlayFromFrame(0);
            }
          }
        }
        else if ((double) localScale.x != -(double) this.xScale)
        {
          this.pauseTimer = this.pauseTime.Value;
          localScale.x = -this.xScale;
          if (this.playNewAnimation)
          {
            this._sprite.Play(this.newAnimationClip.Value);
            this._sprite.PlayFromFrame(0);
          }
        }
      }
      else if ((double) x <= 0.0)
      {
        if (this.spriteFacesRight.Value)
        {
          if ((double) localScale.x != -(double) this.xScale)
          {
            this.pauseTimer = this.pauseTime.Value;
            localScale.x = -this.xScale;
            if (this.playNewAnimation)
            {
              this._sprite.Play(this.newAnimationClip.Value);
              this._sprite.PlayFromFrame(0);
            }
          }
        }
        else if ((double) localScale.x != (double) this.xScale)
        {
          this.pauseTimer = this.pauseTime.Value;
          localScale.x = this.xScale;
          if (this.playNewAnimation)
          {
            this._sprite.Play(this.newAnimationClip.Value);
            this._sprite.PlayFromFrame(0);
          }
        }
      }
    }
    else
      this.pauseTimer -= Time.deltaTime;
    this.target.Value.transform.localScale = new Vector3(localScale.x, this.target.Value.transform.localScale.y, this.target.Value.transform.localScale.z);
  }
}
