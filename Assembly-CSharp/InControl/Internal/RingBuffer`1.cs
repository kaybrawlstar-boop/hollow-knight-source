// Decompiled with JetBrains decompiler
// Type: InControl.Internal.RingBuffer`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace InControl.Internal;

public class RingBuffer<T>
{
  private readonly int size;
  private readonly T[] data;
  private int head;
  private int tail;
  private readonly object sync;

  public RingBuffer(int size)
  {
    if (size <= 0)
      throw new ArgumentException("RingBuffer size must be 1 or greater.");
    this.size = size + 1;
    this.data = new T[this.size];
    this.head = 0;
    this.tail = 0;
    this.sync = new object();
  }

  public void Enqueue(T value)
  {
    lock (this.sync)
    {
      if (this.size > 1)
      {
        this.head = (this.head + 1) % this.size;
        if (this.head == this.tail)
          this.tail = (this.tail + 1) % this.size;
      }
      this.data[this.head] = value;
    }
  }

  public T Dequeue()
  {
    lock (this.sync)
    {
      if (this.size > 1 && this.tail != this.head)
        this.tail = (this.tail + 1) % this.size;
      return this.data[this.tail];
    }
  }
}
