// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.PerSecond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Time)]
[HutongGames.PlayMaker.Tooltip("Multiplies a Float by Time.deltaTime to use in frame-rate independent operations. E.g., 10 becomes 10 units per second.")]
public class PerSecond : FsmStateAction
{
  [RequiredField]
  public FsmFloat floatValue;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmFloat storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.floatValue = (FsmFloat) null;
    this.storeResult = (FsmFloat) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoPerSecond();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoPerSecond();

  private void DoPerSecond()
  {
    if (this.storeResult == null)
      return;
    this.storeResult.Value = this.floatValue.Value * Time.deltaTime;
  }
}
