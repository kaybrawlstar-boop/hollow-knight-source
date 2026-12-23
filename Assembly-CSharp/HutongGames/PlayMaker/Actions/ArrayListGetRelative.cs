// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGetRelative
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Gets an item from a PlayMaker ArrayList Proxy component using a base index and a relative increment. This allows you to move to next or previous items granuraly")]
public class ArrayListGetRelative : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("The index base to compute the item to get")]
  public FsmInt baseIndex;
  [HutongGames.PlayMaker.Tooltip("The incremental value from the base index to get the value from. Overshooting the range will loop back on the list.")]
  public FsmInt increment;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  public FsmVar result;
  [HutongGames.PlayMaker.Tooltip("The index of the result")]
  [UIHint(UIHint.Variable)]
  public FsmInt resultIndex;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.baseIndex = (FsmInt) null;
    this.increment = (FsmInt) null;
    this.result = (FsmVar) null;
    this.resultIndex = (FsmInt) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.GetItemAtIncrement();
    this.Finish();
  }

  public void GetItemAtIncrement()
  {
    if (!this.isProxyValid())
      return;
    this.resultIndex.Value = this.baseIndex.Value + this.increment.Value < 0 ? this.proxy.arrayList.Count - Mathf.Abs(this.baseIndex.Value + this.increment.Value) % this.proxy.arrayList.Count : (this.baseIndex.Value + this.increment.Value) % this.proxy.arrayList.Count;
    PlayMakerUtils.ApplyValueToFsmVar(this.Fsm, this.result, this.proxy.arrayList[this.resultIndex.Value]);
  }
}
