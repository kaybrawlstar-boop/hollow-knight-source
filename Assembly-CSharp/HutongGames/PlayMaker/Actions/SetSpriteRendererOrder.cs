// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetSpriteRendererOrder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Sprite Renderer")]
public class SetSpriteRendererOrder : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  public FsmInt order;
  public FsmFloat delay;
  private float timer;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.order = (FsmInt) null;
    this.delay = (FsmFloat) null;
    this.timer = 0.0f;
  }

  public override void OnEnter()
  {
    this.timer = 0.0f;
    if (!this.delay.IsNone && (double) this.delay.Value != 0.0)
      return;
    if (this.gameObject != null)
    {
      SpriteRenderer component = this.Fsm.GetOwnerDefaultTarget(this.gameObject).GetComponent<SpriteRenderer>();
      if ((Object) component != (Object) null)
        component.sortingOrder = this.order.Value;
    }
    this.Finish();
  }

  public override void OnUpdate()
  {
    if ((double) this.timer < (double) this.delay.Value)
    {
      this.timer += Time.deltaTime;
    }
    else
    {
      if (this.gameObject != null)
      {
        SpriteRenderer component = this.Fsm.GetOwnerDefaultTarget(this.gameObject).GetComponent<SpriteRenderer>();
        if ((Object) component != (Object) null)
          component.sortingOrder = this.order.Value;
      }
      this.Finish();
    }
  }
}
