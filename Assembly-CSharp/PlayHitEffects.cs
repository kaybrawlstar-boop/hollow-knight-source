// Decompiled with JetBrains decompiler
// Type: PlayHitEffects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class PlayHitEffects : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;
  [UIHint(UIHint.Variable)]
  public FsmFloat attackDirection;
  private List<IHitEffectReciever> hitEffectRecievers;

  public override void Awake()
  {
    base.Awake();
    this.hitEffectRecievers = new List<IHitEffectReciever>();
  }

  public override void Reset()
  {
    this.target = new FsmOwnerDefault();
    this.attackDirection = new FsmFloat();
  }

  public override void OnEnter()
  {
    GameObject gameObject = this.target.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.target.GameObject.Value;
    if ((Object) gameObject != (Object) null)
    {
      this.hitEffectRecievers.Clear();
      gameObject.GetComponents<IHitEffectReciever>((List<IHitEffectReciever>) this.hitEffectRecievers);
      for (int index = 0; index < this.hitEffectRecievers.Count; ++index)
        this.hitEffectRecievers[index].RecieveHitEffect(this.attackDirection.Value);
      this.hitEffectRecievers.Clear();
    }
    this.Finish();
  }
}
