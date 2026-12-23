// Decompiled with JetBrains decompiler
// Type: FadeGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using TMPro;
using UnityEngine;

#nullable disable
public class FadeGroup : MonoBehaviour
{
  public SpriteRenderer[] spriteRenderers;
  public TextMeshPro[] texts;
  public InvAnimateUpAndDown[] animators;
  public float fadeInTime = 0.2f;
  public float fadeOutTime = 0.2f;
  public float fadeOutTimeFast = 0.2f;
  public float fullAlpha = 1f;
  public float downAlpha;
  public bool activateTexts;
  private int state;
  private float timer;
  private Color currentColour;
  private Color fadeOutColour = new Color(1f, 1f, 1f, 0.0f);
  private Color fadeInColour = new Color(1f, 1f, 1f, 1f);
  private float currentAlpha;
  public bool disableRenderersOnEnable;

  private void OnEnable()
  {
    if (!this.disableRenderersOnEnable)
      return;
    this.DisableRenderers();
  }

  private void Update()
  {
    if (this.state == 0)
      return;
    float t = 0.0f;
    if (this.state == 1)
    {
      this.timer += Time.deltaTime;
      if ((double) this.timer > (double) this.fadeInTime)
      {
        this.timer = this.fadeInTime;
        this.state = 0;
        for (int index = 0; index < this.spriteRenderers.Length; ++index)
        {
          if ((Object) this.spriteRenderers[index] != (Object) null)
          {
            Color color = this.spriteRenderers[index].color with
            {
              a = this.fullAlpha
            };
            this.spriteRenderers[index].color = color;
          }
        }
        for (int index = 0; index < this.texts.Length; ++index)
        {
          if ((Object) this.texts[index] != (Object) null)
          {
            Color color = this.texts[index].color with
            {
              a = this.fullAlpha
            };
            this.texts[index].color = color;
          }
        }
      }
      t = this.timer / this.fadeInTime;
    }
    else if (this.state == 2)
    {
      this.timer -= Time.deltaTime;
      if ((double) this.timer < 0.0)
      {
        this.timer = 0.0f;
        this.state = 0;
        if ((double) this.downAlpha > 0.0)
        {
          for (int index = 0; index < this.spriteRenderers.Length; ++index)
          {
            if ((Object) this.spriteRenderers[index] != (Object) null)
            {
              Color color = this.spriteRenderers[index].color with
              {
                a = this.downAlpha
              };
              this.spriteRenderers[index].color = color;
            }
          }
          for (int index = 0; index < this.texts.Length; ++index)
          {
            if ((Object) this.texts[index] != (Object) null)
            {
              Color color = this.texts[index].color with
              {
                a = this.downAlpha
              };
              this.texts[index].color = color;
            }
          }
        }
        else
          this.DisableRenderers();
      }
      t = this.timer / this.fadeOutTime;
    }
    if (this.state == 0)
      return;
    this.currentAlpha = Mathf.Lerp(this.downAlpha, this.fullAlpha, t);
    for (int index = 0; index < this.spriteRenderers.Length; ++index)
    {
      if ((Object) this.spriteRenderers[index] != (Object) null)
      {
        Color color = this.spriteRenderers[index].color with
        {
          a = this.currentAlpha
        };
        this.spriteRenderers[index].color = color;
      }
    }
    for (int index = 0; index < this.texts.Length; ++index)
    {
      if ((Object) this.texts[index] != (Object) null)
      {
        Color color = this.texts[index].color with
        {
          a = this.currentAlpha
        };
        this.texts[index].color = color;
      }
    }
  }

  public void FadeUp()
  {
    this.timer = 0.0f;
    this.state = 1;
    for (int index = 0; index < this.spriteRenderers.Length; ++index)
    {
      if ((Object) this.spriteRenderers[index] != (Object) null)
      {
        Color color = this.spriteRenderers[index].color with
        {
          a = 0.0f
        };
        this.spriteRenderers[index].color = color;
        this.spriteRenderers[index].enabled = true;
      }
    }
    for (int index = 0; index < this.texts.Length; ++index)
    {
      if ((Object) this.texts[index] != (Object) null)
      {
        Color color = this.texts[index].color with
        {
          a = 0.0f
        };
        this.texts[index].color = color;
        this.texts[index].gameObject.GetComponent<MeshRenderer>().SetActiveWithChildren(true);
      }
    }
    for (int index = 0; index < this.animators.Length; ++index)
    {
      if ((Object) this.animators[index] != (Object) null)
        this.animators[index].AnimateUp();
    }
  }

  public void FadeDown()
  {
    this.timer = this.fadeOutTime;
    this.state = 2;
    for (int index = 0; index < this.animators.Length; ++index)
    {
      if ((Object) this.animators[index] != (Object) null)
        this.animators[index].AnimateDown();
    }
  }

  public void FadeDownFast()
  {
    this.timer = this.fadeOutTimeFast;
    this.state = 2;
    for (int index = 0; index < this.animators.Length; ++index)
    {
      if ((Object) this.animators[index] != (Object) null)
        this.animators[index].AnimateDown();
    }
  }

  private void DisableRenderers()
  {
    for (int index = 0; index < this.spriteRenderers.Length; ++index)
    {
      if ((Object) this.spriteRenderers[index] != (Object) null)
        this.spriteRenderers[index].enabled = false;
    }
    for (int index = 0; index < this.texts.Length; ++index)
    {
      if ((Object) this.texts[index] != (Object) null)
      {
        Color color = this.texts[index].color with
        {
          a = 0.0f
        };
        this.texts[index].color = color;
        this.texts[index].gameObject.GetComponent<MeshRenderer>().SetActiveWithChildren(false);
      }
    }
  }
}
