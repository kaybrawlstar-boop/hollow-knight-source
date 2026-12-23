// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetPolygonCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Physics 2d")]
[HutongGames.PlayMaker.Tooltip("Set PolygonCollider to active or inactive. Can only be one collider on object. ")]
public class SetPolygonCollider : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The particle emitting GameObject")]
  public FsmOwnerDefault gameObject;
  public FsmBool active;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.active = (FsmBool) false;
  }

  public override void OnEnter()
  {
    if (this.gameObject != null)
    {
      PolygonCollider2D component = this.Fsm.GetOwnerDefaultTarget(this.gameObject).GetComponent<PolygonCollider2D>();
      if ((Object) component != (Object) null)
        component.enabled = this.active.Value;
    }
    this.Finish();
  }
}
