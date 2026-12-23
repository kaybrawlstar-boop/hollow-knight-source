// Decompiled with JetBrains decompiler
// Type: GetPersistentBoolFromSaveData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class GetPersistentBoolFromSaveData : FsmStateAction
{
  [CheckForComponent(typeof (PersistentBoolItem))]
  public FsmOwnerDefault Target;
  [HideIf("ShouldHideDirect")]
  public FsmString SceneName;
  [HideIf("ShouldHideDirect")]
  public FsmString ID;
  [UIHint(UIHint.Variable)]
  public FsmBool StoreValue;

  public bool ShouldHideDirect()
  {
    if (this.Target.OwnerOption == OwnerDefaultOption.UseOwner)
      return true;
    return this.Target.GameObject != null && (Object) this.Target.GameObject.Value != (Object) null;
  }

  public override void Reset()
  {
    this.Target = new FsmOwnerDefault()
    {
      OwnerOption = OwnerDefaultOption.SpecifyGameObject,
      GameObject = (FsmGameObject) null
    };
    this.SceneName = (FsmString) null;
    this.ID = (FsmString) null;
    this.StoreValue = (FsmBool) null;
  }

  public override void OnEnter()
  {
    GameObject safe = this.Target.GetSafe((FsmStateAction) this);
    string sceneName;
    string id;
    if ((Object) safe != (Object) null)
    {
      PersistentBoolData persistentBoolData = safe.GetComponent<PersistentBoolItem>().persistentBoolData;
      sceneName = persistentBoolData.sceneName;
      id = persistentBoolData.id;
    }
    else
    {
      sceneName = this.SceneName.Value;
      id = this.ID.Value;
    }
    PersistentBoolData myState = SceneData.instance.FindMyState(new PersistentBoolData()
    {
      id = id,
      sceneName = sceneName
    });
    this.StoreValue.Value = myState != null && myState.activated;
    this.Finish();
  }
}
