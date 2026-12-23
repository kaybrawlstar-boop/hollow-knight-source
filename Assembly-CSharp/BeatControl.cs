// Decompiled with JetBrains decompiler
// Type: BeatControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class BeatControl : MonoBehaviour
{
  public float beatIncrease;
  private float oldBeatValue;

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.B))
      this.beatIncrease += 0.25f;
    if ((double) this.beatIncrease == (double) this.oldBeatValue)
      return;
    this.oldBeatValue = this.beatIncrease;
    Shader.SetGlobalFloat("_BeatSpeedIncrease", this.beatIncrease);
    Shader.SetGlobalFloat("_BeatMagnitudeIncrease", this.beatIncrease);
  }

  private void OnDestroy()
  {
    Shader.SetGlobalFloat("_BeatSpeedIncrease", 0.0f);
    Shader.SetGlobalFloat("_BeatMagnitudeIncrease", 0.0f);
  }
}
