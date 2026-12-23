// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.Tk2dSpriteTweenColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("2D Toolkit/Sprite")]
[HutongGames.PlayMaker.Tooltip("Tween a sprite color \nNOTE: The Game Object must have a tk2dBaseSprite or derived component attached ( tk2dSprite, tk2dAnimatedSprite)")]
public class Tk2dSpriteTweenColor : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The Game Object to work with. NOTE: The Game Object must have a tk2dBaseSprite or derived component attached ( tk2dSprite, tk2dAnimatedSprite).")]
  [CheckForComponent(typeof (tk2dBaseSprite))]
  public FsmOwnerDefault gameObject;
  [RequiredField]
  [UIHint(UIHint.FsmColor)]
  public FsmColor color;
  [RequiredField]
  public FsmFloat duration;
  private tk2dBaseSprite sprite;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.color = (FsmColor) null;
    this.duration = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    this.sprite = ownerDefaultTarget.GetComponent<tk2dBaseSprite>();
    iTween.ValueTo(ownerDefaultTarget, new Hashtable()
    {
      {
        (object) "from",
        (object) this.sprite.color
      },
      {
        (object) "to",
        (object) this.color.Value
      },
      {
        (object) "time",
        (object) this.duration.Value
      },
      {
        (object) "OnUpdate",
        (object) "updateSpriteColor"
      },
      {
        (object) "looptype",
        (object) iTween.LoopType.pingPong
      },
      {
        (object) "easetype",
        (object) iTween.EaseType.linear
      }
    });
  }

  private void updateSpriteColor(Color color)
  {
    this.sprite.color = color;
    Debug.Log((object) "wow");
  }
}
