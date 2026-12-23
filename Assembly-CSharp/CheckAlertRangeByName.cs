// Decompiled with JetBrains decompiler
// Type: CheckAlertRangeByName
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class CheckAlertRangeByName : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;
  public string childName;
  public bool everyFrame;
  private AlertRange source;

  public override void Reset() => this.storeResult = new FsmBool();

  public override void OnEnter()
  {
    this.source = AlertRange.Find(this.Owner, this.childName);
    this.Apply();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.Apply();

  private void Apply()
  {
    if ((Object) this.source != (Object) null)
      this.storeResult.Value = this.source.IsHeroInRange;
    else
      this.storeResult.Value = false;
  }
}
