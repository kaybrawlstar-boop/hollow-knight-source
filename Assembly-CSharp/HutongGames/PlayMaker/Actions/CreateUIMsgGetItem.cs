// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.CreateUIMsgGetItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("Hollow Knight")]
[ActionTarget(typeof (GameObject), "gameObject", true)]
[HutongGames.PlayMaker.Tooltip("Creates a Game Object, usually using a Prefab.")]
public class CreateUIMsgGetItem : FsmStateAction
{
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("GameObject to create. Usually a Prefab.")]
  public FsmGameObject gameObject;
  [UIHint(UIHint.Variable)]
  [HutongGames.PlayMaker.Tooltip("Optionally store the created object.")]
  public FsmGameObject storeObject;
  [ObjectType(typeof (Sprite))]
  public FsmObject sprite;

  public override void Reset()
  {
    this.gameObject = (FsmGameObject) null;
    this.storeObject = (FsmGameObject) null;
    FsmObject fsmObject = new FsmObject();
    fsmObject.UseVariable = true;
    this.sprite = fsmObject;
  }

  public override void OnEnter()
  {
    GameObject original = this.gameObject.Value;
    if ((Object) original != (Object) null)
    {
      GameObject gameObject = Object.Instantiate<GameObject>(original, Vector3.zero, Quaternion.identity);
      this.storeObject.Value = gameObject;
      Sprite sprite = this.sprite.Value as Sprite;
      if ((bool) (Object) sprite)
      {
        Transform transform = gameObject.transform.Find("Icon");
        if ((bool) (Object) transform)
        {
          SpriteRenderer component = transform.GetComponent<SpriteRenderer>();
          if ((bool) (Object) component)
            component.sprite = sprite;
        }
      }
    }
    this.Finish();
  }
}
