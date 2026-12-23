// Decompiled with JetBrains decompiler
// Type: SpinSelfSimple
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SpinSelfSimple : MonoBehaviour
{
  public bool randomStartRotation;
  public float spinFactor;
  public bool waitForCall;
  public Rigidbody2D rb;
  private bool timing;
  private float timer;

  private void Update()
  {
    if (!this.timing || this.waitForCall)
      return;
    if ((double) this.timer > 0.0)
    {
      this.timer -= Time.deltaTime;
    }
    else
    {
      this.timing = false;
      this.DoSpin();
    }
  }

  private void OnEnable()
  {
    if ((Object) this.rb == (Object) null)
      this.rb = this.GetComponent<Rigidbody2D>();
    if (this.randomStartRotation)
      this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, Random.Range(0.0f, 360f));
    this.timing = true;
    this.timer = 0.01f;
  }

  public void DoSpin()
  {
    this.rb.AddTorque((float) -((double) this.rb.velocity.x * (double) this.spinFactor), ForceMode2D.Force);
  }
}
