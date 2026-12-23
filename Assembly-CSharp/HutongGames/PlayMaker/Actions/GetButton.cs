// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Gets the pressed state of the specified Button and stores it in a Bool Variable. See Unity Input Manager docs.")]
public class GetButton : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The name of the button. Set in the Unity Input Manager.")]
  public FsmString buttonName;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the result in a bool variable.")]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.buttonName = (FsmString) "Fire1";
    this.storeResult = (FsmBool) null;
    this.everyFrame = true;
  }

  public override void OnEnter()
  {
    this.DoGetButton();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetButton();

  private void DoGetButton() => this.storeResult.Value = Input.GetButton(this.buttonName.Value);
}
