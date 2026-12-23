// Decompiled with JetBrains decompiler
// Type: ConveyorMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ConveyorMovement : MonoBehaviour
{
  private float xSpeed;
  private float ySpeed;
  public bool onConveyor;

  public void OnEnable() => this.onConveyor = false;

  public void StartConveyorMove(float c_xSpeed, float c_ySpeed)
  {
    this.onConveyor = true;
    this.xSpeed = c_xSpeed;
    this.ySpeed = c_ySpeed;
  }

  public void StopConveyorMove() => this.onConveyor = false;

  private void LateUpdate()
  {
    if (!this.onConveyor || (double) this.xSpeed == 0.0)
      return;
    this.transform.position = new Vector3(this.transform.position.x + this.xSpeed * Time.deltaTime, this.transform.position.y, this.transform.position.z);
  }
}
