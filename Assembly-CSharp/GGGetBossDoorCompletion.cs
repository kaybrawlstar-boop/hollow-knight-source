// Decompiled with JetBrains decompiler
// Type: GGGetBossDoorCompletion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class GGGetBossDoorCompletion : FsmStateAction
{
  public FsmString playerDataVariable;
  [Space]
  [UIHint(UIHint.Variable)]
  public FsmBool unlocked;
  [UIHint(UIHint.Variable)]
  public FsmBool completed;
  [UIHint(UIHint.Variable)]
  public FsmBool allBindings;
  [UIHint(UIHint.Variable)]
  public FsmBool noHits;
  [Space]
  [UIHint(UIHint.Variable)]
  public FsmBool boundNail;
  [UIHint(UIHint.Variable)]
  public FsmBool boundShell;
  [UIHint(UIHint.Variable)]
  public FsmBool boundCharms;
  [UIHint(UIHint.Variable)]
  public FsmBool boundSoul;

  public override void Reset()
  {
    this.unlocked = (FsmBool) null;
    this.completed = (FsmBool) null;
    this.allBindings = (FsmBool) null;
    this.noHits = (FsmBool) null;
    this.boundNail = (FsmBool) null;
    this.boundShell = (FsmBool) null;
    this.boundCharms = (FsmBool) null;
    this.boundSoul = (FsmBool) null;
  }

  public override void OnEnter()
  {
    if (!string.IsNullOrEmpty(this.playerDataVariable.Value))
    {
      BossSequenceDoor.Completion playerDataVariable = GameManager.instance.GetPlayerDataVariable<BossSequenceDoor.Completion>(this.playerDataVariable.Value);
      this.unlocked.Value = playerDataVariable.unlocked;
      this.completed.Value = playerDataVariable.completed;
      this.allBindings.Value = playerDataVariable.allBindings;
      this.noHits.Value = playerDataVariable.noHits;
      this.boundNail.Value = playerDataVariable.boundNail;
      this.boundShell.Value = playerDataVariable.boundShell;
      this.boundCharms.Value = playerDataVariable.boundCharms;
      this.boundSoul.Value = playerDataVariable.boundSoul;
    }
    this.Finish();
  }
}
