// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ApplicationRunInBackground
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Application)]
[HutongGames.PlayMaker.Tooltip("Sets if the Application should play in the background. Useful for servers or testing network games on one machine.")]
public class ApplicationRunInBackground : FsmStateAction
{
  public FsmBool runInBackground;

  public override void Reset() => this.runInBackground = (FsmBool) true;

  public override void OnEnter()
  {
    Debug.LogError((object) "PlayMaker runInBackground erroneously being set.");
    Application.runInBackground = this.runInBackground.Value;
    this.Finish();
  }
}
