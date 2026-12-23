// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.DestroyObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory(ActionCategory.GameObject)]
[HutongGames.PlayMaker.Tooltip("Destroys a Game Object.")]
public class DestroyObject : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("The GameObject to destroy.")]
  public FsmGameObject gameObject;
  [HasFloatSlider(0.0f, 5f)]
  [HutongGames.PlayMaker.Tooltip("Optional delay before destroying the Game Object.")]
  public FsmFloat delay;
  [HutongGames.PlayMaker.Tooltip("Detach children before destroying the Game Object.")]
  public FsmBool detachChildren;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.delay = (FsmFloat) 0.0f;
  }

  public override void OnEnter()
  {
    GameObject gameObject = this.gameObject.Value;
    if ((Object) gameObject != (Object) null)
    {
      if ((double) this.delay.Value <= 0.0)
        Object.Destroy((Object) gameObject);
      else
        Object.Destroy((Object) gameObject, this.delay.Value);
      if (this.detachChildren.Value)
        gameObject.transform.DetachChildren();
    }
    this.Finish();
  }

  public override void OnUpdate()
  {
  }
}
