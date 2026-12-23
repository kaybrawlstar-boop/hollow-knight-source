// Decompiled with JetBrains decompiler
// Type: GrimmEnemyRange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class GrimmEnemyRange : MonoBehaviour
{
  public List<GameObject> enemyList;

  private void OnEnable() => this.ClearEnemyList();

  public bool IsEnemyInRange() => this.enemyList.Count != 0;

  public GameObject GetTarget()
  {
    GameObject target = (GameObject) null;
    float num = 99999f;
    if (this.enemyList.Count > 0)
    {
      for (int index = this.enemyList.Count - 1; index > -1; --index)
      {
        if ((Object) this.enemyList[index] == (Object) null || !this.enemyList[index].activeSelf)
          this.enemyList.RemoveAt(index);
      }
      foreach (GameObject enemy in this.enemyList)
      {
        if (!(bool) Physics2D.Linecast((Vector2) this.transform.position, (Vector2) enemy.transform.position, 256 /*0x0100*/))
        {
          float sqrMagnitude = (this.transform.position - enemy.transform.position).sqrMagnitude;
          if ((double) sqrMagnitude < (double) num)
          {
            target = enemy;
            num = sqrMagnitude;
          }
        }
      }
    }
    return target;
  }

  private void OnTriggerEnter2D(Collider2D otherCollider)
  {
    this.enemyList.Add(otherCollider.gameObject);
  }

  private void OnTriggerExit2D(Collider2D otherCollider)
  {
    this.enemyList.Remove(otherCollider.gameObject);
  }

  public void ClearEnemyList() => this.enemyList.Clear();
}
