// Decompiled with JetBrains decompiler
// Type: CorpseChunker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class CorpseChunker : Corpse
{
  [Header("Chunker Variables")]
  public GameObject effects;
  public GameObject chunks;

  protected override void LandEffects()
  {
    if ((bool) (Object) this.body)
      this.body.velocity = Vector2.zero;
    this.splatAudioClipTable.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    GlobalPrefabDefaults.Instance.SpawnBlood(this.transform.position, (short) 30, (short) 30, 5f, 30f, 60f, 120f);
    GameCameras objectOfType = Object.FindObjectOfType<GameCameras>();
    if ((bool) (Object) objectOfType)
      objectOfType.cameraShakeFSM.SendEvent("EnemyKillShake");
    if ((bool) (Object) this.effects)
      this.effects.SetActive(true);
    if ((bool) (Object) this.chunks)
    {
      this.chunks.SetActive(true);
      this.chunks.transform.SetParent((Transform) null, true);
      FlingUtils.FlingChildren(new FlingUtils.ChildrenConfig()
      {
        Parent = this.chunks,
        SpeedMin = 15f,
        SpeedMax = 20f,
        AngleMin = 60f,
        AngleMax = 120f,
        OriginVariationX = 0.0f,
        OriginVariationY = 0.0f
      }, this.transform, Vector3.zero);
    }
    this.meshRenderer.enabled = false;
  }
}
