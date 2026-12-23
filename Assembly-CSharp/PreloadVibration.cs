// Decompiled with JetBrains decompiler
// Type: PreloadVibration
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class PreloadVibration : FsmStateAction
{
  [ObjectType(typeof (LowFidelityVibrations))]
  private FsmEnum lowFidelityVibration;
  [ObjectType(typeof (TextAsset))]
  private FsmObject highFidelityVibration;

  public override void Reset()
  {
    base.Reset();
    FsmEnum fsmEnum = new FsmEnum();
    fsmEnum.UseVariable = false;
    this.lowFidelityVibration = fsmEnum;
    FsmObject fsmObject = new FsmObject();
    fsmObject.UseVariable = false;
    this.highFidelityVibration = fsmObject;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    this.Finish();
  }
}
