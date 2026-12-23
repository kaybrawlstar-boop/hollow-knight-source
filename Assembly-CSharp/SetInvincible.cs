// Decompiled with JetBrains decompiler
// Type: SetInvincible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SetInvincible : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;
  public FsmBool Invincible;
  public FsmInt InvincibleFromDirection;

  public override void Reset()
  {
    this.target = new FsmOwnerDefault();
    this.Invincible = (FsmBool) null;
    this.InvincibleFromDirection = (FsmInt) null;
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
    {
      HealthManager component = safe.GetComponent<HealthManager>();
      if ((Object) component != (Object) null)
      {
        if (!this.Invincible.IsNone)
          component.IsInvincible = this.Invincible.Value;
        if (!this.InvincibleFromDirection.IsNone)
          component.InvincibleFromDirection = this.InvincibleFromDirection.Value;
      }
    }
    this.Finish();
  }
}
