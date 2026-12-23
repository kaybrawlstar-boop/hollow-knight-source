// Decompiled with JetBrains decompiler
// Type: SendDreamImpact
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SendDreamImpact : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;

  public override void Reset() => this.target = new FsmOwnerDefault();

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
    {
      EnemyDreamnailReaction dreamnailReaction = safe.GetComponent<EnemyDreamnailReaction>();
      if ((Object) dreamnailReaction == (Object) null)
      {
        dreamnailReaction = safe.GetComponentInParent<EnemyDreamnailReaction>();
        if ((bool) (Object) dreamnailReaction && !dreamnailReaction.allowUseChildColliders)
          dreamnailReaction = (EnemyDreamnailReaction) null;
      }
      if ((Object) dreamnailReaction != (Object) null)
        dreamnailReaction.RecieveDreamImpact();
    }
    this.Finish();
  }
}
