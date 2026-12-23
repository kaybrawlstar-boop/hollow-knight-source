// Decompiled with JetBrains decompiler
// Type: ForceCameraAspectLite
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class ForceCameraAspectLite : MonoBehaviour
{
  public Camera sceneCamera;
  private bool viewportChanged;
  private int lastX;
  private int lastY;
  private float scaleAdjust;

  private void Start() => this.AutoScaleViewport();

  private void Update()
  {
    this.viewportChanged = false;
    if (this.lastX != Screen.width)
      this.viewportChanged = true;
    if (this.lastY != Screen.height)
      this.viewportChanged = true;
    if (this.viewportChanged)
      this.AutoScaleViewport();
    this.lastX = Screen.width;
    this.lastY = Screen.height;
  }

  private void AutoScaleViewport()
  {
    float num1 = (float) ((double) Screen.width / (double) Screen.height / 1.7777777910232544);
    float num2 = 1f + this.scaleAdjust;
    Rect rect = this.sceneCamera.rect;
    if ((double) num1 < 1.0)
    {
      rect.width = 1f * num2;
      rect.height = num1 * num2;
      float num3 = (float) ((1.0 - (double) rect.width) / 2.0);
      rect.x = num3;
      float num4 = (float) ((1.0 - (double) rect.height) / 2.0);
      rect.y = num4;
    }
    else
    {
      float num5 = 1f / num1;
      rect.width = num5 * num2;
      rect.height = 1f * num2;
      float num6 = (float) ((1.0 - (double) rect.width) / 2.0);
      rect.x = num6;
      float num7 = (float) ((1.0 - (double) rect.height) / 2.0);
      rect.y = num7;
    }
    this.sceneCamera.rect = rect;
  }
}
