// Decompiled with JetBrains decompiler
// Type: GetHero
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class GetHero : FsmStateAction
{
  [UIHint(UIHint.Variable)]
  public FsmGameObject storeResult;

  public override void Reset()
  {
    base.Reset();
    this.storeResult = new FsmGameObject();
  }

  public override void OnEnter()
  {
    base.OnEnter();
    HeroController instance = HeroController.instance;
    this.storeResult.Value = (Object) instance != (Object) null ? instance.gameObject : (GameObject) null;
    this.Finish();
  }
}
