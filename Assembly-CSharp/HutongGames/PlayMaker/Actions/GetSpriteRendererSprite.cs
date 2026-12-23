// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetSpriteRendererSprite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Sprite Renderer")]
public class GetSpriteRendererSprite : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [ObjectType(typeof (Sprite))]
  public FsmObject sprite;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.sprite = (FsmObject) null;
  }

  public override void OnEnter()
  {
    if (this.gameObject != null)
      this.sprite.Value = (Object) this.Fsm.GetOwnerDefaultTarget(this.gameObject).GetComponent<SpriteRenderer>().sprite;
    this.Finish();
  }
}
