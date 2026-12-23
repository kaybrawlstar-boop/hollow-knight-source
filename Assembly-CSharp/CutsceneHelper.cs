// Decompiled with JetBrains decompiler
// Type: CutsceneHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using System.Collections;
using UnityEngine;

#nullable disable
public class CutsceneHelper : MonoBehaviour
{
  public float waitBeforeFadeIn;
  public CameraFadeInType fadeInSpeed;
  public SkipPromptMode skipMode;
  [Tooltip("Prevents the skip action from taking place until the lock is released. Useful for animators delaying skip feature.")]
  public bool startSkipLocked;
  [Tooltip("Reset any flags that may have been previously set.")]
  public bool resetOnStart;
  public CutsceneHelper.NextScene nextSceneType;
  public string nextScene;
  private GameManager gm;

  private IEnumerator Start()
  {
    this.gm = GameManager.instance;
    if (this.resetOnStart)
      this.gm.inputHandler.skippingCutscene = false;
    if (this.startSkipLocked)
      this.gm.inputHandler.SetSkipMode(SkipPromptMode.NOT_SKIPPABLE);
    else
      this.gm.inputHandler.SetSkipMode(this.skipMode);
    GameCameras.instance.DisableHUDCamIfAllowed();
    yield return (object) new WaitForSeconds(this.waitBeforeFadeIn);
    if (this.fadeInSpeed == CameraFadeInType.SLOW)
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN SLOWLY");
    else if (this.fadeInSpeed == CameraFadeInType.NORMAL)
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN");
    else if (this.fadeInSpeed == CameraFadeInType.INSTANT)
      GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE SCENE IN INSTANT");
  }

  public void LoadNextScene()
  {
    GameCameras.instance.cameraFadeFSM.Fsm.Event("FADE INSTANT");
    this.DoSceneLoad();
  }

  public IEnumerator SkipCutscene()
  {
    PlayMakerFSM.BroadcastEvent("JUST FADE");
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) new WaitForEndOfFrame();
    yield return (object) new WaitForEndOfFrame();
    this.DoSceneLoad();
  }

  public void UnlockSkip() => this.gm.inputHandler.SetSkipMode(this.skipMode);

  private void DoSceneLoad()
  {
    switch (this.nextSceneType)
    {
      case CutsceneHelper.NextScene.SpecifyScene:
        GameManager.instance.LoadScene(this.nextScene);
        break;
      case CutsceneHelper.NextScene.MainMenu:
        GameManager.instance.StartCoroutine((IEnumerator) GameManager.instance.ReturnToMainMenu(GameManager.ReturnToMainMenuSaveModes.SaveAndContinueOnFail));
        break;
      case CutsceneHelper.NextScene.PermaDeathUnlock:
        GameManager.instance.LoadPermadeathUnlockScene();
        break;
      case CutsceneHelper.NextScene.GameCompletionScreen:
        GameManager.instance.LoadScene("End_Game_Completion");
        break;
      case CutsceneHelper.NextScene.EndCredits:
        GameManager.instance.LoadScene("End_Credits");
        break;
      case CutsceneHelper.NextScene.MrMushroomUnlock:
        GameManager.instance.LoadMrMushromScene();
        break;
      case CutsceneHelper.NextScene.GGReturn:
        GameManager.instance.BeginSceneTransition(new GameManager.SceneLoadInfo()
        {
          SceneName = this.nextScene,
          EntryGateName = GameManager.instance.playerData.GetString("bossReturnEntryGate"),
          EntryDelay = 0.0f,
          Visualization = GameManager.SceneLoadVisualizations.Dream,
          PreventCameraFadeOut = true,
          WaitForSceneTransitionCameraFade = false
        });
        break;
      case CutsceneHelper.NextScene.MainMenuNoSave:
        GameManager.instance.StartCoroutine((IEnumerator) GameManager.instance.ReturnToMainMenu(GameManager.ReturnToMainMenuSaveModes.DontSave));
        break;
    }
  }

  public enum NextScene
  {
    SpecifyScene,
    MainMenu,
    PermaDeathUnlock,
    GameCompletionScreen,
    EndCredits,
    MrMushroomUnlock,
    GGReturn,
    MainMenuNoSave,
  }
}
