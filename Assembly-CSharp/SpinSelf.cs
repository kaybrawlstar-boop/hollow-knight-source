// Decompiled with JetBrains decompiler
// Type: SpinSelf
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SpinSelf : MonoBehaviour
{
  public float spinFactor = -7.5f;
  private int stepCounter;
  private bool spun;

  private void Start()
  {
    this.transform.localEulerAngles = new Vector3(this.transform.localEulerAngles.x, this.transform.localEulerAngles.y, (float) Random.Range(0, 360));
  }

  private void FixedUpdate()
  {
    if (this.spun)
      return;
    if (this.stepCounter >= 1)
    {
      Rigidbody2D component = this.GetComponent<Rigidbody2D>();
      component.AddTorque(component.velocity.x * this.spinFactor);
      this.spun = true;
    }
    ++this.stepCounter;
  }
}
