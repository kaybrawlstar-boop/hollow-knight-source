// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.LerpTk2dSpriteColor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public class LerpTk2dSpriteColor : FsmStateAction
{
  public FsmOwnerDefault Target;
  public FsmColor TargetColor;
  public FsmFloat LerpTime;
  private tk2dSprite sprite;
  private Color initialColor;

  public override void Reset()
  {
    this.Target = (FsmOwnerDefault) null;
    this.TargetColor = (FsmColor) null;
    this.LerpTime = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    GameObject safe = this.Target.GetSafe((FsmStateAction) this);
    this.sprite = !(bool) (Object) safe ? (tk2dSprite) null : safe.GetComponent<tk2dSprite>();
    if (!(bool) (Object) this.sprite)
    {
      this.Finish();
    }
    else
    {
      this.initialColor = this.sprite.color;
      this.DoAction();
    }
  }

  public override void OnUpdate() => this.DoAction();

  private void DoAction()
  {
    float t = this.State.StateTime / this.LerpTime.Value;
    this.sprite.color = Color.Lerp(this.initialColor, this.TargetColor.Value, t);
    if ((double) t < 1.0)
      return;
    this.Finish();
  }
}
