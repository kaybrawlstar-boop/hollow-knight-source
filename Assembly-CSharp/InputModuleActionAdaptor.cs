// Decompiled with JetBrains decompiler
// Type: InputModuleActionAdaptor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using InControl;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (HollowKnightInputModule))]
public class InputModuleActionAdaptor : MonoBehaviour
{
  private InputHandler inputHandler;
  private HollowKnightInputModule inputModule;

  private void Start()
  {
    this.inputHandler = GameManager.instance.inputHandler;
    this.inputModule = this.GetComponent<HollowKnightInputModule>();
    if ((Object) this.inputHandler != (Object) null && (Object) this.inputModule != (Object) null)
    {
      this.inputModule.MoveAction = this.inputHandler.inputActions.moveVector;
      this.inputModule.SubmitAction = this.inputHandler.inputActions.menuSubmit;
      this.inputModule.CancelAction = this.inputHandler.inputActions.menuCancel;
      this.inputModule.JumpAction = this.inputHandler.inputActions.jump;
      this.inputModule.AttackAction = this.inputHandler.inputActions.attack;
      this.inputModule.CastAction = this.inputHandler.inputActions.cast;
      this.inputModule.MoveAction = this.inputHandler.inputActions.moveVector;
    }
    else
      Debug.LogError((object) "Unable to bind player action set to Input Module.");
  }
}
