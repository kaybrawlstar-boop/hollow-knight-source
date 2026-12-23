// Decompiled with JetBrains decompiler
// Type: StagTravel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections;
using UnityEngine;

#nullable disable
public class StagTravel : MonoBehaviour
{
  [SerializeField]
  private CinematicSequence cinematicSequence;
  [SerializeField]
  private float minimumDuration;
  [SerializeField]
  private float fadeRate;
  private bool isAsync;
  private float currentDuration;
  private bool isFetchComplete;
  private bool isReadyToActivate;
  private bool isSkipping;
  private bool isSkipFadeComplete;

  protected IEnumerator Start()
  {
    this.isAsync = Platform.Current.FetchScenesBeforeFade;
    GameCameras.instance.DisableImageEffects();
    if (!this.isAsync)
    {
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");
      GameManager.instance.inputHandler.SetSkipMode(SkipPromptMode.SKIP_INSTANT);
      this.cinematicSequence.IsLooping = false;
      this.cinematicSequence.Begin();
      while (this.cinematicSequence.IsPlaying && !this.isSkipFadeComplete && this.cinematicSequence.VideoPlayer != null && (double) this.cinematicSequence.VideoPlayer.CurrentTime < 3.9000000953674316)
        yield return (object) null;
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE OUT INSTANT");
      yield return (object) null;
      GameManager.instance.BeginSceneTransition(new GameManager.SceneLoadInfo()
      {
        EntryGateName = "door_stagExit",
        SceneName = GameManager.instance.playerData.GetString("nextScene"),
        PreventCameraFadeOut = true,
        Visualization = GameManager.SceneLoadVisualizations.Custom
      });
      this.isReadyToActivate = true;
    }
    else
    {
      this.StartCoroutine("FadeInRoutine");
      this.cinematicSequence.IsLooping = true;
      this.cinematicSequence.Begin();
      GameManager instance = GameManager.instance;
      StagTravel.StagTravelAsyncLoadInfo info = new StagTravel.StagTravelAsyncLoadInfo(this);
      info.EntryGateName = "door_stagExit";
      info.SceneName = GameManager.instance.playerData.GetString("nextScene");
      info.PreventCameraFadeOut = true;
      info.Visualization = GameManager.SceneLoadVisualizations.Custom;
      instance.BeginSceneTransition((GameManager.SceneLoadInfo) info);
    }
  }

  private IEnumerator FadeInRoutine()
  {
    GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE OUT INSTANT");
    yield return (object) new WaitForSeconds(1.5f);
    GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");
  }

  protected void Update()
  {
    this.currentDuration += Time.unscaledDeltaTime;
    if (!this.isAsync || this.isSkipping || !this.isFetchComplete || (double) this.currentDuration <= (double) this.minimumDuration)
      return;
    this.StartCoroutine((IEnumerator) this.Skip());
  }

  protected void NotifyFetchComplete() => this.isFetchComplete = true;

  protected bool IsReadyToActivate => this.isReadyToActivate;

  public IEnumerator Skip()
  {
    if (!this.isSkipping)
    {
      this.StopCoroutine("FadeInRoutine");
      this.isSkipping = true;
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE OUT");
      yield return (object) new WaitForSecondsRealtime(0.5f);
      this.isSkipFadeComplete = true;
      this.isReadyToActivate = true;
    }
  }

  private class StagTravelAsyncLoadInfo : GameManager.SceneLoadInfo
  {
    private StagTravel stagTravel;

    public StagTravelAsyncLoadInfo(StagTravel stagTravel) => this.stagTravel = stagTravel;

    public override void NotifyFetchComplete()
    {
      base.NotifyFetchComplete();
      this.stagTravel.NotifyFetchComplete();
    }

    public override bool IsReadyToActivate()
    {
      return base.IsReadyToActivate() && this.stagTravel.IsReadyToActivate;
    }

    public override void NotifyFinished()
    {
      base.NotifyFinished();
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE OUT INSTANT");
      GameCameras.instance.EnableImageEffects(true, false);
    }
  }
}
