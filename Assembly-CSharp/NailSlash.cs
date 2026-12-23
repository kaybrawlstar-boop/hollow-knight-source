// Decompiled with JetBrains decompiler
// Type: NailSlash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using Modding;
using System;
using UnityEngine;

#nullable disable
public class NailSlash : MonoBehaviour
{
  public string animName;
  public Vector3 scale;
  private HeroController heroCtrl;
  private PlayMakerFSM slashFsm;
  private tk2dSpriteAnimator anim;
  private MeshRenderer mesh;
  private float slashAngle;
  private bool struck;
  private bool longnail;
  private bool mantis;
  private bool fury;
  private bool slashing;
  private int stepCounter;
  private PolygonCollider2D poly;
  private int polyCounter;
  private bool animCompleted;
  private AudioSource audio;
  private PolygonCollider2D clashTinkPoly;

  private void Awake()
  {
    try
    {
      this.heroCtrl = this.transform.root.GetComponent<HeroController>();
    }
    catch (NullReferenceException ex)
    {
      Debug.LogError((object) $"NailSlash: could not find HeroController on parent: {this.transform.root.name} {ex?.ToString()}");
    }
    this.audio = this.GetComponent<AudioSource>();
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
    this.slashFsm = this.GetComponent<PlayMakerFSM>();
    this.poly = this.GetComponent<PolygonCollider2D>();
    this.mesh = this.GetComponent<MeshRenderer>();
    this.clashTinkPoly = this.transform.Find("Clash Tink").GetComponent<PolygonCollider2D>();
    this.poly.enabled = false;
    this.mesh.enabled = false;
  }

  public void StartSlash()
  {
    this.audio.Play();
    this.slashAngle = this.slashFsm.FsmVariables.FindFsmFloat("direction").Value;
    if (this.mantis && this.longnail)
    {
      this.transform.localScale = new Vector3(this.scale.x * 1.4f, this.scale.y * 1.4f, this.scale.z);
      this.anim.Play(this.animName + " M");
    }
    else if (this.mantis)
    {
      this.transform.localScale = new Vector3(this.scale.x * 1.25f, this.scale.y * 1.25f, this.scale.z);
      this.anim.Play(this.animName + " M");
    }
    else if (this.longnail)
    {
      this.transform.localScale = new Vector3(this.scale.x * 1.15f, this.scale.y * 1.15f, this.scale.z);
      this.anim.Play(this.animName);
    }
    else
    {
      this.transform.localScale = this.scale;
      this.anim.Play(this.animName);
    }
    if (this.fury)
      this.anim.Play(this.animName + " F");
    this.anim.PlayFromFrame(0);
    this.stepCounter = 0;
    this.polyCounter = 0;
    this.poly.enabled = false;
    this.clashTinkPoly.enabled = false;
    this.animCompleted = false;
    this.anim.AnimationCompleted = new Action<tk2dSpriteAnimator, tk2dSpriteAnimationClip>(this.Disable);
    this.slashing = true;
    this.mesh.enabled = true;
  }

  private void FixedUpdate()
  {
    if (!this.slashing)
      return;
    if (this.stepCounter == 1)
    {
      this.poly.enabled = true;
      this.clashTinkPoly.enabled = true;
    }
    if (this.stepCounter >= 5 && (double) this.polyCounter > 0.0)
    {
      this.poly.enabled = false;
      this.clashTinkPoly.enabled = false;
    }
    if (this.animCompleted && this.polyCounter > 1)
      this.CancelAttack();
    if (this.poly.enabled)
      ++this.polyCounter;
    ++this.stepCounter;
  }

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    ModHooks.OnSlashHit(otherCollider, this.gameObject);
    this.orig_OnTriggerEnter2D(otherCollider);
  }

  private void Bounce(Collider2D otherCollider, bool useEffects)
  {
    PlayMakerFSM playMakerFsm = FSMUtility.LocateFSM(otherCollider.gameObject, "Bounce Shroom");
    if ((bool) (UnityEngine.Object) playMakerFsm)
    {
      playMakerFsm.SendEvent("BOUNCE UPWARD");
    }
    else
    {
      BounceShroom component = otherCollider.GetComponent<BounceShroom>();
      if (!(bool) (UnityEngine.Object) component)
        return;
      component.BounceLarge(useEffects);
    }
  }

  private void OnTriggerStay2D(Collider2D otherCollider) => this.OnTriggerEnter2D(otherCollider);

  private void Disable(tk2dSpriteAnimator sprite, tk2dSpriteAnimationClip clip)
  {
    this.animCompleted = true;
  }

  public void SetLongnail(bool set) => this.longnail = set;

  public void SetMantis(bool set) => this.mantis = set;

  public void SetFury(bool set) => this.fury = set;

  public void CancelAttack()
  {
    this.slashing = false;
    this.poly.enabled = false;
    this.clashTinkPoly.enabled = false;
    this.mesh.enabled = false;
  }

  private void orig_OnTriggerEnter2D(Collider2D otherCollider)
  {
    if (!((UnityEngine.Object) otherCollider != (UnityEngine.Object) null))
      return;
    if ((double) this.slashAngle == 0.0)
    {
      int layer = otherCollider.gameObject.layer;
      if (layer == 11 && ((UnityEngine.Object) otherCollider.gameObject.GetComponent<NonBouncer>() == (UnityEngine.Object) null || !otherCollider.gameObject.GetComponent<NonBouncer>().active))
      {
        if ((UnityEngine.Object) otherCollider.gameObject.GetComponent<BounceShroom>() != (UnityEngine.Object) null)
        {
          this.heroCtrl.RecoilLeftLong();
          this.Bounce(otherCollider, false);
        }
        else
          this.heroCtrl.RecoilLeft();
      }
      if (layer != 19 || !((UnityEngine.Object) otherCollider.gameObject.GetComponent<BounceShroom>() != (UnityEngine.Object) null))
        return;
      this.heroCtrl.RecoilLeftLong();
      this.Bounce(otherCollider, false);
    }
    else if ((double) this.slashAngle == 180.0)
    {
      int layer = otherCollider.gameObject.layer;
      if (layer == 11 && ((UnityEngine.Object) otherCollider.gameObject.GetComponent<NonBouncer>() == (UnityEngine.Object) null || !otherCollider.gameObject.GetComponent<NonBouncer>().active))
      {
        if ((UnityEngine.Object) otherCollider.gameObject.GetComponent<BounceShroom>() != (UnityEngine.Object) null)
        {
          this.heroCtrl.RecoilRightLong();
          this.Bounce(otherCollider, false);
        }
        else
          this.heroCtrl.RecoilRight();
      }
      if (layer != 19 || !((UnityEngine.Object) otherCollider.gameObject.GetComponent<BounceShroom>() != (UnityEngine.Object) null))
        return;
      this.heroCtrl.RecoilRightLong();
      this.Bounce(otherCollider, false);
    }
    else if ((double) this.slashAngle == 90.0)
    {
      int layer = otherCollider.gameObject.layer;
      if (layer == 11 && ((UnityEngine.Object) otherCollider.gameObject.GetComponent<NonBouncer>() == (UnityEngine.Object) null || !otherCollider.gameObject.GetComponent<NonBouncer>().active))
      {
        if ((UnityEngine.Object) otherCollider.gameObject.GetComponent<BounceShroom>() != (UnityEngine.Object) null)
        {
          this.heroCtrl.RecoilDown();
          this.Bounce(otherCollider, false);
        }
        else
          this.heroCtrl.RecoilDown();
      }
      if (layer != 19 || !((UnityEngine.Object) otherCollider.gameObject.GetComponent<BounceShroom>() != (UnityEngine.Object) null))
        return;
      this.heroCtrl.RecoilDown();
      this.Bounce(otherCollider, false);
    }
    else
    {
      if ((double) this.slashAngle != 270.0)
        return;
      switch ((PhysLayers) otherCollider.gameObject.layer)
      {
        case PhysLayers.ENEMIES:
        case PhysLayers.HERO_ATTACK:
        case PhysLayers.INTERACTIVE_OBJECT:
          if (!((UnityEngine.Object) otherCollider.gameObject.GetComponent<NonBouncer>() == (UnityEngine.Object) null) && otherCollider.gameObject.GetComponent<NonBouncer>().active)
            break;
          if ((UnityEngine.Object) otherCollider.gameObject.GetComponent<BigBouncer>() != (UnityEngine.Object) null)
          {
            this.heroCtrl.BounceHigh();
            break;
          }
          if ((UnityEngine.Object) otherCollider.gameObject.GetComponent<BounceShroom>() != (UnityEngine.Object) null)
          {
            this.heroCtrl.ShroomBounce();
            this.Bounce(otherCollider, true);
            break;
          }
          this.heroCtrl.Bounce();
          break;
      }
    }
  }
}
