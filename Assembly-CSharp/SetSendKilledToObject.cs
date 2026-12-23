// Decompiled with JetBrains decompiler
// Type: SetSendKilledToObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SetSendKilledToObject : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;
  public FsmGameObject killedObject;

  public override void Reset()
  {
    this.target = new FsmOwnerDefault();
    this.killedObject = new FsmGameObject();
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
    {
      HealthManager component = safe.GetComponent<HealthManager>();
      if ((Object) component != (Object) null && !this.killedObject.IsNone)
        component.SetSendKilledToObject(this.killedObject.Value);
    }
    this.Finish();
  }
}
