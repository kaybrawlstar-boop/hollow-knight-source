// Decompiled with JetBrains decompiler
// Type: BuildMetadata
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.IO;
using UnityEngine;

#nullable disable
[Serializable]
public class BuildMetadata
{
  [SerializeField]
  private string branchName;
  [SerializeField]
  private string revision;
  [SerializeField]
  private long commitTime;
  [SerializeField]
  private string machineName;
  [SerializeField]
  private long buildTime;
  private static bool didLoad;
  private static BuildMetadata embedded;
  public const string EmbeddedFileName = "BuildMetadata.json";

  public string BranchName => this.branchName;

  public string Revision => this.revision;

  public DateTime CommitTime => DateTime.FromBinary(this.commitTime);

  public string MachineName => this.machineName;

  public DateTime BuildTime => DateTime.FromBinary(this.buildTime);

  public static BuildMetadata Embedded
  {
    get
    {
      if (!BuildMetadata.didLoad)
      {
        BuildMetadata.didLoad = true;
        try
        {
          BuildMetadata objectToOverwrite = new BuildMetadata();
          JsonUtility.FromJsonOverwrite(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "BuildMetadata.json")), (object) objectToOverwrite);
          BuildMetadata.embedded = objectToOverwrite;
        }
        catch (FileNotFoundException ex)
        {
        }
        catch (Exception ex)
        {
          Debug.LogException((Exception) ex);
        }
      }
      return BuildMetadata.embedded;
    }
  }

  public static BuildMetadata Create(
    string branchName,
    string revision,
    DateTime commitTime,
    string machineName,
    DateTime buildTime)
  {
    return new BuildMetadata()
    {
      branchName = branchName,
      revision = revision,
      commitTime = commitTime.ToBinary(),
      machineName = machineName,
      buildTime = buildTime.ToBinary()
    };
  }
}
