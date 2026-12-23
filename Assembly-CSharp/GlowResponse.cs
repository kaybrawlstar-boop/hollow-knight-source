// Decompiled with JetBrains decompiler
// Type: GlowResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class GlowResponse : MonoBehaviour
{
  [HideInInspector]
  [SerializeField]
  private SpriteRenderer fadeSprite;
  public List<SpriteRenderer> FadeSprites = new List<SpriteRenderer>();
  public float fadeTime = 0.5f;
  public ParticleSystem particles;
  public Light light;
  private float lightStart;
  public AudioSource audioPlayerPrefab;
  public AudioEventRandom soundEffect;
  private Dictionary<SpriteRenderer, Coroutine> fadeRoutines = new Dictionary<SpriteRenderer, Coroutine>();

  private void OnValidate() => this.HandleUpgrade();

  private void Awake() => this.HandleUpgrade();

  private void HandleUpgrade()
  {
    if (!(bool) (Object) this.fadeSprite)
      return;
    this.FadeSprites.Add(this.fadeSprite);
    this.fadeSprite = (SpriteRenderer) null;
  }

  private void Start()
  {
    foreach (SpriteRenderer fadeSprite in this.FadeSprites)
    {
      if ((bool) (Object) fadeSprite)
      {
        Color color = fadeSprite.color with { a = 0.0f };
        fadeSprite.color = color;
      }
    }
    if (!(bool) (Object) this.light)
      return;
    this.lightStart = this.light.intensity;
    this.light.intensity = 0.0f;
    this.light.enabled = false;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if ((bool) (Object) this.particles)
      this.particles.Play();
    this.soundEffect.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position with
    {
      z = 0.0f
    });
    this.FadeTo(1f);
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if ((bool) (Object) this.particles)
      this.particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    this.FadeTo(0.0f);
  }

  private void FadeTo(float alpha)
  {
    foreach (SpriteRenderer fadeSprite in this.FadeSprites)
    {
      if (this.fadeRoutines.ContainsKey(fadeSprite) && this.fadeRoutines[fadeSprite] != null)
        this.StopCoroutine(this.fadeRoutines[fadeSprite]);
      if (this.gameObject.activeInHierarchy)
        this.fadeRoutines[fadeSprite] = this.StartCoroutine((IEnumerator) this.Fade(alpha, fadeSprite));
    }
  }

  private IEnumerator Fade(float toAlpha, SpriteRenderer sprite)
  {
    float elapsed = 0.0f;
    Color initialColor = (bool) (Object) sprite ? sprite.color : Color.white;
    Color currentColor = initialColor;
    bool fadeUp = (double) toAlpha > 0.10000000149011612;
    float startIntensity = (bool) (Object) this.light ? this.light.intensity : 0.0f;
    float toIntensity = fadeUp ? this.lightStart : 0.0f;
    if ((bool) (Object) this.light & fadeUp)
      this.light.enabled = true;
    for (; (double) elapsed < (double) this.fadeTime; elapsed += Time.deltaTime)
    {
      if ((bool) (Object) sprite)
      {
        currentColor.a = Mathf.Lerp(initialColor.a, toAlpha, elapsed / this.fadeTime);
        sprite.color = currentColor;
      }
      if ((bool) (Object) this.light)
        this.light.intensity = Mathf.Lerp(startIntensity, toIntensity, elapsed / this.fadeTime);
      yield return (object) null;
    }
    if ((bool) (Object) sprite)
    {
      currentColor.a = toAlpha;
      sprite.color = currentColor;
    }
    if ((bool) (Object) this.light && !fadeUp)
      this.light.enabled = false;
  }

  public void FadeEnd()
  {
    this.FadeTo(0.0f);
    if ((bool) (Object) this.particles)
      this.particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    CircleCollider2D component = this.GetComponent<CircleCollider2D>();
    if (!((Object) component != (Object) null))
      return;
    component.enabled = false;
  }
}
