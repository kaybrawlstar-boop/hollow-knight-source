// Decompiled with JetBrains decompiler
// Type: GetPreInstantiatedGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class GetPreInstantiatedGameObject : FsmStateAction
{
  [RequiredField]
  public FsmOwnerDefault target;
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmGameObject storeGameObject;

  public override void Reset() => this.target = new FsmOwnerDefault();

  public override void OnEnter()
  {
    GameObject safe = this.target.GetSafe((FsmStateAction) this);
    if ((bool) (Object) safe)
    {
      PreInstantiateGameObject component = safe.GetComponent<PreInstantiateGameObject>();
      if ((bool) (Object) component)
      {
        GameObject instantiatedGameObject = component.InstantiatedGameObject;
        if ((bool) (Object) instantiatedGameObject)
        {
          instantiatedGameObject.SetActive(true);
          this.storeGameObject.Value = instantiatedGameObject;
        }
      }
    }
    this.Finish();
  }
}
