// Decompiled with JetBrains decompiler
// Type: GetIsDead
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class GetIsDead : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;
  [UIHint(UIHint.Variable)]
  public FsmBool storeValue;

  public override void Reset()
  {
    this.target = new FsmOwnerDefault();
    FsmBool fsmBool = new FsmBool();
    fsmBool.UseVariable = true;
    this.storeValue = fsmBool;
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
    {
      HealthManager component = safe.GetComponent<HealthManager>();
      if ((Object) component != (Object) null && !this.storeValue.IsNone)
        this.storeValue.Value = component.GetIsDead();
    }
    this.Finish();
  }
}
