// Decompiled with JetBrains decompiler
// Type: CinematicPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

#nullable disable
[RequireComponent(typeof (AudioSource))]
[RequireComponent(typeof (MeshRenderer))]
public class CinematicPlayer : MonoBehaviour
{
  [SerializeField]
  private CinematicVideoReference videoClip;
  private CinematicVideoPlayer cinematicVideoPlayer;
  [SerializeField]
  private AudioSource additionalAudio;
  [SerializeField]
  private bool additionalAudioContinuesPastVideo;
  [SerializeField]
  private MeshRenderer selfBlanker;
  [Header("Cinematic Settings")]
  [Tooltip("Determines what will trigger the video playing.")]
  public CinematicPlayer.MovieTrigger playTrigger;
  [Tooltip("The speed of the fade in, comes in different flavours.")]
  public CinematicPlayer.FadeInSpeed fadeInSpeed;
  [Tooltip("The amount of time to wait before fading in the camera. Camera will stay black and the video will play.")]
  [Range(0.0f, 10f)]
  public float delayBeforeFadeIn;
  [Tooltip("Allows the player to skip the video.")]
  public SkipPromptMode skipMode;
  [Tooltip("Prevents the skip action from taking place until the lock is released. Useful for animators delaying skip feature.")]
  public bool startSkipLocked;
  [Tooltip("The speed of the fade in, comes in different flavours.")]
  public CinematicPlayer.FadeOutSpeed fadeOutSpeed;
  [Tooltip("Video keeps looping until the player is explicitly told to stop.")]
  public bool loopVideo;
  [Space(6f)]
  [Tooltip("The name of the scene to load when the video ends. Leaving this blank will load the \"next scene\" as set in PlayerData.")]
  public CinematicPlayer.VideoType videoType;
  public CinematicVideoFaderStyles faderStyle;
  private AudioSource audioSource;
  private MeshRenderer myRenderer;
  private GameManager gm;
  private UIManager ui;
  private PlayerData pd;
  private PlayMakerFSM cameraFSM;
  private bool videoTriggered;
  private bool loadingLevel;
  [SerializeField]
  private AudioMixerSnapshot masterOff;
  [SerializeField]
  private AudioMixerSnapshot masterResume;

  private void Awake()
  {
    this.audioSource = this.GetComponent<AudioSource>();
    this.myRenderer = this.GetComponent<MeshRenderer>();
    if (this.videoType != CinematicPlayer.VideoType.InGameVideo)
      return;
    this.myRenderer.enabled = false;
  }

  protected void OnDestroy()
  {
    if (this.cinematicVideoPlayer == null)
      return;
    this.cinematicVideoPlayer.Dispose();
    this.cinematicVideoPlayer = (CinematicVideoPlayer) null;
  }

  private void Start()
  {
    this.gm = GameManager.instance;
    this.ui = UIManager.instance;
    this.pd = PlayerData.instance;
    if (this.startSkipLocked)
      this.gm.inputHandler.SetSkipMode(SkipPromptMode.NOT_SKIPPABLE);
    else
      this.gm.inputHandler.SetSkipMode(this.skipMode);
    if (this.playTrigger != CinematicPlayer.MovieTrigger.ON_START)
      return;
    this.StartCoroutine((IEnumerator) this.StartVideo());
  }

  private void Update()
  {
    if (this.cinematicVideoPlayer != null)
      this.cinematicVideoPlayer.Update();
    if (Time.frameCount % 10 != 0)
      return;
    this.Update10();
  }

  private void Update10()
  {
    if (this.cinematicVideoPlayer != null && (this.cinematicVideoPlayer.IsLoading || this.cinematicVideoPlayer.IsPlaying) || this.loadingLevel || !this.videoTriggered)
      return;
    if (this.videoType == CinematicPlayer.VideoType.InGameVideo)
      this.FinishInGameVideo();
    else
      this.FinishVideo();
  }

  public IEnumerator SkipVideo()
  {
    if (this.videoTriggered)
    {
      if (this.videoType == CinematicPlayer.VideoType.InGameVideo)
      {
        if (this.fadeOutSpeed != CinematicPlayer.FadeOutSpeed.NONE)
        {
          float duration = 0.0f;
          if (this.fadeOutSpeed == CinematicPlayer.FadeOutSpeed.NORMAL)
            duration = 0.5f;
          else if (this.fadeOutSpeed == CinematicPlayer.FadeOutSpeed.SLOW)
            duration = 2.3f;
          this.selfBlanker.enabled = true;
          for (float timer = 0.0f; this.videoTriggered && (double) timer < (double) duration; timer += Time.unscaledDeltaTime)
          {
            this.selfBlanker.material.color = new Color(0.0f, 0.0f, 0.0f, Mathf.Clamp01(timer / duration));
            yield return (object) null;
          }
        }
        else
          yield return (object) null;
      }
      else if (this.fadeOutSpeed == CinematicPlayer.FadeOutSpeed.NORMAL)
      {
        PlayMakerFSM.BroadcastEvent("JUST FADE");
        yield return (object) new WaitForSeconds(0.5f);
      }
      else if (this.fadeOutSpeed == CinematicPlayer.FadeOutSpeed.SLOW)
      {
        PlayMakerFSM.BroadcastEvent("START FADE");
        yield return (object) new WaitForSeconds(2.3f);
      }
      else
        yield return (object) null;
      if (this.cinematicVideoPlayer != null)
        this.cinematicVideoPlayer.Stop();
    }
  }

  public void TriggerStartVideo() => this.StartCoroutine((IEnumerator) this.StartVideo());

  public void TriggerStopVideo()
  {
    if (this.videoType != CinematicPlayer.VideoType.InGameVideo)
      return;
    this.StartCoroutine((IEnumerator) this.SkipVideo());
  }

  public void UnlockSkip() => this.gm.inputHandler.SetSkipMode(this.skipMode);

  private IEnumerator StartVideo()
  {
    if ((Object) this.masterOff != (Object) null)
      this.masterOff.TransitionTo(0.0f);
    this.videoTriggered = true;
    if (this.videoType == CinematicPlayer.VideoType.InGameVideo)
    {
      this.gm.gameState = GameState.CUTSCENE;
      if (this.cinematicVideoPlayer == null)
      {
        Debug.LogFormat("Creating new CinematicVideoPlayer for in game video");
        this.cinematicVideoPlayer = CinematicVideoPlayer.Create(new CinematicVideoPlayerConfig(this.videoClip, this.myRenderer, this.audioSource, this.faderStyle, GameManager.instance.GetImplicitCinematicVolume()));
      }
      Debug.LogFormat("Waiting for CinematicVideoPlayer in game video load...");
      while (this.cinematicVideoPlayer != null && this.cinematicVideoPlayer.IsLoading)
        yield return (object) null;
      Debug.LogFormat("Starting cinematic video player in game video.");
      if (this.cinematicVideoPlayer != null)
      {
        this.cinematicVideoPlayer.IsLooping = this.loopVideo;
        this.cinematicVideoPlayer.Play();
        this.myRenderer.enabled = true;
      }
      if ((Object) this.additionalAudio != (Object) null)
        this.additionalAudio.Play();
      yield return (object) new WaitForSeconds(this.delayBeforeFadeIn);
      if (this.fadeInSpeed == CinematicPlayer.FadeInSpeed.SLOW)
        GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN SLOWLY");
      else if (this.fadeInSpeed == CinematicPlayer.FadeInSpeed.NORMAL)
        GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");
    }
    else if (this.videoType == CinematicPlayer.VideoType.StagTravel)
    {
      GameCameras.instance.DisableImageEffects();
      if (this.cinematicVideoPlayer == null)
        this.cinematicVideoPlayer = CinematicVideoPlayer.Create(new CinematicVideoPlayerConfig(this.videoClip, this.myRenderer, this.audioSource, this.faderStyle, GameManager.instance.GetImplicitCinematicVolume()));
      while (this.cinematicVideoPlayer != null && this.cinematicVideoPlayer.IsLoading)
        yield return (object) null;
      if (this.cinematicVideoPlayer != null)
      {
        this.cinematicVideoPlayer.IsLooping = this.loopVideo;
        this.cinematicVideoPlayer.Play();
        this.myRenderer.enabled = true;
      }
      yield return (object) new WaitForSeconds(this.delayBeforeFadeIn);
      if (this.fadeInSpeed == CinematicPlayer.FadeInSpeed.SLOW)
        GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN SLOWLY");
      else if (this.fadeInSpeed == CinematicPlayer.FadeInSpeed.NORMAL)
        GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");
      this.StartCoroutine((IEnumerator) this.WaitForStagFadeOut());
      this.pd.SetBoolSwappedArgs(true, "disablePause");
    }
    else
    {
      GameCameras.instance.DisableImageEffects();
      if (this.cinematicVideoPlayer == null)
        this.cinematicVideoPlayer = CinematicVideoPlayer.Create(new CinematicVideoPlayerConfig(this.videoClip, this.myRenderer, this.audioSource, this.faderStyle, GameManager.instance.GetImplicitCinematicVolume()));
      while (this.cinematicVideoPlayer != null && this.cinematicVideoPlayer.IsLoading)
        yield return (object) null;
      if (this.cinematicVideoPlayer != null)
      {
        this.cinematicVideoPlayer.IsLooping = this.loopVideo;
        this.cinematicVideoPlayer.Play();
        this.myRenderer.enabled = true;
      }
      yield return (object) new WaitForSeconds(this.delayBeforeFadeIn);
      if (this.fadeInSpeed == CinematicPlayer.FadeInSpeed.SLOW)
        GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN SLOWLY");
      else if (this.fadeInSpeed == CinematicPlayer.FadeInSpeed.NORMAL)
        GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");
    }
  }

  private void FinishVideo()
  {
    GameCameras.instance.EnableImageEffects(this.gm.IsGameplayScene(), false);
    this.videoTriggered = false;
    if (this.videoType == CinematicPlayer.VideoType.OpeningCutscene)
    {
      GameCameras.instance.cameraFadeFSM.Fsm.Event("JUST FADE");
      this.ui.SetState(UIState.INACTIVE);
      this.loadingLevel = true;
      this.StartCoroutine((IEnumerator) this.gm.LoadFirstScene());
    }
    else if (this.videoType == CinematicPlayer.VideoType.OpeningPrologue)
    {
      GameCameras.instance.cameraFadeFSM.Fsm.Event("JUST FADE");
      this.ui.SetState(UIState.INACTIVE);
      this.loadingLevel = true;
      this.gm.LoadOpeningCinematic();
    }
    else if (this.videoType == CinematicPlayer.VideoType.EndingA || this.videoType == CinematicPlayer.VideoType.EndingB || this.videoType == CinematicPlayer.VideoType.EndingC)
    {
      GameCameras.instance.cameraFadeFSM.Fsm.Event("JUST FADE");
      this.ui.SetState(UIState.INACTIVE);
      this.loadingLevel = true;
      this.gm.LoadScene("End_Credits");
    }
    else if (this.videoType == CinematicPlayer.VideoType.StagTravel)
    {
      this.ui.SetState(UIState.INACTIVE);
      this.loadingLevel = true;
      this.gm.ChangeToScene(this.pd.GetString("nextScene"), "door_stagExit", 0.0f);
    }
    else
    {
      if (this.videoType != CinematicPlayer.VideoType.EndingGG)
        return;
      GameCameras.instance.cameraFadeFSM.Fsm.Event("JUST FADE");
      this.ui.SetState(UIState.INACTIVE);
      this.loadingLevel = true;
      if (this.gm.playerData.GetBool("bossRushMode"))
        this.gm.LoadScene("GG_End_Sequence");
      else
        this.gm.LoadScene("End_Credits");
    }
  }

  private void FinishInGameVideo()
  {
    Debug.LogFormat("Finishing in-game video.");
    PlayMakerFSM.BroadcastEvent("CINEMATIC END");
    GameCameras.instance.EnableImageEffects(this.gm.IsGameplayScene(), false);
    this.myRenderer.enabled = false;
    this.selfBlanker.enabled = false;
    if ((Object) this.masterResume != (Object) null)
      this.masterResume.TransitionTo(0.0f);
    if (!this.additionalAudioContinuesPastVideo && (Object) this.additionalAudio != (Object) null)
      this.additionalAudio.Stop();
    if (this.cinematicVideoPlayer != null)
    {
      this.cinematicVideoPlayer.Stop();
      this.cinematicVideoPlayer.Dispose();
      this.cinematicVideoPlayer = (CinematicVideoPlayer) null;
    }
    this.videoTriggered = false;
    this.gm.gameState = GameState.PLAYING;
  }

  private IEnumerator WaitForStagFadeOut()
  {
    yield return (object) new WaitForSeconds(2.6f);
    GameCameras.instance.cameraFadeFSM.Fsm.Event("JUST FADE");
  }

  public enum MovieTrigger
  {
    ON_START,
    MANUAL_TRIGGER,
  }

  public enum FadeInSpeed
  {
    NORMAL,
    SLOW,
    NONE,
  }

  public enum FadeOutSpeed
  {
    NORMAL,
    SLOW,
    NONE,
  }

  public enum VideoType
  {
    OpeningCutscene,
    StagTravel,
    InGameVideo,
    OpeningPrologue,
    EndingA,
    EndingB,
    EndingC,
    EndingGG,
  }
}
