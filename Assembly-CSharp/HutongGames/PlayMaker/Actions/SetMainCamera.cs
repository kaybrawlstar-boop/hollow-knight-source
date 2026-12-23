// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.SetMainCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.Camera)]
[HutongGames.PlayMaker.Tooltip("Sets the Main Camera.")]
public class SetMainCamera : FsmStateAction
{
  [RequiredField]
  [CheckForComponent(typeof (Camera))]
  [HutongGames.PlayMaker.Tooltip("The GameObject to set as the main camera (should have a Camera component).")]
  public FsmGameObject gameObject;

  public override void Reset() => this.gameObject = (FsmGameObject) null;

  public override void OnEnter()
  {
    if ((Object) this.gameObject.Value != (Object) null)
    {
      if ((Object) Camera.main != (Object) null)
        Camera.main.gameObject.tag = "Untagged";
      this.gameObject.Value.tag = "MainCamera";
    }
    this.Finish();
  }
}
