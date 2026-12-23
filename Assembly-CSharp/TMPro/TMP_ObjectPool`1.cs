// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_ObjectPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace TMPro;

internal class TMP_ObjectPool<T> where T : new()
{
  private readonly Stack<T> m_Stack = new Stack<T>();
  private readonly UnityAction<T> m_ActionOnGet;
  private readonly UnityAction<T> m_ActionOnRelease;

  public int countAll { get; private set; }

  public int countActive => this.countAll - this.countInactive;

  public int countInactive => this.m_Stack.Count;

  public TMP_ObjectPool(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease)
  {
    this.m_ActionOnGet = actionOnGet;
    this.m_ActionOnRelease = actionOnRelease;
  }

  public T Get()
  {
    T obj;
    if (this.m_Stack.Count == 0)
    {
      obj = new T();
      ++this.countAll;
    }
    else
      obj = this.m_Stack.Pop();
    if (this.m_ActionOnGet != null)
      this.m_ActionOnGet(obj);
    return obj;
  }

  public void Release(T element)
  {
    if (this.m_Stack.Count > 0 && (object) this.m_Stack.Peek() == (object) element)
      Debug.LogError((object) "Internal error. Trying to destroy object that is already released to pool.");
    if (this.m_ActionOnRelease != null)
      this.m_ActionOnRelease(element);
    this.m_Stack.Push(element);
  }
}
