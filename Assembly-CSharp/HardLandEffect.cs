// Decompiled with JetBrains decompiler
// Type: HardLandEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class HardLandEffect : MonoBehaviour
{
  public GameObject dustObj;
  public GameObject grassObj;
  public GameObject boneObj;
  public GameObject spaObj;
  public GameObject metalObj;
  public GameObject wetObj;
  [Space]
  public GameObject particleRockPrefab;
  public GameObject spatterWhitePrefab;
  private float recycleTime;

  private void OnEnable()
  {
    this.dustObj.SetActive(false);
    this.dustObj.SetActiveChildren(true);
    this.grassObj.SetActive(false);
    this.grassObj.SetActiveChildren(true);
    this.boneObj.SetActive(false);
    this.boneObj.SetActiveChildren(true);
    this.spaObj.SetActive(false);
    this.spaObj.SetActiveChildren(true);
    this.metalObj.SetActive(false);
    this.metalObj.SetActiveChildren(true);
    this.wetObj.SetActive(false);
    this.wetObj.SetActiveChildren(true);
    GameCameras.instance.cameraShakeFSM.SendEvent("AverageShake");
    bool flag = false;
    FlingUtils.Config config;
    switch (GameManager.instance.playerData.GetInt("environmentType"))
    {
      case 0:
        this.dustObj.SetActive(true);
        flag = true;
        break;
      case 1:
        this.grassObj.SetActive(true);
        flag = true;
        break;
      case 2:
        this.boneObj.SetActive(true);
        flag = true;
        break;
      case 3:
        this.spaObj.SetActive(true);
        if ((bool) (Object) this.spatterWhitePrefab)
        {
          config = new FlingUtils.Config();
          config.Prefab = this.spatterWhitePrefab;
          config.AmountMin = 50;
          config.AmountMax = 50;
          config.SpeedMin = 10f;
          config.SpeedMax = 30f;
          config.AngleMin = 85f;
          config.AngleMax = 95f;
          config.OriginVariationX = 1f;
          config.OriginVariationY = 0.0f;
          FlingUtils.SpawnAndFling(config, this.transform, new Vector3(0.0f, -0.9f, 0.0f));
          break;
        }
        break;
      case 4:
        this.metalObj.SetActive(true);
        break;
      case 6:
        this.wetObj.SetActive(true);
        break;
    }
    if (flag && (bool) (Object) this.particleRockPrefab)
    {
      config = new FlingUtils.Config();
      config.Prefab = this.particleRockPrefab;
      config.AmountMin = 2;
      config.AmountMax = 3;
      config.SpeedMin = 12f;
      config.SpeedMax = 15f;
      config.AngleMin = 95f;
      config.AngleMax = 140f;
      FlingUtils.SpawnAndFling(config, this.transform, new Vector3(0.0f, -0.9f, 0.0f));
      config = new FlingUtils.Config();
      config.Prefab = this.particleRockPrefab;
      config.AmountMin = 2;
      config.AmountMax = 3;
      config.SpeedMin = 12f;
      config.SpeedMax = 15f;
      config.AngleMin = 40f;
      config.AngleMax = 85f;
      FlingUtils.SpawnAndFling(config, this.transform, new Vector3(0.0f, -0.9f, 0.0f));
    }
    this.recycleTime = Time.time + 1.5f;
  }

  private void Update()
  {
    if ((double) Time.time <= (double) this.recycleTime)
      return;
    this.gameObject.Recycle();
  }
}
