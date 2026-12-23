// Decompiled with JetBrains decompiler
// Type: HazardRespawnMarker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class HazardRespawnMarker : MonoBehaviour
{
  public bool respawnFacingRight;
  private float groundSenseDistance = 3f;
  private Vector2 groundSenseRay = -Vector2.up;
  private Vector2 heroSpawnLocation;
  public bool drawDebugRays;

  private void Awake()
  {
    if ((Object) this.transform.parent != (Object) null && this.transform.parent.name.Contains("top"))
      this.groundSenseDistance = 50f;
    this.heroSpawnLocation = Physics2D.Raycast((Vector2) this.transform.position, this.groundSenseRay, this.groundSenseDistance, 256 /*0x0100*/).point;
  }

  private void Update()
  {
    if (!this.drawDebugRays)
      return;
    Debug.DrawRay(this.transform.position, (Vector3) (this.groundSenseRay * this.groundSenseDistance), Color.green);
    Debug.DrawRay((Vector3) (this.heroSpawnLocation - Vector2.right / 2f), (Vector3) Vector2.right, Color.green);
  }
}
