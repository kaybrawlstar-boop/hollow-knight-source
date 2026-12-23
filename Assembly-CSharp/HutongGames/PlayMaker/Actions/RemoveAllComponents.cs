// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.RemoveAllComponents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Remove all components from a GameObject.")]
public class RemoveAllComponents : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to destroy.")]
  public FsmGameObject gameObject;

  public override void Reset() => this.gameObject = (FsmGameObject) null;

  public override void OnEnter()
  {
    GameObject gameObject = this.gameObject.Value;
    if ((Object) gameObject != (Object) null)
    {
      foreach (MonoBehaviour component in gameObject.GetComponents<MonoBehaviour>())
      {
        Debug.Log((object) component.name);
        if (component.name != "Play Maker FSM")
        {
          int num = component.name != "Persistent Bool Item" ? 1 : 0;
        }
      }
    }
    this.Finish();
  }
}
