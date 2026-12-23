// Decompiled with JetBrains decompiler
// Type: Modding.Menu.RectTransformData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace Modding.Menu;

/// <summary>
/// A struct to represent the data in a <c>RectTransform</c>.
/// </summary>
public struct RectTransformData
{
  /// <summary>
  /// See <c>RectTransform.sizeDelta</c> in the unity docs.
  /// </summary>
  public Vector2 sizeDelta;
  /// <summary>
  /// See <c>RectTransform.anchorMin</c> in the unity docs.
  /// </summary>
  public Vector2 anchorMin;
  /// <summary>
  /// See <c>RectTransform.anchorMax</c> in the unity docs.
  /// </summary>
  public Vector2 anchorMax;
  /// <summary>
  /// See <c>RectTransform.anchoredPosition</c> in the unity docs.
  /// </summary>
  public Vector2 anchoredPosition;
  /// <summary>
  /// See <c>RectTransform.pivot</c> in the unity docs.
  /// </summary>
  public Vector2 pivot;

  /// <summary>
  /// Creates a <c>RectTransformData</c> from an existing <c>RectTransform</c>.
  /// </summary>
  /// <param name="rt">The source <c>RectTransform</c>.</param>
  /// <returns></returns>
  public RectTransformData(RectTransform rt)
  {
    this.sizeDelta = rt.sizeDelta;
    this.anchorMin = rt.anchorMin;
    this.anchorMax = rt.anchorMax;
    this.anchoredPosition = rt.anchoredPosition;
    this.pivot = rt.pivot;
  }

  /// <summary>
  /// Create a <c>RectTransformData</c> from a <c>RectSize</c> and <c>RectPosition</c>.
  /// </summary>
  /// <param name="size">The size parent-relative</param>
  /// <param name="pos">The anchored position</param>
  /// <returns></returns>
  public static RectTransformData FromSizeAndPos(RelVector2 size, AnchoredPosition pos)
  {
    return pos.GetRepositioned(size.GetBaseTransformData());
  }

  /// <summary>
  /// Apply the data to an existing <c>RectTransform</c>.
  /// </summary>
  /// <param name="rt">The <c>RectTransform</c> to apply the data to.</param>
  public void Apply(RectTransform rt)
  {
    rt.sizeDelta = this.sizeDelta;
    rt.anchorMin = this.anchorMin;
    rt.anchorMax = this.anchorMax;
    rt.anchoredPosition = this.anchoredPosition;
    rt.pivot = this.pivot;
  }

  /// <summary>
  /// Add a <c>RectTransform</c> to a game object based on the data in this struct.
  /// </summary>
  /// <param name="obj">The game object to add the <c>RectTransform</c> to</param>
  /// <returns></returns>
  public RectTransform AddRectTransform(GameObject obj)
  {
    RectTransform rt = obj.AddComponent<RectTransform>();
    this.Apply(rt);
    return rt;
  }

  /// <summary>
  /// Convenience conversion to get the data from a <c>RectTransform</c>.
  /// </summary>
  public static implicit operator RectTransformData(RectTransform r) => new RectTransformData(r);

  /// <summary>
  /// Convert from the <c>RectData</c> struct that CanvasUtil uses.
  /// </summary>
  public static implicit operator RectTransformData(CanvasUtil.RectData r)
  {
    return new RectTransformData()
    {
      sizeDelta = r.RectSizeDelta,
      anchorMin = r.AnchorMin,
      anchorMax = r.AnchorMax,
      anchoredPosition = r.AnchorPosition,
      pivot = r.AnchorPivot
    };
  }

  /// <summary>
  /// Convert to the <c>RectData</c> struct that CanvasUtil uses.
  /// </summary>
  public static implicit operator CanvasUtil.RectData(RectTransformData r)
  {
    return new CanvasUtil.RectData(r.sizeDelta, r.anchoredPosition, r.anchorMin, r.anchorMax, r.pivot);
  }
}
