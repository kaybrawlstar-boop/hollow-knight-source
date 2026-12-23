// Decompiled with JetBrains decompiler
// Type: SimpleRock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using GlobalEnums;
using UnityEngine;

#nullable disable
public class SimpleRock : MonoBehaviour
{
  private int stepCounter;
  private bool spun;
  private Rigidbody2D rb;
  private float setZ;

  private void Start()
  {
    this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, (float) Random.Range(0, 360));
    this.rb = this.GetComponent<Rigidbody2D>();
    this.setZ = Random.Range(this.transform.position.z, this.transform.position.z + 0.0009999f);
    this.transform.SetPositionZ(this.setZ);
  }

  private void FixedUpdate()
  {
    if (this.spun)
      return;
    if (this.stepCounter >= 1)
    {
      this.rb.AddTorque(this.rb.velocity.x * -7.5f);
      this.spun = true;
    }
    else
      ++this.stepCounter;
  }

  private void OnTriggerEnter(Collider other)
  {
    switch ((PhysLayers) other.gameObject.layer)
    {
      case PhysLayers.ENEMIES:
      case PhysLayers.HERO_BOX:
        this.rb.AddForce(new Vector2(Random.Range(-100f, 100f), Random.Range(-0.0f, 40f)));
        this.rb.AddTorque(Random.Range(-50f, 50f));
        break;
    }
  }
}
