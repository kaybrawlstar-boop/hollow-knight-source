// Decompiled with JetBrains decompiler
// Type: BreakablePoleSimple
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
public class BreakablePoleSimple : MonoBehaviour
{
  public GameObject bottom;
  public GameObject top;
  public float speed = 17f;
  public float angleMin = 40f;
  public float angleMax = 60f;
  [Space]
  public GameObject slashEffectPrefab;
  public float slashAngleMin = 340f;
  public float slashAngleMax = 380f;
  [Space]
  public float audioPitchMin = 0.85f;
  public float audioPitchMax = 1.15f;
  private bool activated;
  private AudioSource source;

  private void Awake() => this.source = this.GetComponent<AudioSource>();

  private void Start()
  {
    if ((double) Mathf.Abs(this.transform.position.z - 0.004f) <= 1.0)
      return;
    if ((bool) (UnityEngine.Object) this.source)
      this.source.enabled = false;
    Collider2D component = this.GetComponent<Collider2D>();
    if ((bool) (UnityEngine.Object) component)
      component.enabled = false;
    this.enabled = false;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.activated)
      return;
    bool flag = false;
    float newXScale = 1f;
    if (collision.tag == "Nail Attack")
    {
      float num = PlayMakerFSM.FindFsmOnGameObject(collision.gameObject, "damages_enemy").FsmVariables.FindFsmFloat("direction").Value;
      if ((double) num < 45.0)
      {
        flag = true;
        newXScale = 1f;
      }
      else if ((double) num < 135.0)
        flag = false;
      else if ((double) num < 225.0)
      {
        flag = true;
        newXScale = -1f;
      }
      else if ((double) num < 360.0)
        flag = false;
    }
    else if (collision.tag == "Hero Spell")
      flag = true;
    if (!flag)
      return;
    SpriteRenderer component1 = this.GetComponent<SpriteRenderer>();
    if ((bool) (UnityEngine.Object) component1)
      component1.enabled = false;
    if ((bool) (UnityEngine.Object) this.bottom)
      this.bottom.SetActive(true);
    if ((bool) (UnityEngine.Object) this.top)
    {
      this.top.SetActive(true);
      float num = UnityEngine.Random.Range(this.angleMin, this.angleMax);
      Vector2 vector2;
      vector2.x = this.speed * Mathf.Cos(num * ((float) Math.PI / 180f)) * newXScale;
      vector2.y = this.speed * Mathf.Sin(num * ((float) Math.PI / 180f));
      Rigidbody2D component2 = this.top.GetComponent<Rigidbody2D>();
      if ((bool) (UnityEngine.Object) component2)
        component2.velocity = vector2;
    }
    if ((bool) (UnityEngine.Object) this.slashEffectPrefab)
    {
      GameObject gameObject = this.slashEffectPrefab.Spawn(this.transform.position);
      gameObject.transform.SetScaleX(newXScale);
      gameObject.transform.SetRotationZ(UnityEngine.Random.Range(this.slashAngleMin, this.slashAngleMax));
    }
    if ((bool) (UnityEngine.Object) this.source)
    {
      this.source.pitch = UnityEngine.Random.Range(this.audioPitchMin, this.audioPitchMax);
      this.source.Play();
    }
    this.activated = true;
  }
}
