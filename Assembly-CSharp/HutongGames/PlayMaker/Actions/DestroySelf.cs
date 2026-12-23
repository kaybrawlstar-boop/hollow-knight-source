// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DestroySelf
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Destroys the Owner of the Fsm! Useful for spawned Prefabs that need to kill themselves, e.g., a projectile that explodes on impact.")]
public class DestroySelf : FsmStateAction
{
  [HutongGames.PlayMaker.Tooltip("Detach children before destroying the Owner.")]
  public FsmBool detachChildren;

  public override void Reset() => this.detachChildren = (FsmBool) false;

  public override void OnEnter()
  {
    if ((Object) this.Owner != (Object) null)
    {
      if (this.detachChildren.Value)
        this.Owner.transform.DetachChildren();
      Object.Destroy((Object) this.Owner);
    }
    this.Finish();
  }
}
