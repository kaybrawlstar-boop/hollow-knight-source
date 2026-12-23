// Decompiled with JetBrains decompiler
// Type: HealthCocoon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class HealthCocoon : MonoBehaviour
{
  [Header("Behaviour")]
  public GameObject[] slashEffects;
  public GameObject[] spellEffects;
  public Vector3 effectOrigin = new Vector3(0.0f, 0.8f, 0.0f);
  [Space]
  public HealthCocoon.FlingPrefab[] flingPrefabs;
  [Space]
  public GameObject[] enableChildren;
  public GameObject[] disableChildren;
  public Collider2D[] disableColliders;
  [Space]
  public Rigidbody2D cap;
  public float capHitForce = 10f;
  [Space]
  public AudioClip deathSound;
  private bool activated;
  [Header("Animation")]
  public string idleAnimation = "Cocoon Idle";
  public string sweatAnimation = "Cocoon Sweat";
  public AudioClip moveSound;
  public float waitMin = 2f;
  public float waitMax = 6f;
  private Coroutine animRoutine;
  private AudioSource source;
  private tk2dSpriteAnimator animator;

  private void Awake()
  {
    this.source = this.GetComponent<AudioSource>();
    this.animator = this.GetComponent<tk2dSpriteAnimator>();
    PersistentBoolItem component = this.GetComponent<PersistentBoolItem>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.OnGetSaveState += (PersistentBoolItem.BoolRefEvent) ((ref bool value) => value = this.activated);
    component.OnSetSaveState += (PersistentBoolItem.BoolEvent) (value =>
    {
      this.activated = value;
      if (!this.activated)
        return;
      this.SetBroken();
    });
  }

  private void Start()
  {
    this.animRoutine = this.StartCoroutine((IEnumerator) this.Animate());
    foreach (HealthCocoon.FlingPrefab flingPrefab in this.flingPrefabs)
      flingPrefab.SetupPool(this.transform);
  }

  private void PlaySound(AudioClip clip)
  {
    if (!(bool) (UnityEngine.Object) this.source || !(bool) (UnityEngine.Object) clip)
      return;
    this.source.PlayOneShot(clip);
  }

  private IEnumerator Animate()
  {
    while (true)
    {
      do
      {
        yield return (object) new WaitForSeconds(UnityEngine.Random.Range(this.waitMin, this.waitMax));
        this.PlaySound(this.moveSound);
      }
      while (!(bool) (UnityEngine.Object) this.animator);
      tk2dSpriteAnimationClip clipByName = this.animator.GetClipByName(this.sweatAnimation);
      this.animator.Play(clipByName);
      yield return (object) new WaitForSeconds((float) clipByName.frames.Length / clipByName.fps);
      this.animator.Play(this.idleAnimation);
    }
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.activated)
      return;
    bool flag = false;
    if (collision.tag == "Nail Attack")
    {
      flag = true;
      float num = PlayMakerFSM.FindFsmOnGameObject(collision.gameObject, "damages_enemy").FsmVariables.FindFsmFloat("direction").Value;
      float z = 0.0f;
      Vector2 vector2 = new Vector2(1.5f, 1.5f);
      if ((double) num < 45.0)
        z = (float) UnityEngine.Random.Range(340, 380);
      else if ((double) num < 135.0)
        z = (float) UnityEngine.Random.Range(340, 380);
      else if ((double) num < 225.0)
      {
        vector2.x *= -1f;
        z = (float) UnityEngine.Random.Range(70, 110);
      }
      else if ((double) num < 360.0)
        z = (float) UnityEngine.Random.Range(250, 290);
      foreach (GameObject slashEffect in this.slashEffects)
      {
        GameObject gameObject = slashEffect.Spawn(this.transform.position + this.effectOrigin);
        gameObject.transform.eulerAngles = new Vector3(0.0f, 0.0f, z);
        gameObject.transform.localScale = (Vector3) vector2;
      }
    }
    if (collision.tag == "Hero Spell")
    {
      flag = true;
      foreach (GameObject spellEffect in this.spellEffects)
      {
        GameObject gameObject = spellEffect.Spawn(this.transform.position + this.effectOrigin);
        gameObject.transform.position = gameObject.transform.position with
        {
          z = 0.0031f
        };
      }
    }
    if (!flag)
      return;
    this.activated = true;
    foreach (GameObject enableChild in this.enableChildren)
      enableChild.SetActive(true);
    if ((bool) (UnityEngine.Object) this.cap)
    {
      this.cap.gameObject.SetActive(true);
      Vector3 vector3 = this.transform.position - collision.transform.position;
      vector3.Normalize();
      this.cap.AddForce((Vector2) (this.capHitForce * vector3), ForceMode2D.Impulse);
    }
    foreach (HealthCocoon.FlingPrefab flingPrefab in this.flingPrefabs)
      this.FlingObjects(flingPrefab);
    this.PlaySound(this.deathSound);
    this.SetBroken();
    GameManager.instance.AddToCocoonList();
    GameCameras objectOfType = UnityEngine.Object.FindObjectOfType<GameCameras>();
    if (!(bool) (UnityEngine.Object) objectOfType)
      return;
    objectOfType.cameraShakeFSM.SendEvent("EnemyKillShake");
  }

  private void SetBroken()
  {
    this.StopCoroutine(this.animRoutine);
    this.GetComponent<MeshRenderer>().enabled = false;
    foreach (GameObject disableChild in this.disableChildren)
      disableChild.SetActive(false);
    foreach (Behaviour disableCollider in this.disableColliders)
      disableCollider.enabled = false;
  }

  private void FlingObjects(HealthCocoon.FlingPrefab fling)
  {
    if (!(bool) (UnityEngine.Object) fling.prefab)
      return;
    int num1 = UnityEngine.Random.Range(fling.minAmount, fling.maxAmount + 1);
    for (int index = 1; index <= num1; ++index)
    {
      GameObject gameObject = fling.Spawn();
      gameObject.transform.position += new Vector3(fling.originVariation.x * UnityEngine.Random.Range(-1f, 1f), fling.originVariation.y * UnityEngine.Random.Range(-1f, 1f));
      double num2 = (double) UnityEngine.Random.Range(fling.minSpeed, fling.maxSpeed);
      float num3 = UnityEngine.Random.Range(fling.minAngle, fling.maxAngle);
      float num4 = (float) num2 * Mathf.Cos(num3 * ((float) Math.PI / 180f));
      float num5 = (float) num2 * Mathf.Sin(num3 * ((float) Math.PI / 180f));
      Vector2 vector2;
      vector2.x = num4;
      vector2.y = num5;
      Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
      if ((bool) (UnityEngine.Object) component)
        component.velocity = vector2;
    }
  }

  public void SetScuttlerAmount(int amount)
  {
    foreach (HealthCocoon.FlingPrefab flingPrefab in this.flingPrefabs)
    {
      if (flingPrefab.prefab.name == "Health Scuttler")
      {
        flingPrefab.minAmount = flingPrefab.maxAmount = amount;
        flingPrefab.SetupPool(this.transform);
        break;
      }
    }
  }

  [Serializable]
  public class FlingPrefab
  {
    public GameObject prefab;
    private List<GameObject> pool = new List<GameObject>();
    public int minAmount;
    public int maxAmount;
    public Vector2 originVariation = new Vector2(0.5f, 0.5f);
    public float minSpeed;
    public float maxSpeed;
    public float minAngle;
    public float maxAngle;

    public void SetupPool(Transform parent)
    {
      if (!(bool) (UnityEngine.Object) this.prefab)
        return;
      this.pool.Capacity = this.maxAmount;
      for (int count = this.pool.Count; count < this.maxAmount; ++count)
      {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.prefab, parent);
        gameObject.transform.localPosition = Vector3.zero;
        gameObject.SetActive(false);
        this.pool.Add(gameObject);
      }
    }

    public GameObject Spawn()
    {
      foreach (GameObject gameObject in this.pool)
      {
        if (!gameObject.activeSelf)
        {
          gameObject.SetActive(true);
          return gameObject;
        }
      }
      return (GameObject) null;
    }
  }
}
