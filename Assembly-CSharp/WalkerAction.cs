// Decompiled with JetBrains decompiler
// Type: WalkerAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public abstract class WalkerAction : FsmStateAction
{
  public FsmOwnerDefault target;
  public bool everyFrame;
  private Walker walker;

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
      this.walker = safe.GetComponent<Walker>();
      if ((Object) this.walker != (Object) null)
        this.Apply(this.walker);
    }
    else
      this.walker = (Walker) null;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    base.OnUpdate();
    if (!((Object) this.walker != (Object) null))
      return;
    this.Apply(this.walker);
  }

  protected abstract void Apply(Walker walker);
}
