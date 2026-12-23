// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetMouseButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Gets the pressed state of the specified Mouse Button and stores it in a Bool Variable. See Unity Input Manager doc.")]
public class GetMouseButton : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The mouse button to test.")]
  public MouseButton button;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store the pressed state in a Bool Variable.")]
  public FsmBool storeResult;

  public override void Reset()
  {
    this.button = MouseButton.Left;
    this.storeResult = (FsmBool) null;
  }

  public override void OnEnter()
  {
    this.storeResult.Value = Input.GetMouseButton((int) this.button);
  }

  public override void OnUpdate()
  {
    this.storeResult.Value = Input.GetMouseButton((int) this.button);
  }
}
