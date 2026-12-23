// Decompiled with JetBrains decompiler
// Type: CameraFade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class CameraFade : MonoBehaviour
{
  private GUIStyle backgroundStyle = new GUIStyle();
  private Texture2D fadeTexture;
  private Color currentScreenOverlayColor = new Color(0.0f, 0.0f, 0.0f, 0.0f);
  private Color targetScreenOverlayColor = new Color(0.0f, 0.0f, 0.0f, 1f);
  private Color deltaColor = new Color(0.0f, 0.0f, 0.0f, 0.0f);
  private int fadeGUIDepth = -1000;
  [Header("Fade On Scene Start")]
  [Space(6f)]
  [Tooltip("Type of fade to do on Start.")]
  public CameraFade.FadeTypes fadeOnStart;
  [Tooltip("The time in seconds to wait after Start before performing the delay.")]
  public float startDelay;
  [Tooltip("Time to perform fade in seconds on Start.")]
  public float fadeTime;

  private void Awake()
  {
    this.fadeTexture = new Texture2D(1, 1);
    this.backgroundStyle.normal.background = this.fadeTexture;
  }

  private IEnumerator Start()
  {
    if (this.fadeOnStart == CameraFade.FadeTypes.BLACK_TO_CLEAR)
      this.SetScreenOverlayColor(new Color(0.0f, 0.0f, 0.0f, 1f));
    else if (this.fadeOnStart == CameraFade.FadeTypes.CLEAR_TO_BLACK)
      this.SetScreenOverlayColor(new Color(0.0f, 0.0f, 0.0f, 0.0f));
    if ((double) this.startDelay > 0.0)
      yield return (object) new WaitForSeconds(this.startDelay);
    else
      yield return (object) new WaitForEndOfFrame();
    if (this.fadeOnStart == CameraFade.FadeTypes.BLACK_TO_CLEAR)
      this.FadeToTransparent(this.fadeTime);
    else if (this.fadeOnStart == CameraFade.FadeTypes.CLEAR_TO_BLACK)
      this.FadeToBlack(this.fadeTime);
  }

  private void OnGUI()
  {
    if (this.currentScreenOverlayColor != this.targetScreenOverlayColor)
    {
      if ((double) Mathf.Abs(this.currentScreenOverlayColor.a - this.targetScreenOverlayColor.a) < (double) Mathf.Abs(this.deltaColor.a) * (double) Time.deltaTime)
      {
        this.currentScreenOverlayColor = this.targetScreenOverlayColor;
        this.SetScreenOverlayColor(this.currentScreenOverlayColor);
        this.deltaColor = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      }
      else
        this.SetScreenOverlayColor(this.currentScreenOverlayColor + this.deltaColor * Time.deltaTime);
    }
    if ((double) this.currentScreenOverlayColor.a <= 0.0)
      return;
    GUI.depth = this.fadeGUIDepth;
    GUI.Label(new Rect(-10f, -10f, (float) (Screen.width + 10), (float) (Screen.height + 10)), (Texture) this.fadeTexture, this.backgroundStyle);
  }

  public void SetScreenOverlayColor(Color newScreenOverlayColor)
  {
    this.currentScreenOverlayColor = newScreenOverlayColor;
    this.fadeTexture.SetPixel(0, 0, this.currentScreenOverlayColor);
    this.fadeTexture.Apply();
  }

  public void StartFade(Color newScreenOverlayColor, float fadeDuration)
  {
    if ((double) fadeDuration <= 0.0)
    {
      this.SetScreenOverlayColor(newScreenOverlayColor);
    }
    else
    {
      this.targetScreenOverlayColor = newScreenOverlayColor;
      this.deltaColor = (this.targetScreenOverlayColor - this.currentScreenOverlayColor) / (fadeDuration * 2f);
    }
  }

  public void FadeToBlack(float duration)
  {
    this.SetScreenOverlayColor(new Color(0.0f, 0.0f, 0.0f, 0.0f));
    this.StartFade(new Color(0.0f, 0.0f, 0.0f, 1f), duration);
  }

  public void FadeToTransparent(float duration)
  {
    this.SetScreenOverlayColor(new Color(0.0f, 0.0f, 0.0f, 1f));
    this.StartFade(new Color(0.0f, 0.0f, 0.0f, 0.0f), duration);
  }

  public enum FadeTypes
  {
    NONE,
    BLACK_TO_CLEAR,
    CLEAR_TO_BLACK,
  }
}
