// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FaceObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Enemy AI")]
[HutongGames.PlayMaker.Tooltip("Object A will flip to face Object B horizontally.")]
public class FaceObject : FsmStateAction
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
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;
  private float xScale;
  private FsmVector3 vector;
  private tk2dSpriteAnimator _sprite;

  public override void Reset()
  {
    this.objectA = (FsmGameObject) null;
    this.objectB = (FsmGameObject) null;
    this.newAnimationClip = (FsmString) null;
    this.spriteFacesRight = (FsmBool) false;
    this.everyFrame = false;
    this.resetFrame = false;
    this.playNewAnimation = false;
  }

  public override void OnEnter()
  {
    this._sprite = this.objectA.Value.GetComponent<tk2dSpriteAnimator>();
    if ((Object) this._sprite == (Object) null)
      this.Finish();
    this.xScale = this.objectA.Value.transform.localScale.x;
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
    Vector3 localScale = this.objectA.Value.transform.localScale;
    if ((Object) this.objectB.Value == (Object) null || this.objectB.IsNone)
      this.Finish();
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
            this._sprite.Play(this.newAnimationClip.Value);
        }
      }
      else if ((double) localScale.x != -(double) this.xScale)
      {
        localScale.x = -this.xScale;
        if (this.resetFrame)
          this._sprite.PlayFromFrame(0);
        if (this.playNewAnimation)
          this._sprite.Play(this.newAnimationClip.Value);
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
          this._sprite.Play(this.newAnimationClip.Value);
      }
    }
    else if ((double) localScale.x != (double) this.xScale)
    {
      localScale.x = this.xScale;
      if (this.resetFrame)
        this._sprite.PlayFromFrame(0);
      if (this.playNewAnimation)
        this._sprite.Play(this.newAnimationClip.Value);
    }
    this.objectA.Value.transform.localScale = new Vector3(localScale.x, this.objectA.Value.transform.localScale.y, this.objectA.Value.transform.localScale.z);
  }
}
