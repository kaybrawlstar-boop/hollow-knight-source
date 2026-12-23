// Decompiled with JetBrains decompiler
// Type: NextSceneOnInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.Events;

#nullable disable
public class NextSceneOnInput : MonoBehaviour
{
  [SerializeField]
  private UnityEvent onBeforeSave;
  [SerializeField]
  private bool doSaveOnStart = true;
  [Space]
  [SerializeField]
  private bool acceptingInput;
  [SerializeField]
  private float maxInputBlockDelay = 10f;
  private float inputAcceptTime;
  private bool hasSkipped;
  [Space]
  [SerializeField]
  private NextSceneOnInput.NextSceneType nextSceneType;

  public bool AcceptingInput
  {
    get => this.acceptingInput || (double) Time.time >= (double) this.inputAcceptTime;
  }

  private bool ButtonPressed
  {
    get
    {
      return (bool) (Object) InputHandler.Instance && InputHandler.Instance.inputActions.ActiveDevice.AnyButtonIsPressed || Input.anyKeyDown;
    }
  }

  private void Start()
  {
    this.inputAcceptTime = Time.time + this.maxInputBlockDelay;
    this.onBeforeSave.Invoke();
    if (!this.doSaveOnStart)
      return;
    GameManager.instance.SaveGame();
  }

  public void UnlockSkip() => this.acceptingInput = true;

  private void Update()
  {
    if (this.hasSkipped || !this.AcceptingInput || !this.ButtonPressed)
      return;
    this.Skip();
    this.hasSkipped = true;
  }

  private void Skip()
  {
    if (this.nextSceneType == NextSceneOnInput.NextSceneType.GGReturn)
      GameManager.instance.BeginSceneTransition(new GameManager.SceneLoadInfo()
      {
        SceneName = "GG_Atrium",
        EntryGateName = GameManager.instance.playerData.GetString("bossReturnEntryGate"),
        EntryDelay = 0.0f,
        Visualization = GameManager.SceneLoadVisualizations.GodsAndGlory,
        PreventCameraFadeOut = false,
        WaitForSceneTransitionCameraFade = true
      });
    else
      Debug.LogError((object) "Next Scene Type \"{0}\" not implemented!");
  }

  private enum NextSceneType
  {
    GGReturn,
  }
}
