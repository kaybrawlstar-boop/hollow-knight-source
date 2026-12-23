// Decompiled with JetBrains decompiler
// Type: Turret
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class Turret : MonoBehaviour
{
  public Bullet bulletPrefab;
  public Transform gun;
  public GameObject testPrefab;

  private void Awake()
  {
  }

  private void Update()
  {
    Plane plane = new Plane(Vector3.up, this.transform.position);
    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
    float enter;
    if (plane.Raycast(ray, out enter))
    {
      this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(Vector3.Normalize(ray.GetPoint(enter) - this.transform.position)), 360f * Time.deltaTime);
      if (Input.GetMouseButtonDown(0))
        this.bulletPrefab.Spawn<Bullet>(this.gun.position, this.gun.rotation);
      if (Input.GetMouseButtonDown(1))
        this.testPrefab.Spawn(this.gun.position, this.gun.rotation);
    }
    if (Input.GetKeyDown(KeyCode.Space))
      this.bulletPrefab.DestroyPooled<Bullet>();
    if (!Input.GetKeyDown(KeyCode.Z))
      return;
    this.bulletPrefab.DestroyAll<Bullet>();
  }
}
