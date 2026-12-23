// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PlayerPrefsHasKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("PlayerPrefs")]
[HutongGames.PlayMaker.Tooltip("Returns true if key exists in the preferences.")]
public class PlayerPrefsHasKey : FsmStateAction
{
  [RequiredField]
  public FsmString key;
  [UIHint(UIHint.Variable)]
  [Title("Store Result")]
  public FsmBool variable;
  [HutongGames.PlayMaker.Tooltip("Event to send if key exists.")]
  public FsmEvent trueEvent;
  [HutongGames.PlayMaker.Tooltip("Event to send if key does not exist.")]
  public FsmEvent falseEvent;

  public override void Reset() => this.key = (FsmString) "";

  public override void OnEnter()
  {
    this.Finish();
    if (!this.key.IsNone && !this.key.Value.Equals(""))
      this.variable.Value = PlayerPrefs.HasKey(this.key.Value);
    this.Fsm.Event(this.variable.Value ? this.trueEvent : this.falseEvent);
  }
}
