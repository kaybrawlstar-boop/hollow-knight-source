// Decompiled with JetBrains decompiler
// Type: GetCanSeeHero
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class GetCanSeeHero : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  [ObjectType(typeof (LineOfSightDetector))]
  public FsmObject lineOfSightDetector;
  [UIHint(UIHint.Variable)]
  public FsmBool storeResult;
  public bool everyFrame;

  public override void Reset()
  {
    this.lineOfSightDetector = new FsmObject();
    this.storeResult = new FsmBool();
  }

  public override void OnEnter()
  {
    this.Apply();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.Apply();

  private void Apply()
  {
    LineOfSightDetector lineOfSightDetector = this.lineOfSightDetector.Value as LineOfSightDetector;
    if ((Object) lineOfSightDetector != (Object) null)
      this.storeResult.Value = lineOfSightDetector.CanSeeHero;
    else
      this.storeResult.Value = false;
  }
}
