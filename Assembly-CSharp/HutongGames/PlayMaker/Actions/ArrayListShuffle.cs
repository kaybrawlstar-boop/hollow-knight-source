// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListShuffle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Shuffle elements from an ArrayList Proxy component")]
public class ArrayListShuffle : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component to shuffle")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component to copy from ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("Optional start Index for the shuffling. Leave it to 0 for no effect")]
  public FsmInt startIndex;
  [HutongGames.PlayMaker.Tooltip("Optional range for the shuffling, starting at the start index if greater than 0. Leave it to 0 for no effect, that is will shuffle the whole array")]
  public FsmInt shufflingRange;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.startIndex = (FsmInt) 0;
    this.shufflingRange = (FsmInt) 0;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoArrayListShuffle(this.proxy.arrayList);
    this.Finish();
  }

  public void DoArrayListShuffle(ArrayList source)
  {
    if (!this.isProxyValid())
      return;
    int num1 = 0;
    int num2 = this.proxy.arrayList.Count - 1;
    if (this.startIndex.Value > 0)
      num1 = Mathf.Min(this.startIndex.Value, num2);
    if (this.shufflingRange.Value > 0)
      num2 = Mathf.Min(this.proxy.arrayList.Count - 1, num1 + this.shufflingRange.Value);
    Debug.Log((object) num1);
    Debug.Log((object) num2);
    for (int index1 = num2; index1 > num1; --index1)
    {
      int index2 = Random.Range(num1, index1 + 1);
      object array = this.proxy.arrayList[index1];
      this.proxy.arrayList[index1] = this.proxy.arrayList[index2];
      this.proxy.arrayList[index2] = array;
    }
  }
}
