// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiNavigationExplicitSetProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Sets the explicit navigation properties of a Selectable Ugui component. Note that it will have no effect until Navigation mode is set to 'Explicit'.")]
public class uGuiNavigationExplicitSetProperties : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Selectable))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Selectable ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The down Selectable. Leave to none for no effect")]
  [CheckForComponent(typeof (Selectable))]
  public FsmGameObject selectOnDown;
  [HutongGames.PlayMaker.Tooltip("The up Selectable.  Leave to none for no effect")]
  [CheckForComponent(typeof (Selectable))]
  public FsmGameObject selectOnUp;
  [HutongGames.PlayMaker.Tooltip("The left Selectable.  Leave to none for no effect")]
  [CheckForComponent(typeof (Selectable))]
  public FsmGameObject selectOnLeft;
  [HutongGames.PlayMaker.Tooltip("The right Selectable.  Leave to none for no effect")]
  [CheckForComponent(typeof (Selectable))]
  public FsmGameObject selectOnRight;
  [HutongGames.PlayMaker.Tooltip("Reset when exiting this state.")]
  public FsmBool resetOnExit;
  private Selectable _selectable;
  private Navigation _navigation;
  private Navigation _originalState;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    FsmGameObject fsmGameObject1 = new FsmGameObject();
    fsmGameObject1.UseVariable = true;
    this.selectOnDown = fsmGameObject1;
    FsmGameObject fsmGameObject2 = new FsmGameObject();
    fsmGameObject2.UseVariable = true;
    this.selectOnUp = fsmGameObject2;
    FsmGameObject fsmGameObject3 = new FsmGameObject();
    fsmGameObject3.UseVariable = true;
    this.selectOnLeft = fsmGameObject3;
    FsmGameObject fsmGameObject4 = new FsmGameObject();
    fsmGameObject4.UseVariable = true;
    this.selectOnRight = fsmGameObject4;
    this.resetOnExit = (FsmBool) false;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._selectable = ownerDefaultTarget.GetComponent<Selectable>();
    if ((Object) this._selectable != (Object) null && this.resetOnExit.Value)
      this._originalState = this._selectable.navigation;
    this.DoSetValue();
    this.Finish();
  }

  private void DoSetValue()
  {
    if (!((Object) this._selectable != (Object) null))
      return;
    this._navigation = this._selectable.navigation;
    if (!this.selectOnDown.IsNone)
      this._navigation.selectOnDown = this.GetComponentFromFsmGameObject<Selectable>(this.selectOnDown);
    if (!this.selectOnUp.IsNone)
      this._navigation.selectOnUp = this.GetComponentFromFsmGameObject<Selectable>(this.selectOnUp);
    if (!this.selectOnLeft.IsNone)
      this._navigation.selectOnLeft = this.GetComponentFromFsmGameObject<Selectable>(this.selectOnLeft);
    if (!this.selectOnRight.IsNone)
      this._navigation.selectOnRight = this.GetComponentFromFsmGameObject<Selectable>(this.selectOnRight);
    this._selectable.navigation = this._navigation;
  }

  public override void OnExit()
  {
    if ((Object) this._selectable == (Object) null || !this.resetOnExit.Value)
      return;
    this._navigation = this._selectable.navigation;
    this._navigation.selectOnDown = this._originalState.selectOnDown;
    this._navigation.selectOnLeft = this._originalState.selectOnLeft;
    this._navigation.selectOnRight = this._originalState.selectOnRight;
    this._navigation.selectOnUp = this._originalState.selectOnUp;
    this._selectable.navigation = this._navigation;
  }

  private T GetComponentFromFsmGameObject<T>(FsmGameObject variable) where T : Component
  {
    return (Object) variable.Value != (Object) null ? variable.Value.GetComponent<T>() : default (T);
  }
}
