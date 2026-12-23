// Decompiled with JetBrains decompiler
// Type: SetBattleScene
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SetBattleScene : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmOwnerDefault target;
  [UIHint(UIHint.Variable)]
  public FsmGameObject battleScene;

  public override void Reset()
  {
    this.target = new FsmOwnerDefault();
    this.battleScene = new FsmGameObject();
  }

  public override void OnEnter()
  {
    GameObject gameObject = this.target.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.target.GameObject.Value;
    if ((Object) gameObject != (Object) null)
    {
      HealthManager component = gameObject.GetComponent<HealthManager>();
      if ((Object) component != (Object) null)
        component.SetBattleScene(this.battleScene.Value);
    }
    this.Finish();
  }
}
