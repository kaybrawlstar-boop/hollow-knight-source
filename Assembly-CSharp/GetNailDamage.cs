// Decompiled with JetBrains decompiler
// Type: GetNailDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class GetNailDamage : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmInt storeValue;

  public override void Reset() => this.storeValue = (FsmInt) null;

  public override void OnEnter()
  {
    if (!this.storeValue.IsNone)
      this.storeValue.Value = !BossSequenceController.BoundNail ? GameManager.instance.playerData.GetInt("nailDamage") : Mathf.Min(GameManager.instance.playerData.GetInt("nailDamage"), BossSequenceController.BoundNailDamage);
    this.Finish();
  }
}
