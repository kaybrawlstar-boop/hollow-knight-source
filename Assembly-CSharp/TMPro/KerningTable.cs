// Decompiled with JetBrains decompiler
// Type: TMPro.KerningTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace TMPro;

[Serializable]
public class KerningTable
{
  public List<KerningPair> kerningPairs;

  public KerningTable() => this.kerningPairs = new List<KerningPair>();

  public void AddKerningPair()
  {
    if (this.kerningPairs.Count == 0)
      this.kerningPairs.Add(new KerningPair(0, 0, 0.0f));
    else
      this.kerningPairs.Add(new KerningPair(this.kerningPairs.Last<KerningPair>().AscII_Left, this.kerningPairs.Last<KerningPair>().AscII_Right, this.kerningPairs.Last<KerningPair>().XadvanceOffset));
  }

  public int AddKerningPair(int left, int right, float offset)
  {
    if (this.kerningPairs.FindIndex((Predicate<KerningPair>) (item => item.AscII_Left == left && item.AscII_Right == right)) != -1)
      return -1;
    this.kerningPairs.Add(new KerningPair(left, right, offset));
    return 0;
  }

  public void RemoveKerningPair(int left, int right)
  {
    int index = this.kerningPairs.FindIndex((Predicate<KerningPair>) (item => item.AscII_Left == left && item.AscII_Right == right));
    if (index == -1)
      return;
    this.kerningPairs.RemoveAt(index);
  }

  public void RemoveKerningPair(int index) => this.kerningPairs.RemoveAt(index);

  public void SortKerningPairs()
  {
    if (this.kerningPairs.Count <= 0)
      return;
    this.kerningPairs = this.kerningPairs.OrderBy<KerningPair, int>((Func<KerningPair, int>) (s => s.AscII_Left)).ThenBy<KerningPair, int>((Func<KerningPair, int>) (s => s.AscII_Right)).ToList<KerningPair>();
  }
}
