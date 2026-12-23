// Decompiled with JetBrains decompiler
// Type: DashEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class DashEffect : MonoBehaviour
{
  public GameObject heroDashPuff;
  public GameObject dashDust;
  public GameObject dashBone;
  public GameObject dashGrass;
  public GameObject waterCut;
  public tk2dSpriteAnimator heroDashPuff_anim;
  public AudioClip splashClip;
  private PlayerData pd;
  private GameObject heroObject;
  private AudioSource audioSource;
  private Rigidbody2D heroRigidBody;
  private tk2dSpriteAnimator jumpPuffAnimator;
  private float recycleTimer;

  private void OnEnable()
  {
    if (this.pd == null)
      this.pd = GameManager.instance.playerData;
    if ((UnityEngine.Object) this.audioSource == (UnityEngine.Object) null)
      this.audioSource = this.gameObject.GetComponent<AudioSource>();
    IEnumerator enumerator = (IEnumerator) this.transform.GetEnumerator();
    try
    {
      while (enumerator.MoveNext())
        ((Component) enumerator.Current).gameObject.SetActive(false);
    }
    finally
    {
      if (enumerator is IDisposable disposable)
        disposable.Dispose();
    }
    this.recycleTimer = 1f;
    HeroController instance = HeroController.instance;
    if (!((UnityEngine.Object) instance != (UnityEngine.Object) null) || !instance.isHeroInPosition)
      return;
    switch (this.pd.GetInt("environmentType"))
    {
      case 1:
        this.PlayDashPuff();
        this.PlayGrass();
        break;
      case 2:
        this.PlayDashPuff();
        this.PlayBone();
        break;
      case 3:
        this.PlaySpaEffects();
        break;
      case 6:
        break;
      default:
        this.PlayDashPuff();
        this.PlayDust();
        break;
    }
  }

  private void PlayDashPuff()
  {
    this.heroDashPuff.SetActive(true);
    this.heroDashPuff_anim.PlayFromFrame(0);
  }

  private void PlayDust() => this.dashDust.SetActive(true);

  private void PlayGrass() => this.dashGrass.SetActive(true);

  private void PlayBone() => this.dashBone.SetActive(true);

  private void PlaySpaEffects()
  {
    this.waterCut.SetActive(true);
    this.audioSource.PlayOneShot(this.splashClip);
  }

  private void Update()
  {
    if ((double) this.recycleTimer <= 0.0)
      this.gameObject.Recycle();
    else
      this.recycleTimer -= Time.deltaTime;
  }
}
