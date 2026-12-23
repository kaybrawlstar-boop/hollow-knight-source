// Decompiled with JetBrains decompiler
// Type: InControl.KeyCombo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

#nullable disable
namespace InControl;

public struct KeyCombo
{
  private int includeSize;
  private ulong includeData;
  private int excludeSize;
  private ulong excludeData;
  private static readonly Dictionary<ulong, string> cachedStrings = new Dictionary<ulong, string>();
  private static readonly StringBuilder cachedStringBuilder = new StringBuilder(256 /*0x0100*/);

  public KeyCombo(params Key[] keys)
  {
    this.includeData = 0UL;
    this.includeSize = 0;
    this.excludeData = 0UL;
    this.excludeSize = 0;
    for (int index = 0; index < keys.Length; ++index)
      this.AddInclude(keys[index]);
  }

  private void AddIncludeInt(int key)
  {
    if (this.includeSize == 8)
      return;
    this.includeData |= (ulong) (((long) key & (long) byte.MaxValue) << this.includeSize * 8);
    ++this.includeSize;
  }

  private int GetIncludeInt(int index)
  {
    return (int) ((long) (this.includeData >> index * 8) & (long) byte.MaxValue);
  }

  [Obsolete("Use KeyCombo.AddInclude instead.")]
  public void Add(Key key) => this.AddInclude(key);

  [Obsolete("Use KeyCombo.GetInclude instead.")]
  public Key Get(int index) => this.GetInclude(index);

  public void AddInclude(Key key) => this.AddIncludeInt((int) key);

  public Key GetInclude(int index)
  {
    if (index < 0 || index >= this.includeSize)
      throw new IndexOutOfRangeException($"Index {index.ToString()} is out of the range 0..{this.includeSize.ToString()}");
    return (Key) this.GetIncludeInt(index);
  }

  private void AddExcludeInt(int key)
  {
    if (this.excludeSize == 8)
      return;
    this.excludeData |= (ulong) (((long) key & (long) byte.MaxValue) << this.excludeSize * 8);
    ++this.excludeSize;
  }

  private int GetExcludeInt(int index)
  {
    return (int) ((long) (this.excludeData >> index * 8) & (long) byte.MaxValue);
  }

  public void AddExclude(Key key) => this.AddExcludeInt((int) key);

  public Key GetExclude(int index)
  {
    if (index < 0 || index >= this.excludeSize)
      throw new IndexOutOfRangeException($"Index {index.ToString()} is out of the range 0..{this.excludeSize.ToString()}");
    return (Key) this.GetExcludeInt(index);
  }

  public static KeyCombo With(params Key[] keys) => new KeyCombo(keys);

  public KeyCombo AndNot(params Key[] keys)
  {
    for (int index = 0; index < keys.Length; ++index)
      this.AddExclude(keys[index]);
    return this;
  }

  public void Clear()
  {
    this.includeData = 0UL;
    this.includeSize = 0;
    this.excludeData = 0UL;
    this.excludeSize = 0;
  }

  [Obsolete("Use KeyCombo.IncludeCount instead.")]
  public int Count => this.includeSize;

  public int IncludeCount => this.includeSize;

  public int ExcludeCount => this.excludeSize;

  public bool IsPressed
  {
    get
    {
      if (this.includeSize == 0)
        return false;
      IKeyboardProvider keyboardProvider = InputManager.KeyboardProvider;
      bool isPressed = true;
      for (int index = 0; index < this.includeSize; ++index)
      {
        Key include = this.GetInclude(index);
        isPressed = isPressed && keyboardProvider.GetKeyIsPressed(include);
      }
      for (int index = 0; index < this.excludeSize; ++index)
      {
        Key exclude = this.GetExclude(index);
        if (keyboardProvider.GetKeyIsPressed(exclude))
          return false;
      }
      return isPressed;
    }
  }

  public static KeyCombo Detect(bool modifiersAsKeys)
  {
    KeyCombo keyCombo = new KeyCombo();
    IKeyboardProvider keyboardProvider = InputManager.KeyboardProvider;
    if (modifiersAsKeys)
    {
      for (Key key = Key.LeftShift; key <= Key.RightControl; ++key)
      {
        if (keyboardProvider.GetKeyIsPressed(key))
        {
          keyCombo.AddInclude(key);
          if (key == Key.LeftControl && keyboardProvider.GetKeyIsPressed(Key.RightAlt))
            keyCombo.AddInclude(Key.RightAlt);
          return keyCombo;
        }
      }
    }
    else
    {
      for (Key key = Key.Shift; key <= Key.Control; ++key)
      {
        if (keyboardProvider.GetKeyIsPressed(key))
          keyCombo.AddInclude(key);
      }
    }
    for (Key key = Key.Escape; key <= Key.QuestionMark; ++key)
    {
      if (keyboardProvider.GetKeyIsPressed(key))
      {
        keyCombo.AddInclude(key);
        return keyCombo;
      }
    }
    keyCombo.Clear();
    return keyCombo;
  }

  public override string ToString()
  {
    string str;
    if (!KeyCombo.cachedStrings.TryGetValue(this.includeData, out str))
    {
      KeyCombo.cachedStringBuilder.Clear();
      for (int index = 0; index < this.includeSize; ++index)
      {
        if (index != 0)
          KeyCombo.cachedStringBuilder.Append(" ");
        Key include = this.GetInclude(index);
        KeyCombo.cachedStringBuilder.Append(InputManager.KeyboardProvider.GetNameForKey(include));
      }
      str = KeyCombo.cachedStringBuilder.ToString();
      KeyCombo.cachedStrings[this.includeData] = str;
    }
    return str;
  }

  public static bool operator ==(KeyCombo a, KeyCombo b)
  {
    return (long) a.includeData == (long) b.includeData && (long) a.excludeData == (long) b.excludeData;
  }

  public static bool operator !=(KeyCombo a, KeyCombo b)
  {
    return (long) a.includeData != (long) b.includeData || (long) a.excludeData != (long) b.excludeData;
  }

  public override bool Equals(object other)
  {
    return other is KeyCombo keyCombo && (long) this.includeData == (long) keyCombo.includeData && (long) this.excludeData == (long) keyCombo.excludeData;
  }

  public override int GetHashCode()
  {
    return (17 * 31 /*0x1F*/ + this.includeData.GetHashCode()) * 31 /*0x1F*/ + this.excludeData.GetHashCode();
  }

  internal void Load(BinaryReader reader, ushort dataFormatVersion)
  {
    if (dataFormatVersion != (ushort) 1)
    {
      if (dataFormatVersion != (ushort) 2)
        throw new InControlException("Unknown data format version: " + dataFormatVersion.ToString());
      this.includeSize = reader.ReadInt32();
      this.includeData = reader.ReadUInt64();
      this.excludeSize = reader.ReadInt32();
      this.excludeData = reader.ReadUInt64();
    }
    else
    {
      this.includeSize = reader.ReadInt32();
      this.includeData = reader.ReadUInt64();
    }
  }

  internal void Save(BinaryWriter writer)
  {
    writer.Write(this.includeSize);
    writer.Write(this.includeData);
    writer.Write(this.excludeSize);
    writer.Write(this.excludeData);
  }
}
