// Decompiled with JetBrains decompiler
// Type: Helper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

#nullable disable
public static class Helper
{
  private static RaycastHit2D[] rayHitStore;

  public static int GetCollidingLayerMaskForLayer(int layer)
  {
    int layerMaskForLayer = 0;
    for (int layer2 = 0; layer2 < 32 /*0x20*/; ++layer2)
    {
      if (!Physics2D.GetIgnoreLayerCollision(layer, layer2))
        layerMaskForLayer |= 1 << layer2;
    }
    return layerMaskForLayer;
  }

  public static float GetReflectedAngle(float angle, bool reflectHorizontal, bool reflectVertical)
  {
    if (reflectHorizontal)
      angle = 180f - angle;
    if (reflectVertical)
      angle = -angle;
    while ((double) angle > 360.0)
      angle -= 360f;
    while ((double) angle < -360.0)
      angle += 360f;
    return angle;
  }

  public static Vector3 GetRandomVector3InRange(Vector3 min, Vector3 max)
  {
    double x = (double) min.x != (double) max.x ? (double) UnityEngine.Random.Range(min.x, max.x) : (double) min.x;
    float num1 = (double) min.y != (double) max.y ? UnityEngine.Random.Range(min.y, max.y) : min.y;
    float num2 = (double) min.z != (double) max.z ? UnityEngine.Random.Range(min.z, max.z) : min.z;
    double y = (double) num1;
    double z = (double) num2;
    return new Vector3((float) x, (float) y, (float) z);
  }

  public static Vector2 GetRandomVector2InRange(Vector2 min, Vector2 max)
  {
    return new Vector2((double) min.x != (double) max.x ? UnityEngine.Random.Range(min.x, max.x) : min.x, (double) min.y != (double) max.y ? UnityEngine.Random.Range(min.y, max.y) : min.y);
  }

  public static bool IsRayHittingNoTriggers(
    Vector2 origin,
    Vector2 direction,
    float length,
    int layerMask,
    out RaycastHit2D closestHit)
  {
    if (Helper.rayHitStore == null)
      Helper.rayHitStore = new RaycastHit2D[10];
    int num = Physics2D.RaycastNonAlloc(origin, direction, Helper.rayHitStore, length, layerMask);
    bool flag = false;
    closestHit = new RaycastHit2D();
    for (int index = 0; index < num; ++index)
    {
      RaycastHit2D raycastHit2D = Helper.rayHitStore[index];
      Collider2D collider = raycastHit2D.collider;
      if ((bool) (UnityEngine.Object) collider && !collider.isTrigger)
      {
        if (!flag || (double) raycastHit2D.distance < (double) closestHit.distance)
          closestHit = raycastHit2D;
        flag = true;
      }
      Helper.rayHitStore[index] = new RaycastHit2D();
    }
    return flag;
  }

  public static bool IsRayHittingNoTriggers(
    Vector2 origin,
    Vector2 direction,
    float length,
    int layerMask)
  {
    return Helper.IsRayHittingNoTriggers(origin, direction, length, layerMask, out RaycastHit2D _);
  }

  public static string CombinePaths(string path1, params string[] paths)
  {
    if (path1 == null)
      throw new ArgumentNullException(nameof (path1));
    if (paths == null)
      throw new ArgumentNullException(nameof (paths));
    return ((IEnumerable<string>) paths).Aggregate<string, string>(path1, (Func<string, string, string>) ((acc, p) => Path.Combine(acc, p)));
  }

  public static bool FileOrFolderExists(string path) => File.Exists(path) || Directory.Exists(path);

  public static void DeleteFileOrFolder(string path)
  {
    if ((File.GetAttributes(path) & FileAttributes.Directory) == FileAttributes.Directory)
      Directory.Delete(path, true);
    else
      File.Delete(path);
  }

  public static void CopyFileOrFolder(string src, string dest)
  {
    if ((File.GetAttributes(src) & FileAttributes.Directory) == FileAttributes.Directory)
      Helper.DeepCopy(new DirectoryInfo(src), Directory.Exists(dest) ? new DirectoryInfo(dest) : Directory.CreateDirectory(dest));
    else
      File.Copy(src, dest);
  }

  public static void DeepCopy(DirectoryInfo source, DirectoryInfo target)
  {
    foreach (DirectoryInfo directory in source.GetDirectories())
      Helper.DeepCopy(directory, target.CreateSubdirectory(directory.Name));
    foreach (FileInfo file in source.GetFiles())
      file.CopyTo(Path.Combine(target.FullName, file.Name));
  }

  public static void MoveFileOrFolder(string src, string dest)
  {
    if ((File.GetAttributes(src) & FileAttributes.Directory) == FileAttributes.Directory)
      Directory.Move(src, dest);
    else
      File.Copy(src, dest);
  }

  public static bool CheckMatchingSearchFilter(string text, string filter)
  {
    text = text.ToLower();
    filter = filter.ToLower().Replace('_', ' ');
    return ((IEnumerable<string>) filter.Split(' ')).All<string>((Func<string, bool>) (f => text.Contains(f)));
  }

  public static string ParseSearchString(string original)
  {
    return string.IsNullOrEmpty(original) ? (string) null : original.Trim().ToLower().Replace(" ", "");
  }
}
