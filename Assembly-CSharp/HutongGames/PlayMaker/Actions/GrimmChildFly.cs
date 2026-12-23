// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GrimmChildFly
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Object A will flip to face Object B horizontally.")]
public class GrimmChildFly : FsmStateAction
{
  [RequiredField]
  public FsmGameObject objectA;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmGameObject objectB;
  [HutongGames.PlayMaker.Tooltip("Does object A's sprite face right?")]
  public FsmBool spriteFacesRight;
  public bool playNewAnimation;
  public FsmString newAnimationClip;
  public bool resetFrame = true;
  public FsmFloat fastAnimSpeed;
  public FsmString fastAnimationClip;
  public FsmString normalAnimationClip;
  public FsmFloat pauseBetweenAnimChange;
  private float xScale;
  public bool flyingFast;
  private FsmVector3 vector;
  private tk2dSpriteAnimator _sprite;
  private Rigidbody2D rb2d;
  private float timer;
  private bool animatingFast;

  public override void Reset()
  {
    this.objectA = (FsmGameObject) null;
    this.objectB = (FsmGameObject) null;
    this.newAnimationClip = (FsmString) null;
    this.spriteFacesRight = (FsmBool) false;
    this.resetFrame = false;
    this.playNewAnimation = false;
    this.flyingFast = false;
    this.pauseBetweenAnimChange = (FsmFloat) null;
    this.timer = 0.0f;
    this.animatingFast = false;
  }

  public override void OnEnter()
  {
    this._sprite = this.objectA.Value.GetComponent<tk2dSpriteAnimator>();
    this.rb2d = this.objectA.Value.GetComponent<Rigidbody2D>();
    this.xScale = this.objectA.Value.transform.localScale.x;
    if ((double) this.xScale < 0.0)
      this.xScale *= -1f;
    this.DoFace();
  }

  public override void OnUpdate() => this.DoFace();

  private void DoFace()
  {
    Vector3 localScale = this.objectA.Value.transform.localScale;
    if ((double) this.objectA.Value.transform.position.x < (double) this.objectB.Value.transform.position.x)
    {
      if (this.spriteFacesRight.Value)
      {
        if ((double) localScale.x != (double) this.xScale)
        {
          localScale.x = this.xScale;
          if (this.resetFrame)
            this._sprite.PlayFromFrame(0);
          if (this.playNewAnimation)
          {
            this._sprite.Play(this.newAnimationClip.Value);
            this.flyingFast = false;
          }
        }
      }
      else if ((double) localScale.x != -(double) this.xScale)
      {
        localScale.x = -this.xScale;
        if (this.resetFrame)
          this._sprite.PlayFromFrame(0);
        if (this.playNewAnimation)
        {
          this._sprite.Play(this.newAnimationClip.Value);
          this.flyingFast = false;
        }
      }
    }
    else if (this.spriteFacesRight.Value)
    {
      if ((double) localScale.x != -(double) this.xScale)
      {
        localScale.x = -this.xScale;
        if (this.resetFrame)
          this._sprite.PlayFromFrame(0);
        if (this.playNewAnimation)
        {
          this._sprite.Play(this.newAnimationClip.Value);
          this.flyingFast = false;
        }
      }
    }
    else if ((double) localScale.x != (double) this.xScale)
    {
      localScale.x = this.xScale;
      if (this.resetFrame)
        this._sprite.PlayFromFrame(0);
      if (this.playNewAnimation)
      {
        this._sprite.Play(this.newAnimationClip.Value);
        this.flyingFast = false;
      }
    }
    if (!this.flyingFast && (double) this.timer <= 0.0 && ((double) this.rb2d.velocity.x > (double) this.fastAnimSpeed.Value || (double) this.rb2d.velocity.x < -(double) this.fastAnimSpeed.Value))
    {
      this.flyingFast = true;
      this._sprite.Play(this.fastAnimationClip.Value);
      this.timer = this.pauseBetweenAnimChange.Value;
    }
    if (this.flyingFast && (double) this.timer <= 0.0 && (double) this.rb2d.velocity.x < (double) this.fastAnimSpeed.Value && (double) this.rb2d.velocity.x > -(double) this.fastAnimSpeed.Value)
    {
      this.flyingFast = false;
      this._sprite.Play(this.normalAnimationClip.Value);
      this.timer = this.pauseBetweenAnimChange.Value;
    }
    if ((double) this.timer > 0.0)
      this.timer -= Time.deltaTime;
    this.objectA.Value.transform.localScale = new Vector3(localScale.x, this.objectA.Value.transform.localScale.y, this.objectA.Value.transform.localScale.z);
  }
}
