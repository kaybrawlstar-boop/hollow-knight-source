// Decompiled with JetBrains decompiler
// Type: BehaviourListRemove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class BehaviourListRemove : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault owner;

  public override void Reset() => this.owner = new FsmOwnerDefault();

  public override void OnEnter()
  {
    GameObject safe = this.owner.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
    {
      LimitBehaviour component = safe.GetComponent<LimitBehaviour>();
      if ((bool) (Object) component)
        component.RemoveSelf();
    }
    this.Finish();
  }
}
