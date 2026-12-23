// Decompiled with JetBrains decompiler
// Type: JumpEffects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class JumpEffects : MonoBehaviour
{
  public GameObject dustEffects;
  public GameObject grassEffects;
  public GameObject boneEffects;
  public GameObject splash;
  public GameObject jumpPuff;
  public GameObject dustTrail;
  public GameObject spatterWhitePrefab;
  private PlayerData pd;
  private GameObject heroObject;
  private Rigidbody2D heroRigidBody;
  private tk2dSpriteAnimator jumpPuffAnimator;
  private float recycleTimer;
  private float fallTimer;
  private float dripTimer;
  private float dripEndTimer;
  private bool dripping;
  private bool checkForFall;
  private bool trailAttached;

  private void OnEnable()
  {
    if (this.pd == null)
      this.pd = GameManager.instance.playerData;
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
    this.fallTimer = 0.1f;
    this.recycleTimer = 1f;
    this.dripTimer = 0.0f;
    this.dripEndTimer = 0.0f;
    this.dripping = false;
    this.checkForFall = false;
    this.trailAttached = false;
    switch (this.pd.GetInt("environmentType"))
    {
      case 1:
        this.grassEffects.SetActive(true);
        this.checkForFall = true;
        this.GetHero();
        this.PlayJumpPuff();
        this.PlayTrail();
        break;
      case 2:
        this.boneEffects.SetActive(true);
        this.checkForFall = true;
        this.GetHero();
        this.PlayJumpPuff();
        this.PlayTrail();
        break;
      case 3:
        this.GetHero();
        this.SplashOut();
        break;
      case 6:
        this.splash.SetActive(true);
        if (UnityEngine.Random.Range(1, 100) <= 50)
          break;
        this.splash.transform.localScale = new Vector3(-this.splash.transform.localScale.x, this.splash.transform.localScale.y, this.splash.transform.localScale.z);
        break;
      default:
        this.dustEffects.SetActive(true);
        this.checkForFall = true;
        this.GetHero();
        this.PlayJumpPuff();
        this.PlayTrail();
        break;
    }
  }

  private void Update()
  {
    if (this.checkForFall)
    {
      if ((double) this.fallTimer >= 0.0)
        this.fallTimer -= Time.deltaTime;
      else
        this.CheckForFall();
    }
    if ((double) this.recycleTimer <= 0.0)
      this.gameObject.Recycle();
    else
      this.recycleTimer -= Time.deltaTime;
    if (this.trailAttached)
    {
      Vector3 position = this.heroObject.transform.position;
      this.dustTrail.transform.position = new Vector3(position.x, position.y - 1.5f, position.z + 1f / 1000f);
    }
    if (!this.dripping)
      return;
    if ((double) this.dripTimer <= 0.0)
    {
      this.spatterWhitePrefab.Spawn(new Vector3(this.heroObject.transform.position.x + UnityEngine.Random.Range(-0.25f, 0.25f), this.heroObject.transform.position.y + UnityEngine.Random.Range(-0.5f, 0.5f), this.heroObject.transform.position.z));
      this.dripTimer += 0.025f;
    }
    else
      this.dripTimer -= Time.deltaTime;
    if ((double) this.dripEndTimer <= 0.0)
      this.dripping = false;
    else
      this.dripEndTimer -= Time.deltaTime;
  }

  private void GetHero()
  {
    this.heroObject = HeroController.instance.gameObject;
    this.heroRigidBody = this.heroObject.GetComponent<Rigidbody2D>();
  }

  private void CheckForFall()
  {
    if ((double) this.heroRigidBody.velocity.y > 0.0)
      return;
    this.jumpPuff.SetActive(false);
    this.dustTrail.GetComponent<ParticleSystem>().Stop();
    this.checkForFall = false;
  }

  private void PlayTrail()
  {
    this.dustTrail.SetActive(true);
    this.trailAttached = true;
  }

  private void PlayJumpPuff()
  {
    this.jumpPuff.transform.localEulerAngles = new Vector3(0.0f, 0.0f, (float) ((double) this.heroRigidBody.velocity.x * -3.0 + 2.5999999046325684));
    this.jumpPuff.SetActive(true);
    if ((UnityEngine.Object) this.jumpPuffAnimator == (UnityEngine.Object) null)
      this.jumpPuffAnimator = this.jumpPuff.GetComponent<tk2dSpriteAnimator>();
    this.jumpPuffAnimator.PlayFromFrame(0);
  }

  private void SplashOut()
  {
    this.dripEndTimer = 0.4f;
    this.dripping = true;
    Vector3 position1 = this.heroObject.transform.position;
    for (int index = 1; index <= 11; ++index)
    {
      GameObject gameObject = this.spatterWhitePrefab.Spawn(position1);
      Vector3 position2 = gameObject.transform.position;
      Vector3 position3 = gameObject.transform.position;
      Vector3 position4 = gameObject.transform.position;
      double num1 = (double) UnityEngine.Random.Range(5f, 12f);
      float num2 = UnityEngine.Random.Range(80f, 110f);
      float num3 = (float) num1 * Mathf.Cos(num2 * ((float) Math.PI / 180f));
      float num4 = (float) num1 * Mathf.Sin(num2 * ((float) Math.PI / 180f));
      Vector2 vector2;
      vector2.x = num3;
      vector2.y = num4;
      gameObject.GetComponent<Rigidbody2D>().velocity = vector2;
    }
  }
}
