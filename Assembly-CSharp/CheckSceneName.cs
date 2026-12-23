// Decompiled with JetBrains decompiler
// Type: CheckSceneName
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class CheckSceneName : FsmStateAction
{
  [RequiredField]
  public FsmString sceneName;
  public FsmEvent equalEvent;
  public FsmEvent notEqualEvent;

  public override void Reset()
  {
    this.sceneName = (FsmString) null;
    this.equalEvent = (FsmEvent) null;
    this.notEqualEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if ((bool) (Object) GameManager.instance)
    {
      if (this.sceneName.Value == GameManager.instance.GetSceneNameString())
        this.Fsm.Event(this.equalEvent);
      else
        this.Fsm.Event(this.notEqualEvent);
    }
    this.Finish();
  }
}
