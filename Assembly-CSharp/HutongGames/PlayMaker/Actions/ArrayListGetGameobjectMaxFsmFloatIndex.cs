// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ArrayListGetGameobjectMaxFsmFloatIndex
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Returns the Gameobject within an arrayList which have the max float value in its FSM")]
public class ArrayListGetGameobjectMaxFsmFloatIndex : ArrayListActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The gameObject with the PlayMaker ArrayList Proxy component")]
  [CheckForComponent(typeof (PlayMakerArrayListProxy))]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component ( necessary if several component coexists on the same GameObject")]
  public FsmString reference;
  [UIHint(UIHint.FsmName)]
  [HutongGames.PlayMaker.Tooltip("Optional name of FSM on Game Object")]
  public FsmString fsmName;
  [RequiredField]
  [UIHint(UIHint.FsmFloat)]
  public FsmString variableName;
  public bool everyframe;
  [ActionSection("Result")]
  [UIHint(UIHint.Variable)]
  public FsmFloat storeMaxValue;
  [UIHint(UIHint.Variable)]
  public FsmGameObject maxGameObject;
  [UIHint(UIHint.Variable)]
  public FsmInt maxIndex;
  private GameObject goLastFrame;
  private PlayMakerFSM fsm;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.reference = (FsmString) null;
    this.maxGameObject = (FsmGameObject) null;
    this.maxIndex = (FsmInt) null;
    this.everyframe = true;
    this.fsmName = (FsmString) "";
    this.storeMaxValue = (FsmFloat) null;
  }

  public override void OnEnter()
  {
    if (!this.SetUpArrayListProxyPointer(this.Fsm.GetOwnerDefaultTarget(this.gameObject), this.reference.Value))
      this.Finish();
    this.DoFindMaxGo();
    if (this.everyframe)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoFindMaxGo();

  private void DoFindMaxGo()
  {
    float num1 = 0.0f;
    if (this.storeMaxValue.IsNone || !this.isProxyValid())
      return;
    int num2 = 0;
    foreach (GameObject array in this.proxy.arrayList)
    {
      if ((Object) array != (Object) null)
      {
        this.fsm = ActionHelpers.GetGameObjectFsm(array, this.fsmName.Value);
        if ((Object) this.fsm == (Object) null)
          break;
        FsmFloat fsmFloat = this.fsm.FsmVariables.GetFsmFloat(this.variableName.Value);
        if (fsmFloat == null)
          break;
        if ((double) fsmFloat.Value > (double) num1)
        {
          this.storeMaxValue.Value = fsmFloat.Value;
          num1 = fsmFloat.Value;
          this.maxGameObject.Value = array;
          this.maxIndex.Value = num2;
        }
      }
      ++num2;
    }
  }
}
