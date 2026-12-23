// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListConcat
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Concat joins two or more arrayList proxy components. if a target is specified, the method use the target store the concatenation, else the ")]
public class ArrayListConcat : ArrayListActions
{
  [ActionSection("Storage")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component to store the concatenation ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [ActionSection("ArrayLists to concatenate")]
  [CompoundArray("ArrayLists", "ArrayList GameObject", "Reference")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the PlayMaker ArrayList Proxy component to copy to")]
  [ObjectType(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault[] arrayListGameObjectTargets;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component to copy to ( necessary if several component coexists on the same GameObject")]
  public FsmString[] referenceTargets;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.arrayListGameObjectTargets = (FsmOwnerDefault[]) null;
    this.referenceTargets = (FsmString[]) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.DoArrayListConcat(this.proxy.arrayList);
    this.Finish();
  }

  public void DoArrayListConcat(ArrayList source)
  {
    if (!this.isProxyValid())
      return;
    for (int index = 0; index < this.arrayListGameObjectTargets.Length; ++index)
    {
      if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.arrayListGameObjectTargets[index]), this.referenceTargets[index].Value) && this.isProxyValid())
      {
        foreach (object array in this.proxy.arrayList)
        {
          source.Add(array);
          Debug.Log((object) ("count " + source.Count.ToString()));
        }
      }
    }
  }
}
