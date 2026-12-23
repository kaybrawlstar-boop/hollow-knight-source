// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiNavigationExplicitGetProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the explicit navigation properties of a Selectable Ugui component. ")]
public class uGuiNavigationExplicitGetProperties : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Selectable))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Selectable ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The down Selectable.")]
  [UIHint(UIHint.Variable)]
  public FsmGameObject selectOnDown;
  [HutongGames.PlayMaker.Tooltip("The up Selectable.")]
  [UIHint(UIHint.Variable)]
  public FsmGameObject selectOnUp;
  [HutongGames.PlayMaker.Tooltip("The left Selectable.")]
  [UIHint(UIHint.Variable)]
  public FsmGameObject selectOnLeft;
  [HutongGames.PlayMaker.Tooltip("The right Selectable.")]
  [UIHint(UIHint.Variable)]
  public FsmGameObject selectOnRight;
  private Selectable _selectable;

  public override void Reset()
  {
    this.gameObject = (FsmOwnerDefault) null;
    this.selectOnDown = (FsmGameObject) null;
    this.selectOnUp = (FsmGameObject) null;
    this.selectOnLeft = (FsmGameObject) null;
    this.selectOnRight = (FsmGameObject) null;
  }

  public override void OnEnter()
  {
    GameObject ownerDefaultTarget = this.Fsm.GetOwnerDefaultTarget(this.gameObject);
    if ((Object) ownerDefaultTarget != (Object) null)
      this._selectable = ownerDefaultTarget.GetComponent<Selectable>();
    this.DoGetValue();
    this.Finish();
  }

  private void DoGetValue()
  {
    if (!((Object) this._selectable != (Object) null))
      return;
    Navigation navigation;
    if (!this.selectOnUp.IsNone)
    {
      FsmGameObject selectOnUp = this.selectOnUp;
      GameObject gameObject;
      if (!((Object) this._selectable.navigation.selectOnUp == (Object) null))
      {
        navigation = this._selectable.navigation;
        gameObject = navigation.selectOnUp.gameObject;
      }
      else
        gameObject = (GameObject) null;
      selectOnUp.Value = gameObject;
    }
    if (!this.selectOnDown.IsNone)
    {
      FsmGameObject selectOnDown = this.selectOnDown;
      navigation = this._selectable.navigation;
      GameObject gameObject;
      if (!((Object) navigation.selectOnDown == (Object) null))
      {
        navigation = this._selectable.navigation;
        gameObject = navigation.selectOnDown.gameObject;
      }
      else
        gameObject = (GameObject) null;
      selectOnDown.Value = gameObject;
    }
    if (!this.selectOnLeft.IsNone)
    {
      FsmGameObject selectOnLeft = this.selectOnLeft;
      navigation = this._selectable.navigation;
      GameObject gameObject;
      if (!((Object) navigation.selectOnLeft == (Object) null))
      {
        navigation = this._selectable.navigation;
        gameObject = navigation.selectOnLeft.gameObject;
      }
      else
        gameObject = (GameObject) null;
      selectOnLeft.Value = gameObject;
    }
    if (this.selectOnRight.IsNone)
      return;
    FsmGameObject selectOnRight = this.selectOnRight;
    navigation = this._selectable.navigation;
    GameObject gameObject1;
    if (!((Object) navigation.selectOnRight == (Object) null))
    {
      navigation = this._selectable.navigation;
      gameObject1 = navigation.selectOnRight.gameObject;
    }
    else
      gameObject1 = (GameObject) null;
    selectOnRight.Value = gameObject1;
  }
}
