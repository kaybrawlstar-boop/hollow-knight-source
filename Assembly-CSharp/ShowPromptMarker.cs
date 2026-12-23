// Decompiled with JetBrains decompiler
// Type: ShowPromptMarker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class ShowPromptMarker : FsmStateAction
{
  public FsmGameObject prefab;
  public FsmString labelName;
  [UIHint(UIHint.Variable)]
  public FsmGameObject spawnPoint;
  [UIHint(UIHint.Variable)]
  public FsmGameObject storeObject;

  public override void Reset()
  {
    this.prefab = new FsmGameObject();
    this.labelName = new FsmString();
    this.spawnPoint = new FsmGameObject();
    this.storeObject = new FsmGameObject();
  }

  public override void OnEnter()
  {
    if ((bool) (Object) this.prefab.Value && (bool) (Object) this.spawnPoint.Value)
    {
      GameObject gameObject;
      if ((bool) (Object) this.storeObject.Value)
      {
        gameObject = this.storeObject.Value;
      }
      else
      {
        gameObject = this.prefab.Value.Spawn();
        this.storeObject.Value = gameObject;
      }
      gameObject.transform.position = this.spawnPoint.Value.transform.position;
      PromptMarker component = gameObject.GetComponent<PromptMarker>();
      if ((bool) (Object) component)
      {
        component.SetLabel(this.labelName.Value);
        component.SetOwner(this.Owner);
        component.Show();
      }
    }
    this.Finish();
  }
}
