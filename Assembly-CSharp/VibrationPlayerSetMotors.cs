// Decompiled with JetBrains decompiler
// Type: VibrationPlayerSetMotors
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class VibrationPlayerSetMotors : FsmStateAction
{
  public FsmOwnerDefault target;
  [ObjectType(typeof (VibrationMotors))]
  public FsmEnum motors;

  public override void Reset()
  {
    base.Reset();
    this.target = new FsmOwnerDefault();
    this.motors = new FsmEnum()
    {
      Value = (Enum) (Enum) VibrationMotors.All
    };
  }

  public override void OnEnter()
  {
    base.OnEnter();
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((UnityEngine.Object) safe != (UnityEngine.Object) null)
    {
      VibrationPlayer component = safe.GetComponent<VibrationPlayer>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && !this.motors.IsNone)
      {
        VibrationTarget target = component.Target;
        component.Target = new VibrationTarget((VibrationMotors) this.motors.Value);
      }
    }
    this.Finish();
  }
}
