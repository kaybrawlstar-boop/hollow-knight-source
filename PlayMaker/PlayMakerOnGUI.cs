// Decompiled with JetBrains decompiler
// Type: PlayMakerOnGUI
// Assembly: PlayMaker, Version=1.6.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 29EB59FA-5C99-43CD-8F33-6DB074533D31
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\PlayMaker.dll

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
[AddComponentMenu("PlayMaker/Event Handlers/OnGUI")]
public class PlayMakerOnGUI : MonoBehaviour
{
  public PlayMakerFSM playMakerFSM;
  public bool previewInEditMode = true;

  public void Start()
  {
    if (!((Object) this.playMakerFSM != (Object) null))
      return;
    this.playMakerFSM.Fsm.HandleOnGUI = true;
  }

  public void OnGUI()
  {
    if (this.previewInEditMode && !Application.isPlaying)
    {
      PlayMakerOnGUI.DoEditGUI();
    }
    else
    {
      if (!((Object) this.playMakerFSM != (Object) null) || this.playMakerFSM.Fsm == null || !this.playMakerFSM.Fsm.HandleOnGUI)
        return;
      this.playMakerFSM.Fsm.OnGUI();
    }
  }

  private static void DoEditGUI()
  {
    if (PlayMakerGUI.SelectedFSM == null)
      return;
    FsmState editState = PlayMakerGUI.SelectedFSM.EditState;
    if (editState == null || !editState.IsInitialized)
      return;
    foreach (FsmStateAction action in editState.Actions)
    {
      if (action.Active)
        action.OnGUI();
    }
  }
}
