// Decompiled with JetBrains decompiler
// Type: SpriteFadeMaterial
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections;
using UnityEngine;

#nullable disable
public class SpriteFadeMaterial : MonoBehaviour
{
  public Material initialMaterial;
  public float fadeBackDuration = 1f;
  private SpriteRenderer[] sprites;
  private Coroutine fadeRoutine;
  private Action onFadeEnd;

  private void Awake() => this.sprites = this.GetComponentsInChildren<SpriteRenderer>();

  private void Start()
  {
    foreach (Renderer sprite in this.sprites)
      sprite.sharedMaterial = this.initialMaterial;
  }

  public void FadeBack()
  {
    if (this.fadeRoutine != null)
      this.StopCoroutine(this.fadeRoutine);
    if (this.onFadeEnd != null)
    {
      this.onFadeEnd();
      this.onFadeEnd = (Action) null;
    }
    this.fadeRoutine = this.StartCoroutine((IEnumerator) this.FadeBackRoutine());
  }

  private IEnumerator FadeBackRoutine()
  {
    SpriteRenderer[] newSprites = new SpriteRenderer[this.sprites.Length];
    for (int index = 0; index < newSprites.Length; ++index)
    {
      newSprites[index] = UnityEngine.Object.Instantiate<SpriteRenderer>(this.sprites[index], this.sprites[index].transform.parent);
      newSprites[index].transform.Translate(new Vector3(0.0f, 0.0f, -1f / 1000f), Space.World);
      newSprites[index].gameObject.name = this.sprites[index].gameObject.name;
      newSprites[index].sharedMaterial = this.initialMaterial;
      newSprites[index].color = Color.clear;
    }
    this.onFadeEnd = (Action) (() =>
    {
      foreach (SpriteRenderer spriteRenderer in newSprites)
        spriteRenderer.color = Color.white;
      for (int index = 0; index < this.sprites.Length; ++index)
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this.sprites[index].gameObject);
      Animator component = this.GetComponent<Animator>();
      if ((bool) (UnityEngine.Object) component)
        component.Rebind();
      this.sprites = newSprites;
    });
    for (float elapsed = 0.0f; (double) elapsed <= (double) this.fadeBackDuration; elapsed += Time.deltaTime)
    {
      foreach (SpriteRenderer spriteRenderer in newSprites)
        spriteRenderer.color = Color.Lerp(Color.clear, Color.white, elapsed / this.fadeBackDuration);
      yield return (object) null;
    }
    if (this.onFadeEnd != null)
    {
      this.onFadeEnd();
      this.onFadeEnd = (Action) null;
    }
    this.fadeRoutine = (Coroutine) null;
  }
}
