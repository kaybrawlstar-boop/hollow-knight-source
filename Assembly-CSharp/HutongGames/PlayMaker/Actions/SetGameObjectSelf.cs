// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetGameObjectSelf
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Sets the value of a Game Object Variable.")]
public class SetGameObjectSelf : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmGameObject variable;
  public FsmOwnerDefault gameObject;
  public bool everyFrame;

  public override void Reset()
  {
    this.variable = (FsmGameObject) null;
    this.gameObject = new FsmOwnerDefault();
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    GameObject safe = this.gameObject.GetSafe((FsmStateAction) this);
    if ((Object) safe != (Object) null)
      this.variable.Value = safe;
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate()
  {
    GameObject safe = this.gameObject.GetSafe((FsmStateAction) this);
    if (!((Object) safe != (Object) null))
      return;
    this.variable.Value = safe;
  }
}
