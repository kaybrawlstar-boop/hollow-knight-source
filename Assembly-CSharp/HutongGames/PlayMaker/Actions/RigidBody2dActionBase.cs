// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RigidBody2dActionBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public abstract class RigidBody2dActionBase : FsmStateAction
{
  protected Rigidbody2D rb2d;

  protected void CacheRigidBody2d(GameObject go)
  {
    if ((Object) go == (Object) null)
      return;
    this.rb2d = go.GetComponent<Rigidbody2D>();
    if (!((Object) this.rb2d == (Object) null))
      return;
    this.LogWarning("Missing rigid body 2D: " + go.name);
  }
}
