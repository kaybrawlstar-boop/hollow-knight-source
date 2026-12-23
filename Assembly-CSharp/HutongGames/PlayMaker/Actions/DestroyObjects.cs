// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DestroyObjects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Destroys GameObjects in an array.")]
public class DestroyObjects : FsmStateAction
{
  [RequiredField]
  [ArrayEditor(VariableType.GameObject, "", 0, 0, 65536 /*0x010000*/)]
  [HutongGames.PlayMaker.Tooltip("The GameObjects to destroy.")]
  public FsmArray gameObjects;
  [HasFloatSlider(0.0f, 5f)]
  [HutongGames.PlayMaker.Tooltip("Optional delay before destroying the Game Objects.")]
  public FsmFloat delay;
  [HutongGames.PlayMaker.Tooltip("Detach children before destroying the Game Objects.")]
  public FsmBool detachChildren;

  public override void Reset()
  {
    this.gameObjects = (FsmArray) null;
    this.delay = (FsmFloat) 0.0f;
  }

  public override void OnEnter()
  {
    if (this.gameObjects.Values != null)
    {
      foreach (GameObject gameObject in this.gameObjects.Values)
      {
        if ((Object) gameObject != (Object) null)
        {
          if ((double) this.delay.Value <= 0.0)
            Object.Destroy((Object) gameObject);
          else
            Object.Destroy((Object) gameObject, this.delay.Value);
          if (this.detachChildren.Value)
            gameObject.transform.DetachChildren();
        }
      }
    }
    this.Finish();
  }
}
