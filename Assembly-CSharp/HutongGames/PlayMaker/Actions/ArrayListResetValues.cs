// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListResetValues
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[Tooltip("Sets all element to to a given value of a PlayMaker ArrayList Proxy component")]
public class ArrayListResetValues : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [Tooltip("The value to reset all the arrayList with")]
  public FsmVar resetValue;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.resetValue = (FsmVar) null;
  }

  public override void OnEnter()
  {
    if (this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.ResetArrayList();
    this.Finish();
  }

  public void ResetArrayList()
  {
    if (!this.isProxyValid())
      return;
    object valueFromFsmVar = PlayMakerUtils.GetValueFromFsmVar(this.Fsm, this.resetValue);
    for (int index = 0; index < this.proxy.arrayList.Count; ++index)
      this.proxy.arrayList[index] = valueFromFsmVar;
  }
}
