// Decompiled with JetBrains decompiler
// Type: InControl.VersionInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.Text.RegularExpressions;
using UnityEngine;

#nullable disable
namespace InControl;

[Serializable]
public struct VersionInfo(int major, int minor, int patch, int build) : IComparable<VersionInfo>
{
  [SerializeField]
  private int major = major;
  [SerializeField]
  private int minor = minor;
  [SerializeField]
  private int patch = patch;
  [SerializeField]
  private int build = build;

  public static VersionInfo InControlVersion()
  {
    return new VersionInfo()
    {
      major = 1,
      minor = 8,
      patch = 4,
      build = 9364
    };
  }

  public static VersionInfo UnityVersion()
  {
    Match match = Regex.Match(Application.unityVersion, "^(\\d+)\\.(\\d+)\\.(\\d+)[a-zA-Z](\\d+)");
    return new VersionInfo()
    {
      major = Convert.ToInt32(match.Groups[1].Value),
      minor = Convert.ToInt32(match.Groups[2].Value),
      patch = Convert.ToInt32(match.Groups[3].Value),
      build = Convert.ToInt32(match.Groups[4].Value)
    };
  }

  public static VersionInfo Min
  {
    get => new VersionInfo(int.MinValue, int.MinValue, int.MinValue, int.MinValue);
  }

  public static VersionInfo Max
  {
    get => new VersionInfo(int.MaxValue, int.MaxValue, int.MaxValue, int.MaxValue);
  }

  public VersionInfo Next => new VersionInfo(this.major, this.minor, this.patch, this.build + 1);

  public int Build => this.build;

  public int CompareTo(VersionInfo other)
  {
    if (this.major < other.major)
      return -1;
    if (this.major > other.major)
      return 1;
    if (this.minor < other.minor)
      return -1;
    if (this.minor > other.minor)
      return 1;
    if (this.patch < other.patch)
      return -1;
    if (this.patch > other.patch)
      return 1;
    if (this.build < other.build)
      return -1;
    return this.build > other.build ? 1 : 0;
  }

  public static bool operator ==(VersionInfo a, VersionInfo b) => a.CompareTo(b) == 0;

  public static bool operator !=(VersionInfo a, VersionInfo b) => a.CompareTo(b) != 0;

  public static bool operator <=(VersionInfo a, VersionInfo b) => a.CompareTo(b) <= 0;

  public static bool operator >=(VersionInfo a, VersionInfo b) => a.CompareTo(b) >= 0;

  public static bool operator <(VersionInfo a, VersionInfo b) => a.CompareTo(b) < 0;

  public static bool operator >(VersionInfo a, VersionInfo b) => a.CompareTo(b) > 0;

  public override bool Equals(object other)
  {
    return other is VersionInfo versionInfo && this == versionInfo;
  }

  public override int GetHashCode()
  {
    return this.major.GetHashCode() ^ this.minor.GetHashCode() ^ this.patch.GetHashCode() ^ this.build.GetHashCode();
  }

  public override string ToString()
  {
    if (this.build == 0)
      return $"{this.major}.{this.minor}.{this.patch}";
    return $"{this.major}.{this.minor}.{this.patch} build {this.build}";
  }

  public string ToShortString()
  {
    if (this.build == 0)
      return $"{this.major}.{this.minor}.{this.patch}";
    return $"{this.major}.{this.minor}.{this.patch}b{this.build}";
  }
}
