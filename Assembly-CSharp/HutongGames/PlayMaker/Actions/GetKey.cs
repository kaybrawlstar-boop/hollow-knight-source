// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.GetKey
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Input)]
[HutongGames.PlayMaker.Tooltip("Gets the pressed state of a Key.")]
public class GetKey : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The key to test.")]
  public KeyCode key;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Store if the key is down (True) or up (False).")]
  public FsmBool storeResult;
  [HutongGames.PlayMaker.Tooltip("Repeat every frame. Useful if you're waiting for a key press/release.")]
  public bool everyFrame;

  public override void Reset()
  {
    this.key = KeyCode.None;
    this.storeResult = (FsmBool) null;
    this.everyFrame = false;
  }

  public override void OnEnter()
  {
    this.DoGetKey();
    if (this.everyFrame)
      return;
    this.Finish();
  }

  public override void OnUpdate() => this.DoGetKey();

  private void DoGetKey() => this.storeResult.Value = Input.GetKey(this.key);
}
