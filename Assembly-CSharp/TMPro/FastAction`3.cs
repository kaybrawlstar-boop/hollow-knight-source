// Decompiled with JetBrains decompiler
// Type: TMPro.FastAction`3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;

#nullable disable
namespace TMPro;

public class FastAction<A, B, C>
{
  private LinkedList<Action<A, B, C>> delegates = new LinkedList<Action<A, B, C>>();
  private Dictionary<Action<A, B, C>, LinkedListNode<Action<A, B, C>>> lookup = new Dictionary<Action<A, B, C>, LinkedListNode<Action<A, B, C>>>();

  public void Add(Action<A, B, C> rhs)
  {
    if (this.lookup.ContainsKey(rhs))
      return;
    this.lookup[rhs] = this.delegates.AddLast(rhs);
  }

  public void Remove(Action<A, B, C> rhs)
  {
    LinkedListNode<Action<A, B, C>> node;
    if (!this.lookup.TryGetValue(rhs, out node))
      return;
    this.lookup.Remove(rhs);
    this.delegates.Remove(node);
  }

  public void Call(A a, B b, C c)
  {
    for (LinkedListNode<Action<A, B, C>> linkedListNode = this.delegates.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
      linkedListNode.Value(a, b, c);
  }
}
