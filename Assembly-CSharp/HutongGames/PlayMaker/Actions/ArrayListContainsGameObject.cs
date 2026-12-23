// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListContainsGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Check if a GameObject ( by name and/or tag) is within an arrayList.")]
public class ArrayListContainsGameObject : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [HutongGames.PlayMaker.Tooltip("The name of the GameObject to find in the arrayList. You can leave this empty if you specify a Tag.")]
  public FsmString gameObjectName;
  [UIHint(UIHint.Tag)]
  [HutongGames.PlayMaker.Tooltip("Find a GameObject in this arrayList with this tag. If GameObject Name is specified then both name and Tag must match.")]
  public FsmString withTag;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a GameObject variable.")]
  public FsmGameObject result;
  [UIHint(UIHint.Variable)]
  public FsmInt resultIndex;
  [HutongGames.PlayMaker.Tooltip("Store in a bool wether it contains or not that GameObject")]
  [UIHint(UIHint.Variable)]
  public FsmBool isContained;
  [HutongGames.PlayMaker.Tooltip("Event sent if this arraList contains that GameObject")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent isContainedEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if this arraList does not contains that GameObject")]
  [UIHint(UIHint.FsmEvent)]
  public FsmEvent isNotContainedEvent;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.gameObjectName = (FsmString) null;
    this.result = (FsmGameObject) null;
    this.resultIndex = (FsmInt) null;
    this.isContained = (FsmBool) null;
    this.isContainedEvent = (FsmEvent) null;
    this.isNotContainedEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    if (!this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.Finish();
    int index = this.DoContainsGo();
    if (index >= 0)
    {
      this.isContained.Value = true;
      this.result.Value = (GameObject) this.proxy.arrayList[index];
      this.resultIndex.Value = index;
      this.Fsm.Event(this.isContainedEvent);
    }
    else
    {
      this.isContained.Value = false;
      this.Fsm.Event(this.isNotContainedEvent);
    }
    this.Finish();
  }

  private int DoContainsGo()
  {
    if (!this.isProxyValid())
      return -1;
    int num = 0;
    string str1 = this.gameObjectName.Value;
    string str2 = this.withTag.Value;
    foreach (GameObject array in this.proxy.arrayList)
    {
      if ((Object) array != (Object) null)
      {
        if (str2 == "Untagged" || this.withTag.IsNone)
        {
          if (array.name.Equals(str1))
            return num;
        }
        else if (string.IsNullOrEmpty(str1))
        {
          if (array.tag.Equals(str2))
            return num;
        }
        else if (array.name.Equals(str1) && array.tag.Equals(str2))
          return num;
      }
      ++num;
    }
    return -1;
  }
}
