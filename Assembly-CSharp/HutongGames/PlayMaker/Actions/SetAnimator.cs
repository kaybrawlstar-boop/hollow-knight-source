// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public class SetAnimator : FsmStateAction
{
  public FsmOwnerDefault target;
  public FsmBool active;

  public override void Reset()
  {
    this.target = (FsmOwnerDefault) null;
    this.active = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
    {
      Animator component = safe.GetComponent<Animator>();
      if ((bool) (Object) component)
        component.enabled = this.active.Value;
    }
    this.Finish();
  }
}
