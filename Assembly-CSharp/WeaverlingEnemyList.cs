// Decompiled with JetBrains decompiler
// Type: WeaverlingEnemyList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class WeaverlingEnemyList : MonoBehaviour
{
  public List<GameObject> enemyList;

  private void OnEnable() => this.enemyList.Clear();

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    this.enemyList.Add(otherCollider.gameObject);
  }

  private void OnTriggerExit2D(Collider2D otherCollider)
  {
    this.enemyList.Remove(otherCollider.gameObject);
  }

  public GameObject GetTarget()
  {
    return this.enemyList.Count > 0 ? this.enemyList[Random.Range(0, this.enemyList.Count)] : (GameObject) null;
  }

  [ActionCategory("Hollow Knight")]
  public class GetEnemyTarget : FsmStateAction
  {
    [UIHint(UIHint.Variable)]
    public FsmOwnerDefault listHolder;
    public FsmGameObject storeTarget;

    public override void Reset()
    {
      this.listHolder = new FsmOwnerDefault();
      this.storeTarget = new FsmGameObject();
    }

    public override void OnEnter()
    {
      GameObject gameObject = this.listHolder.OwnerOption == OwnerDefaultOption.UseOwner ? this.Owner : this.listHolder.GameObject.Value;
      if ((Object) gameObject != (Object) null)
      {
        WeaverlingEnemyList component = gameObject.GetComponent<WeaverlingEnemyList>();
        if ((Object) component != (Object) null)
          this.storeTarget.Value = component.GetTarget();
      }
      this.Finish();
    }
  }
}
