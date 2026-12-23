// Decompiled with JetBrains decompiler
// Type: SetSpawnJarContents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
[ActionCategory("Hollow Knight")]
public class SetSpawnJarContents : FsmStateAction
{
  [RequiredField]
  [UIHint(UIHint.Variable)]
  public FsmGameObject storedObject;
  public FsmGameObject enemyPrefab;
  public FsmInt enemyHealth;

  public override void Reset()
  {
    this.storedObject = (FsmGameObject) null;
    this.enemyPrefab = (FsmGameObject) null;
    this.enemyHealth = (FsmInt) null;
  }

  public override void OnEnter()
  {
    if ((bool) (Object) this.storedObject.Value)
    {
      SpawnJarControl component = this.storedObject.Value.GetComponent<SpawnJarControl>();
      if ((bool) (Object) component)
        component.SetEnemySpawn(this.enemyPrefab.Value, this.enemyHealth.Value);
    }
    this.Finish();
  }
}
