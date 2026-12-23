// Decompiled with JetBrains decompiler
// Type: InControl.MarshalUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace InControl;

public static class MarshalUtility
{
  private static int[] buffer = new int[32 /*0x20*/];

  public static void Copy(IntPtr source, uint[] destination, int length)
  {
    Utility.ArrayExpand<int>(ref MarshalUtility.buffer, length);
    Marshal.Copy(source, MarshalUtility.buffer, 0, length);
    Buffer.BlockCopy((Array) MarshalUtility.buffer, 0, (Array) destination, 0, 4 * length);
  }
}
