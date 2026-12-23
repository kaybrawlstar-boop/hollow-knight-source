// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.BeginSceneTransition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Game Manager")]
[HutongGames.PlayMaker.Tooltip("Perform a generic scene transition.")]
public class BeginSceneTransition : FsmStateAction
{
  public FsmString sceneName;
  public FsmString entryGateName;
  public FsmFloat entryDelay;
  [ObjectType(typeof (GameManager.SceneLoadVisualizations))]
  public FsmEnum visualization;
  public bool preventCameraFadeOut;

  public override void Reset()
  {
    this.sceneName = (FsmString) "";
    this.entryGateName = (FsmString) "left1";
    this.entryDelay = (FsmFloat) 0.0f;
    this.visualization = new FsmEnum()
    {
      Value = (Enum) (Enum) GameManager.SceneLoadVisualizations.Default
    };
    this.preventCameraFadeOut = false;
  }

  public override void OnEnter()
  {
    GameManager unsafeInstance = GameManager.UnsafeInstance;
    if ((UnityEngine.Object) unsafeInstance == (UnityEngine.Object) null)
      this.LogError("Cannot BeginSceneTransition() before the game manager is loaded.");
    else
      unsafeInstance.BeginSceneTransition(new GameManager.SceneLoadInfo()
      {
        SceneName = this.sceneName.Value,
        EntryGateName = this.entryGateName.Value,
        EntryDelay = this.entryDelay.Value,
        Visualization = (GameManager.SceneLoadVisualizations) this.visualization.Value,
        PreventCameraFadeOut = true,
        WaitForSceneTransitionCameraFade = !this.preventCameraFadeOut,
        AlwaysUnloadUnusedAssets = false
      });
    this.Finish();
  }
}
