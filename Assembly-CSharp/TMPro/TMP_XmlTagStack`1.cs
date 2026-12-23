// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_XmlTagStack`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace TMPro;

public struct TMP_XmlTagStack<T>(T[] tagStack)
{
  public T[] itemStack = tagStack;
  public int index = 0;

  public void Clear() => this.index = 0;

  public void SetDefault(T item)
  {
    if (this.itemStack != null && this.itemStack.Length != 0)
    {
      this.itemStack[0] = item;
      this.index = 1;
    }
    else
      Debug.LogError((object) "TextMeshPro itemStack was null or empty!");
  }

  public void Add(T item)
  {
    if (this.index >= this.itemStack.Length)
      return;
    this.itemStack[this.index] = item;
    ++this.index;
  }

  public T Remove()
  {
    --this.index;
    if (this.index > 0)
      return this.itemStack[this.index - 1];
    this.index = 0;
    return this.itemStack[0];
  }

  public T CurrentItem() => this.index > 0 ? this.itemStack[this.index - 1] : this.itemStack[0];

  public T PreviousItem() => this.index > 1 ? this.itemStack[this.index - 2] : this.itemStack[0];
}
