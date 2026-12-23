// Decompiled with JetBrains decompiler
// Type: BasicSpriteAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (SpriteRenderer))]
public class BasicSpriteAnimator : MonoBehaviour
{
  public float fps = 30f;
  [Space]
  public Sprite[] frames;
  public bool startRandom = true;
  public bool looping = true;
  private SpriteRenderer rend;
  private Coroutine animRoutine;

  public float Length => (float) this.frames.Length / this.fps;

  private void Awake() => this.rend = this.GetComponent<SpriteRenderer>();

  private void OnEnable()
  {
    if (this.frames.Length <= 1)
      return;
    this.animRoutine = this.StartCoroutine((IEnumerator) this.Animate());
  }

  private void OnDisable()
  {
    if (this.animRoutine == null)
      return;
    this.StopCoroutine(this.animRoutine);
  }

  private IEnumerator Animate()
  {
    int index = 0;
    if (this.startRandom)
      index = Random.Range(0, this.frames.Length);
    while (true)
    {
      do
      {
        if (this.rend.enabled)
          this.rend.sprite = this.frames[index];
        yield return (object) new WaitForSeconds(1f / this.fps);
        ++index;
      }
      while (index < this.frames.Length);
      if (this.looping)
        index = 0;
      else
        break;
    }
  }
}
