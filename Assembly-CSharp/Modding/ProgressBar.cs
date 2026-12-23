// Decompiled with JetBrains decompiler
// Type: Modding.ProgressBar
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Modding;

internal class ProgressBar : MonoBehaviour
{
  private const int CanvasResolutionWidth = 1920;
  private const int CanvasResolutionHeight = 1080;
  private const int LoadingBarBackgroundWidth = 1000;
  private const int LoadingBarBackgroundHeight = 100;
  private const int LoadingBarMargin = 12;
  private const int LoadingBarWidth = 976;
  private const int LoadingBarHeight = 76;
  private GameObject _blanker;
  private GameObject _loadingBarBackground;
  private GameObject _loadingBar;
  private RectTransform _loadingBarRect;
  private float _commandedProgress;
  private float _shownProgress;

  /// <summary>
  ///     Updates the progress of the loading bar to the given progress.
  /// </summary>
  /// <param name="value">The progress that should be displayed. 0.0f-1.0f</param>
  public float Progress
  {
    get => this._commandedProgress;
    set => this._commandedProgress = value;
  }

  public void Start()
  {
    this.CreateBlanker();
    this.CreateLoadingBarBackground();
    this.CreateLoadingBar();
  }

  private static float ExpDecay(float a, float b, float decay)
  {
    return b + (a - b) * Mathf.Exp(-decay * Time.deltaTime);
  }

  public void Update()
  {
    this._shownProgress = ProgressBar.ExpDecay(this._shownProgress, this._commandedProgress, 16f);
  }

  public void LateUpdate()
  {
    this._loadingBarRect.sizeDelta = new Vector2(this._shownProgress * 976f, this._loadingBarRect.sizeDelta.y);
  }

  /// <summary>
  ///     Creates the canvas used to show the loading progress.
  ///     It is centered on the screen.
  /// </summary>
  private void CreateBlanker()
  {
    this._blanker = CanvasUtil.CreateCanvas(RenderMode.ScreenSpaceOverlay, new Vector2(1920f, 1080f));
    Object.DontDestroyOnLoad((Object) this._blanker);
    CanvasUtil.CreateImagePanel(this._blanker, CanvasUtil.NullSprite(new byte[4]
    {
      (byte) 0,
      (byte) 0,
      (byte) 0,
      byte.MaxValue
    }), new CanvasUtil.RectData(Vector2.zero, Vector2.zero, Vector2.zero, Vector2.one)).GetComponent<Image>().preserveAspect = false;
  }

  /// <summary>
  ///     Creates the background of the loading bar.
  ///     It is centered in the canvas.
  /// </summary>
  private void CreateLoadingBarBackground()
  {
    this._loadingBarBackground = CanvasUtil.CreateImagePanel(this._blanker, CanvasUtil.NullSprite(new byte[4]
    {
      byte.MaxValue,
      byte.MaxValue,
      byte.MaxValue,
      byte.MaxValue
    }), new CanvasUtil.RectData(new Vector2(1000f, 100f), Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f)));
    this._loadingBarBackground.GetComponent<Image>().preserveAspect = false;
  }

  /// <summary>
  ///     Creates the loading bar with an initial width of 0.
  ///     It is centered in the canvas.
  /// </summary>
  private void CreateLoadingBar()
  {
    this._loadingBar = CanvasUtil.CreateImagePanel(this._blanker, CanvasUtil.NullSprite(new byte[4]
    {
      (byte) 153,
      (byte) 153,
      (byte) 153,
      byte.MaxValue
    }), new CanvasUtil.RectData(new Vector2(0.0f, 76f), Vector2.zero, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f)));
    this._loadingBar.GetComponent<Image>().preserveAspect = false;
    this._loadingBarRect = this._loadingBar.GetComponent<RectTransform>();
  }

  private void OnDestroy()
  {
    Object.Destroy((Object) this._loadingBar);
    Object.Destroy((Object) this._loadingBarBackground);
    Object.Destroy((Object) this._blanker);
  }
}
