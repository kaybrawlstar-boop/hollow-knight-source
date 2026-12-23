// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_Style
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
namespace TMPro;

[Serializable]
public class TMP_Style
{
  [SerializeField]
  private string m_Name;
  [SerializeField]
  private int m_HashCode;
  [SerializeField]
  private string m_OpeningDefinition;
  [SerializeField]
  private string m_ClosingDefinition;
  [SerializeField]
  private int[] m_OpeningTagArray;
  [SerializeField]
  private int[] m_ClosingTagArray;

  public string name
  {
    get => this.m_Name;
    set
    {
      if (!(value != this.m_Name))
        return;
      this.m_Name = value;
    }
  }

  public int hashCode
  {
    get => this.m_HashCode;
    set
    {
      if (value == this.m_HashCode)
        return;
      this.m_HashCode = value;
    }
  }

  public string styleOpeningDefinition => this.m_OpeningDefinition;

  public string styleClosingDefinition => this.m_ClosingDefinition;

  public int[] styleOpeningTagArray => this.m_OpeningTagArray;

  public int[] styleClosingTagArray => this.m_ClosingTagArray;

  public void RefreshStyle()
  {
    this.m_HashCode = TMP_TextUtilities.GetSimpleHashCode(this.m_Name);
    this.m_OpeningTagArray = new int[this.m_OpeningDefinition.Length];
    for (int index = 0; index < this.m_OpeningDefinition.Length; ++index)
      this.m_OpeningTagArray[index] = (int) this.m_OpeningDefinition[index];
    this.m_ClosingTagArray = new int[this.m_ClosingDefinition.Length];
    for (int index = 0; index < this.m_ClosingDefinition.Length; ++index)
      this.m_ClosingTagArray[index] = (int) this.m_ClosingDefinition[index];
  }
}
