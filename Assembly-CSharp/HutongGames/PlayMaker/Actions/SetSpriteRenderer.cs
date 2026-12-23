// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetSpriteRenderer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("GameObject")]
[HutongGames.PlayMaker.Tooltip("Set sprite renderer to active or inactive. Can only be one sprite renderer on object. ")]
public class SetSpriteRenderer : FsmStateAction
{
  [RequiredField]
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
      GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      if ((Object) ownerDefaultTarget != (Object) null)
      {
        SpriteRenderer component = ownerDefaultTarget.GetComponent<SpriteRenderer>();
        if ((Object) component != (Object) null)
          component.enabled = this.active.Value;
      }
    }
    this.Finish();
  }
}
