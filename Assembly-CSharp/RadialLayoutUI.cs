// Decompiled with JetBrains decompiler
// Type: RadialLayoutUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[ExecuteInEditMode]
public class RadialLayoutUI : MonoBehaviour
{
  public float scale = 1f;
  private float oldScale;
  public float radius = 1f;
  private float oldRadius;
  public bool elementOffset = true;
  private bool oldElementOffset;
  public float splitX;
  private float oldSplitX;
  public float splitY;
  private float oldSplitY;
  public bool counterClockwise;
  private bool oldCounterClockwise;
  private bool hasValueChanged;

  private void Update()
  {
    if (!this.HasValueChanged())
      return;
    this.UpdateUI();
  }

  private void OnTransformChildrenChanged() => this.hasValueChanged = true;

  public bool HasValueChanged()
  {
    if (this.hasValueChanged)
    {
      this.hasValueChanged = false;
      return true;
    }
    if ((double) this.scale == (double) this.oldScale && (double) this.radius == (double) this.oldRadius && this.elementOffset == this.oldElementOffset && (double) this.splitX == (double) this.oldSplitX && (double) this.splitY == (double) this.oldSplitY && this.counterClockwise == this.oldCounterClockwise)
      return false;
    this.oldScale = this.scale;
    this.oldRadius = this.radius;
    this.oldElementOffset = this.elementOffset;
    this.oldSplitX = this.splitX;
    this.oldSplitY = this.splitY;
    this.oldCounterClockwise = this.counterClockwise;
    return true;
  }

  public void UpdateUI()
  {
    float num1 = this.radius * this.scale;
    float num2 = this.splitX * this.scale;
    float num3 = this.splitY * this.scale;
    int childCount = this.transform.childCount;
    float num4 = this.elementOffset ? (float) (360.0 / (double) childCount / 2.0) : 0.0f;
    for (int index = 0; index < childCount; ++index)
    {
      Transform child = this.transform.GetChild(index);
      float num5 = (float) ((double) (index + 1) / (double) childCount * 360.0) - num4;
      if (this.counterClockwise)
        num5 = 360f - num5;
      float f = num5 * ((float) Math.PI / 180f);
      Vector3 vector3_1 = new Vector3(num1 * Mathf.Sin(f), num1 * Mathf.Cos(f), 0.0f);
      vector3_1.x += (double) vector3_1.x > 0.0 ? num2 : -num2;
      vector3_1.y += (double) vector3_1.y > 0.0 ? num3 : -num3;
      Vector3 vector3_2 = vector3_1;
      child.localPosition = vector3_2;
    }
  }
}
