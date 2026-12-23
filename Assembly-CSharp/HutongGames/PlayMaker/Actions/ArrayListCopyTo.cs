// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListCopyTo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Copy elements from one PlayMaker ArrayList Proxy component to another")]
public class ArrayListCopyTo : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component to copy from")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component to copy from ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("Result")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component to copy to")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObjectTarget;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component to copy to ( necessary if several component coexists on the same GameObject")]
  public FsmString referenceTarget;
  [HutongGames.PlayMaker.Tooltip("Optional start index to copy from the source, if not set, starts from the beginning")]
  public FsmInt startIndex;
  [HutongGames.PlayMaker.Tooltip("Optional amount of elements to copy, If not set, will copy all from start index.")]
  public FsmInt count;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.gameObjectTarget = (FsmOwnerDefault) null;
    this.referenceTarget = (FsmString) null;
    FsmInt fsmInt1 = new FsmInt();
    fsmInt1.UseVariable = true;
    this.startIndex = fsmInt1;
    FsmInt fsmInt2 = new FsmInt();
    fsmInt2.UseVariable = true;
    this.count = fsmInt2;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoArrayListCopyTo(this.proxy.arrayList);
    this.Finish();
  }

  public void DoArrayListCopyTo(ArrayList source)
  {
    if (!this.isProxyValid() || !this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObjectTarget), this.referenceTarget.Value) || !this.isProxyValid())
      return;
    int num1 = this.startIndex.Value;
    int count1 = source.Count;
    int count2 = source.Count;
    if (!this.count.IsNone)
      count2 = this.count.Value;
    if (num1 < 0 || num1 >= source.Count)
      this.LogError("start index out of range");
    else if (this.count.Value < 0)
    {
      this.LogError("count can not be negative");
    }
    else
    {
      int num2 = Mathf.Min(num1 + count2, source.Count);
      for (int index = num1; index < num2; ++index)
        this.proxy.arrayList.Add(source[index]);
    }
  }
}
