// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetSpriteRendererByColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("GameObject")]
[HutongGames.PlayMaker.Tooltip("Set sprite renderer to active or inactive based on the given current color. Can only be one sprite renderer on object. ")]
public class SetSpriteRendererByColor : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Variable)]
  public FsmColor Color;
  public FsmBool EveryFrame;
  private SpriteRenderer spriteRenderer;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmColor fsmColor = new FsmColor();
    fsmColor.UseVariable = true;
    this.Color = fsmColor;
    FsmBool fsmBool = new FsmBool();
    fsmBool.UseVariable = false;
    fsmBool.Value = true;
    this.EveryFrame = fsmBool;
  }

  public override void OnEnter()
  {
    if (this.gameObject != null)
    {
      GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
      if ((Object) ownerDefaultTarget != (Object) null)
        this.spriteRenderer = ownerDefaultTarget.GetComponent<SpriteRenderer>();
    }
    if ((Object) this.spriteRenderer != (Object) null)
      this.Apply();
    if (!((Object) this.spriteRenderer == (Object) null) && this.EveryFrame.Value)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.Apply();

  private void Apply()
  {
    if (!((Object) this.spriteRenderer != (Object) null))
      return;
    bool flag = (double) this.Color.Value.a > (double) Mathf.Epsilon;
    if (this.spriteRenderer.enabled == flag)
      return;
    this.spriteRenderer.enabled = flag;
  }
}
