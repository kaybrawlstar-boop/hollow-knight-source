// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Tk2dSpriteSetId
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("2D Toolkit/Sprite")]
[HutongGames.PlayMaker.Tooltip("Set the sprite id of a sprite. Can use id or name. \nNOTE: The Game Object must have a tk2dBaseSprite or derived component attached ( tk2dSprite, tk2dAnimatedSprite)")]
public class Tk2dSpriteSetId : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to work with. NOTE: The Game Object must have a tk2dBaseSprite or derived component attached ( tk2dSprite, tk2dAnimatedSprite).")]
  [CheckForComponent(typeof (tk2dBaseSprite))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The sprite Id")]
  [UIHint(UIHint.FsmInt)]
  public FsmInt spriteID;
  [HutongGames.PlayMaker.Tooltip("OR The sprite name ")]
  [UIHint(UIHint.FsmString)]
  public FsmString ORSpriteName;
  [CheckForComponent(typeof (tk2dSpriteCollection))]
  public FsmGameObject spriteCollection;
  private tk2dBaseSprite _sprite;

  private void _getSprite()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    this._sprite = ownerDefaultTarget.GetComponent<tk2dBaseSprite>();
  }

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.spriteID = (FsmInt) null;
    this.ORSpriteName = (FsmString) null;
    FsmGameObject fsmGameObject = new FsmGameObject();
    fsmGameObject.UseVariable = true;
    this.spriteCollection = fsmGameObject;
  }

  public override void OnEnter()
  {
    this._getSprite();
    this.DoSetSpriteID();
    this.Finish();
  }

  private void DoSetSpriteID()
  {
    if ((Object) this._sprite == (Object) null)
    {
      this.LogWarning("Missing tk2dBaseSprite component: " + this._sprite.gameObject.name);
    }
    else
    {
      tk2dSpriteCollectionData newCollection = this._sprite.Collection;
      if (!this.spriteCollection.IsNone)
      {
        GameObject gameObject = this.spriteCollection.Value;
        if ((Object) gameObject != (Object) null)
        {
          tk2dSpriteCollection component = gameObject.GetComponent<tk2dSpriteCollection>();
          if ((Object) component != (Object) null)
            newCollection = component.spriteCollection;
        }
      }
      int newSpriteId = this.spriteID.Value;
      if (this.ORSpriteName.Value != "")
      {
        this._sprite.SetSprite(newCollection, this.ORSpriteName.Value);
      }
      else
      {
        if (newSpriteId == this._sprite.spriteId)
          return;
        this._sprite.SetSprite(newCollection, newSpriteId);
      }
    }
  }
}
