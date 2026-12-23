// Decompiled with JetBrains decompiler
// Type: EnemyPusherIgnore
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class EnemyPusherIgnore : FsmStateAction
{
  public FsmOwnerDefault target;
  public FsmGameObject other;

  public override void Reset()
  {
    this.target = (FsmOwnerDefault) null;
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.other = fsmGameObject;
  }

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe && (bool) (Object) this.other.Value)
    {
      EnemyPusher componentInChildren = this.other.Value.GetComponentInChildren<EnemyPusher>();
      if ((bool) (Object) componentInChildren)
      {
        Collider2D component1 = safe.GetComponent<Collider2D>();
        Collider2D component2 = componentInChildren.GetComponent<Collider2D>();
        if ((bool) (Object) component1 && (bool) (Object) component2)
          Physics2D.IgnoreCollision(component1, component2);
      }
    }
    this.Finish();
  }
}
