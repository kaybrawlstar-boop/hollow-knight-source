// Decompiled with JetBrains decompiler
// Type: SoftLandEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class SoftLandEffect : MonoBehaviour
{
  public GameObject dustEffects;
  public GameObject grassEffects;
  public GameObject boneEffects;
  public GameObject splash;
  public AudioClip softLandClip;
  public AudioClip wetLandClip;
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
        this.grassEffects.SetActive(true);
        this.audioSource.PlayOneShot(this.softLandClip);
        break;
      case 2:
        this.boneEffects.SetActive(true);
        this.audioSource.PlayOneShot(this.softLandClip);
        break;
      case 3:
        this.audioSource.PlayOneShot(this.wetLandClip);
        break;
      case 5:
        break;
      case 6:
        this.audioSource.PlayOneShot(this.wetLandClip);
        this.splash.SetActive(true);
        if (UnityEngine.Random.Range(1, 100) <= 50)
          break;
        this.splash.transform.localScale = new Vector3(-this.splash.transform.localScale.x, this.splash.transform.localScale.y, this.splash.transform.localScale.z);
        break;
      default:
        this.dustEffects.SetActive(true);
        this.audioSource.PlayOneShot(this.softLandClip);
        break;
    }
  }

  private void Update()
  {
    if ((double) this.recycleTimer <= 0.0)
      this.gameObject.Recycle();
    else
      this.recycleTimer -= Time.deltaTime;
  }
}
