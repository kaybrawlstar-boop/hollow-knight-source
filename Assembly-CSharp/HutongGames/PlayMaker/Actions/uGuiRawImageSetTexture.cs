// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiRawImageSetTexture
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the texture of a UGui RawImage component.")]
public class uGuiRawImageSetTexture : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (RawImage))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the RawImage ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The texture of the UGui RawImage component.")]
  public FsmTexture texture;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  private RawImage _texture;
  private Texture _originalTexture;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.texture = (FsmTexture) null;
    this.resetOnExit = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._texture = ownerDefaultTarget.GetComponent<RawImage>();
    if (this.resetOnExit.Value)
      this._originalTexture = this._texture.texture;
    this.DoSetValue();
    this.Finish();
  }

  private void DoSetValue()
  {
    if (!((Object) this._texture != (Object) null))
      return;
    this._texture.texture = this.texture.Value;
  }

  public override void OnExit()
  {
    if ((Object) this._texture == (Object) null || !this.resetOnExit.Value)
      return;
    this._texture.texture = this._originalTexture;
  }
}
