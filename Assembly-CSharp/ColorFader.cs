// Decompiled with JetBrains decompiler
// Type: ColorFader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using TMPro;
using UnityEngine;

#nullable disable
public class ColorFader : MonoBehaviour
{
  public Color downColour = new Color(1f, 1f, 1f, 0.0f);
  public float downTime = 0.5f;
  public Color upColour = new Color(1f, 1f, 1f, 1f);
  public float upDelay;
  public float upTime = 0.4f;
  private Color initialColour;
  public bool useInitialColour = true;
  private SpriteRenderer spriteRenderer;
  private TextMeshPro textRenderer;
  private tk2dSprite tk2dSprite;
  private bool setup;
  private Coroutine fadeRoutine;

  public event ColorFader.FadeEndEvent OnFadeEnd;

  private void Reset()
  {
    foreach (PlayMakerFSM component in this.GetComponents<PlayMakerFSM>())
    {
      if (((bool) (Object) component.FsmTemplate ? component.FsmTemplate.name : component.FsmName) == "color_fader")
      {
        this.downColour = component.FsmVariables.GetFsmColor("Down Colour").Value;
        this.downTime = component.FsmVariables.GetFsmFloat("Down Time").Value;
        this.upColour = component.FsmVariables.GetFsmColor("Up Colour").Value;
        this.upDelay = component.FsmVariables.GetFsmFloat("Up Delay").Value;
        this.upTime = component.FsmVariables.GetFsmFloat("Up Time").Value;
        break;
      }
    }
  }

  private void Start() => this.Setup();

  private void Setup()
  {
    if (this.setup)
      return;
    this.setup = true;
    if (!(bool) (Object) this.spriteRenderer)
      this.spriteRenderer = this.GetComponent<SpriteRenderer>();
    if ((bool) (Object) this.spriteRenderer)
    {
      this.initialColour = this.useInitialColour ? this.spriteRenderer.color : Color.white;
      this.spriteRenderer.color = this.downColour * this.initialColour;
    }
    else
    {
      if (!(bool) (Object) this.textRenderer)
        this.textRenderer = this.GetComponent<TextMeshPro>();
      if ((bool) (Object) this.textRenderer)
      {
        this.initialColour = this.useInitialColour ? this.textRenderer.color : Color.white;
        this.textRenderer.color = this.downColour * this.initialColour;
      }
      else
      {
        if (!(bool) (Object) this.tk2dSprite)
          this.tk2dSprite = this.GetComponent<tk2dSprite>();
        if (!(bool) (Object) this.tk2dSprite)
          return;
        this.initialColour = this.useInitialColour ? this.tk2dSprite.color : Color.white;
        this.tk2dSprite.color = this.downColour * this.initialColour;
      }
    }
  }

  public void Fade(bool up)
  {
    this.Setup();
    if (this.fadeRoutine != null)
      this.StopCoroutine(this.fadeRoutine);
    if (up)
      this.fadeRoutine = this.StartCoroutine((IEnumerator) this.Fade(this.upColour, this.upTime, this.upDelay));
    else
      this.fadeRoutine = this.StartCoroutine((IEnumerator) this.Fade(this.downColour, this.downTime, 0.0f));
  }

  private IEnumerator Fade(Color to, float time, float delay)
  {
    if (!(bool) (Object) this.spriteRenderer)
      this.spriteRenderer = this.GetComponent<SpriteRenderer>();
    Color from = (bool) (Object) this.spriteRenderer ? this.spriteRenderer.color : ((bool) (Object) this.textRenderer ? this.textRenderer.color : ((bool) (Object) this.tk2dSprite ? this.tk2dSprite.color : Color.white));
    if ((double) delay > 0.0)
      yield return (object) new WaitForSeconds(this.upDelay);
    for (float elapsed = 0.0f; (double) elapsed < (double) time; elapsed += Time.deltaTime)
    {
      Color color = Color.Lerp(from, to, elapsed / time) * this.initialColour;
      if ((bool) (Object) this.spriteRenderer)
        this.spriteRenderer.color = color;
      else if ((bool) (Object) this.textRenderer)
        this.textRenderer.color = color;
      else if ((bool) (Object) this.tk2dSprite)
        this.tk2dSprite.color = color;
      yield return (object) null;
    }
    if ((bool) (Object) this.spriteRenderer)
      this.spriteRenderer.color = to * this.initialColour;
    else if ((bool) (Object) this.textRenderer)
      this.textRenderer.color = to * this.initialColour;
    else if ((bool) (Object) this.tk2dSprite)
      this.tk2dSprite.color = to * this.initialColour;
    if (this.OnFadeEnd != null)
      this.OnFadeEnd(to == this.upColour);
  }

  public delegate void FadeEndEvent(bool up);
}
