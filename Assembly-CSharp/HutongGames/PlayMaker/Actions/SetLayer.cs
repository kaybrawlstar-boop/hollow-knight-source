// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Sets a Game Object's Layer.")]
public class SetLayer : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault gameObject;
  [UIHint(UIHint.Layer)]
  public int layer;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.layer = 0;
  }

  public override void OnEnter()
  {
    this.DoSetLayer();
    this.Finish();
  }

  private void DoSetLayer()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget == (Object) null)
      return;
    ownerDefaultTarget.layer = this.layer;
  }
}
