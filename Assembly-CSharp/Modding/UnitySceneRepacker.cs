// Decompiled with JetBrains decompiler
// Type: Modding.UnitySceneRepacker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.IO;
using System.Runtime.InteropServices;

#nullable disable
namespace Modding;

internal static class UnitySceneRepacker
{
  public static (byte[], RepackStats) Repack(
    string bundleName,
    string gamePath,
    string preloadsJson,
    UnitySceneRepacker.Mode mode)
  {
    byte[] embeddedTypetreeDump = UnitySceneRepacker.GetEmbeddedTypetreeDump();
    IntPtr error;
    int bundleSize;
    IntPtr bundleData;
    RepackStats repackStats;
    UnitySceneRepacker.export(bundleName, gamePath, preloadsJson, out error, out bundleSize, out bundleData, out repackStats, embeddedTypetreeDump, embeddedTypetreeDump.Length, (byte) mode);
    if (error != IntPtr.Zero)
      throw new UnitySceneRepackerException(UnitySceneRepacker.PtrToStringAndFree(error));
    return (UnitySceneRepacker.PtrToByteArrayAndFree(bundleSize, bundleData), repackStats);
  }

  [DllImport("unityscenerepacker", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
  private static extern void export(
    [MarshalAs((UnmanagedType) 0)] string bundleName,
    [MarshalAs((UnmanagedType) 0)] string gameDir,
    [MarshalAs((UnmanagedType) 0)] string preloadJson,
    out IntPtr error,
    out int bundleSize,
    out IntPtr bundleData,
    out RepackStats repackStats,
    byte[] monobehaviourTypetreeExport,
    int monobehaviourTypetreeExportLen,
    byte mode);

  [DllImport("unityscenerepacker", CallingConvention = CallingConvention.Cdecl)]
  private static extern void free_str(IntPtr str);

  [DllImport("unityscenerepacker", CallingConvention = CallingConvention.Cdecl)]
  private static extern void free_array(int len, IntPtr data);

  private static string PtrToStringAndFree(IntPtr ptr)
  {
    if (ptr == IntPtr.Zero)
      return (string) null;
    string stringAnsi = Marshal.PtrToStringAnsi(ptr);
    UnitySceneRepacker.free_str(ptr);
    return stringAnsi;
  }

  private static byte[] PtrToByteArrayAndFree(int size, IntPtr ptr)
  {
    if (ptr == IntPtr.Zero || size == 0)
      return new byte[0];
    byte[] destination = new byte[size];
    Marshal.Copy(ptr, destination, 0, size);
    UnitySceneRepacker.free_array(size, ptr);
    return destination;
  }

  private static byte[] GetEmbeddedTypetreeDump()
  {
    using (Stream manifestResourceStream = typeof (UnitySceneRepacker).Assembly.GetManifestResourceStream("Modding.monobehaviour-typetree-dump.lz4"))
    {
      using (MemoryStream destination = new MemoryStream())
      {
        manifestResourceStream.CopyTo((Stream) destination);
        return destination.ToArray();
      }
    }
  }

  public enum Mode
  {
    SceneBundle,
    AssetBundle,
  }
}
