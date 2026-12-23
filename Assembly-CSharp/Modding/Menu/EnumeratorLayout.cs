// Decompiled with JetBrains decompiler
// Type: Modding.Menu.EnumeratorLayout
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Modding.Menu;

/// <summary>
/// A layout based on an enumerator to get successive <c>RectPosition</c>s.
/// </summary>
public class EnumeratorLayout : IContentLayout
{
  private IEnumerator<AnchoredPosition> generator;

  /// <summary>
  /// Creates a layout from an <c>IEnumerable</c>.
  /// </summary>
  /// <param name="src">The emumerable object.</param>
  public EnumeratorLayout(IEnumerable<AnchoredPosition> src)
  {
    this.generator = src.GetEnumerator();
  }

  /// <summary>
  /// Creates a layout from an <c>IEnumerator</c>.
  /// </summary>
  /// <param name="generator">The enumerator.</param>
  public EnumeratorLayout(IEnumerator<AnchoredPosition> generator) => this.generator = generator;

  /// <summary>
  /// Modifies a <c>RectTransform</c> to place it based on the next item of the enumerator.
  /// </summary>
  /// <param name="rt">The <c>RectTransform</c> to modify.</param>
  public void ModifyNext(RectTransform rt)
  {
    if (!this.generator.MoveNext())
      return;
    this.generator.Current.Reposition(rt);
  }
}
