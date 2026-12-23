// Decompiled with JetBrains decompiler
// Type: FaceAngleSimple
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class FaceAngleSimple : MonoBehaviour
{
  public float angleOffset;
  public bool everyFrame;
  private Rigidbody2D rb2d;

  private void OnEnable()
  {
    this.rb2d = this.GetComponent<Rigidbody2D>();
    this.DoAngle();
  }

  private void Update()
  {
    if (!this.everyFrame)
      return;
    this.DoAngle();
  }

  private void DoAngle()
  {
    Vector2 velocity = this.rb2d.velocity;
    this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, Mathf.Atan2(velocity.y, velocity.x) * 57.2957764f + this.angleOffset);
  }
}
