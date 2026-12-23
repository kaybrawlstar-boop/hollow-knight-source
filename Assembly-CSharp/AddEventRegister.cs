// Decompiled with JetBrains decompiler
// Type: AddEventRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class AddEventRegister : FsmStateAction
{
  public FsmOwnerDefault target;
  public FsmString eventName;

  public override void Reset() => this.eventName = new FsmString();

  public override void OnEnter()
  {
    if (this.eventName.Value != "")
    {
      GameObject safe = this.target.GetSafe((FsmStateAction) this);
      if ((bool) (Object) safe)
        safe.AddComponent<EventRegister>().SwitchEvent(this.eventName.Value);
    }
    this.Finish();
  }
}
