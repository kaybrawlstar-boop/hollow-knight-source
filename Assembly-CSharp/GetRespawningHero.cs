// Decompiled with JetBrains decompiler
// Type: GetRespawningHero
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class GetRespawningHero : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmBool variable;

  public override void Reset() => this.variable = new FsmBool();

  public override void OnEnter()
  {
    if ((bool) (Object) GameManager.instance)
      this.variable.Value = GameManager.instance.RespawningHero;
    this.Finish();
  }
}
