// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiImageGetSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the source image sprite of a UGui Image component.")]
public class uGuiImageGetSprite : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Image))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Image ui component.")]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The source sprite of the UGui Image component.")]
  [UIHint(UIHint.Variable)]
  [ObjectType(typeof (Sprite))]
  public FsmObject sprite;
  private Image _image;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.sprite = (FsmObject) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._image = ownerDefaultTarget.GetComponent<Image>();
    this.DoSetImageSourceValue();
    this.Finish();
  }

  private void DoSetImageSourceValue()
  {
    if (!((Object) this._image != (Object) null))
      return;
    this._image.sprite = (Sprite) this.sprite.Value;
  }
}
