// Decompiled with JetBrains decompiler
// Type: Bullet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class Bullet : MonoBehaviour
{
  public Explosion explosionPrefab;
  public float shootDistance;
  public float shootSpeed;

  private void OnEnable() => this.StartCoroutine((IEnumerator) this.Shoot());

  private void OnDisable() => this.StopAllCoroutines();

  private IEnumerator Shoot()
  {
    float travelledDistance = 0.0f;
    while ((double) travelledDistance < (double) this.shootDistance)
    {
      travelledDistance += this.shootSpeed * Time.deltaTime;
      this.transform.position += this.transform.forward * (this.shootSpeed * Time.deltaTime);
      yield return (object) 0;
    }
    this.explosionPrefab.Spawn<Explosion>(this.transform.position);
    this.gameObject.Recycle();
  }
}
