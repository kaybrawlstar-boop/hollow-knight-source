// Decompiled with JetBrains decompiler
// Type: LiftChainAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public abstract class LiftChainAction : FsmStateAction
{
  public FsmOwnerDefault target;
  public bool everyFrame;
  private LiftChain liftChain;

  public override void Reset()
  {
    base.Reset();
    this.target = new FsmOwnerDefault();
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    base.OnEnter();
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
    {
      this.liftChain = safe.GetComponent<LiftChain>();
      if ((Object) this.liftChain != (Object) null)
        this.Apply(this.liftChain);
    }
    else
      this.liftChain = (LiftChain) null;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    base.OnUpdate();
    if (!((Object) this.liftChain != (Object) null))
      return;
    this.Apply(this.liftChain);
  }

  protected abstract void Apply(LiftChain liftChain);
}
