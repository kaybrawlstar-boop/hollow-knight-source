// Decompiled with JetBrains decompiler
// Type: TimeLimitSet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class TimeLimitSet : FsmStateAction
{
  public FsmFloat timeDelay;
  [UIHint(UIHint.Variable)]
  public FsmFloat storeValue;

  public override void Reset()
  {
    this.timeDelay = (FsmFloat) null;
    this.storeValue = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    this.storeValue.Value = Time.time + this.timeDelay.Value;
    this.Finish();
  }
}
