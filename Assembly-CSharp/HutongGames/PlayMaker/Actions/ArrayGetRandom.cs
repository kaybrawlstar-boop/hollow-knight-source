// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayGetRandom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Array)]
[HutongGames.PlayMaker.Tooltip("Get a Random item from an Array.")]
public class ArrayGetRandom : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("The Array to use.")]
  public FsmArray array;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the value in a variable.")]
  [MatchElementType("array")]
  public FsmVar storeValue;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame while the state is active.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.array = (FsmArray) null;
    this.storeValue = (FsmVar) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetRandomValue();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetRandomValue();

  private void DoGetRandomValue()
  {
    if (this.storeValue.IsNone)
      return;
    this.storeValue.SetValue(this.array.Get(Random.Range(0, this.array.Length)));
  }
}
