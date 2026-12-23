// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.uGuiNavigationGetMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("uGui")]
[HutongGames.PlayMaker.Tooltip("Gets the navigation mode of a Selectable Ugui component.")]
public class uGuiNavigationGetMode : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Selectable))]
  [HutongGames.PlayMaker.Tooltip("The GameObject with the Selectable ui component.")]
  public FsmOwnerDefault gameObject;
  [HutongGames.PlayMaker.Tooltip("The navigation mode value")]
  public FsmString navigationMode;
  [HutongGames.PlayMaker.Tooltip("Event sent if transition is ColorTint")]
  public FsmEvent automaticEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if transition is ColorTint")]
  public FsmEvent horizontalEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if transition is SpriteSwap")]
  public FsmEvent verticalEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if transition is Animation")]
  public FsmEvent explicitEvent;
  [HutongGames.PlayMaker.Tooltip("Event sent if transition is none")]
  public FsmEvent noNavigationEvent;
  private Selectable _selectable;
  private Selectable.Transition _originalTransition;

  public override void Reset() => this.gameObject = (FsmOwnerDefault) null;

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
    if ((Object) this._selectable == (Object) null)
      return;
    FsmString navigationMode = this.navigationMode;
    Navigation navigation1 = this._selectable.navigation;
    string str = navigation1.mode.ToString();
    navigationMode.Value = str;
    navigation1 = this._selectable.navigation;
    if (navigation1.mode == Navigation.Mode.None)
    {
      this.Fsm.Event(this.noNavigationEvent);
    }
    else
    {
      Navigation navigation2 = this._selectable.navigation;
      if (navigation2.mode == Navigation.Mode.Automatic)
      {
        this.Fsm.Event(this.automaticEvent);
      }
      else
      {
        navigation2 = this._selectable.navigation;
        if (navigation2.mode == Navigation.Mode.Vertical)
        {
          this.Fsm.Event(this.verticalEvent);
        }
        else
        {
          navigation2 = this._selectable.navigation;
          if (navigation2.mode == Navigation.Mode.Horizontal)
          {
            this.Fsm.Event(this.horizontalEvent);
          }
          else
          {
            navigation2 = this._selectable.navigation;
            if (navigation2.mode != Navigation.Mode.Explicit)
              return;
            this.Fsm.Event(this.explicitEvent);
          }
        }
      }
    }
  }
}
