// Decompiled with JetBrains decompiler
// Type: TMPro.FastAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;

#nullable disable
namespace TMPro;

public class FastAction
{
  private LinkedList<Action> delegates = new LinkedList<Action>();
  private Dictionary<Action, LinkedListNode<Action>> lookup = new Dictionary<Action, LinkedListNode<Action>>();

  public void Add(Action rhs)
  {
    if (this.lookup.ContainsKey(rhs))
      return;
    this.lookup[rhs] = this.delegates.AddLast(rhs);
  }

  public void Remove(Action rhs)
  {
    LinkedListNode<Action> node;
    if (!this.lookup.TryGetValue(rhs, out node))
      return;
    this.lookup.Remove(rhs);
    this.delegates.Remove(node);
  }

  public void Call()
  {
    for (LinkedListNode<Action> linkedListNode = this.delegates.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
      linkedListNode.Value();
  }
}
