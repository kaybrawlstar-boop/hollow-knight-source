// Decompiled with JetBrains decompiler
// Type: PersonalObjectPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class PersonalObjectPool : MonoBehaviour
{
  public StartupPool[] startupPool;
  private GameManager gm;
  private bool createdStartupPools;

  private void Start() => this.CreateStartupPools();

  private void OnEnable()
  {
    this.gm = GameManager.instance;
    this.gm.DestroyPersonalPools += new GameManager.DestroyPooledObjects(this.DestroyMyPooledObjects);
  }

  public void CreateStartupPools()
  {
    if (this.createdStartupPools)
      return;
    this.createdStartupPools = true;
    if (this.startupPool == null || this.startupPool.Length == 0)
      return;
    for (int index = 0; index < this.startupPool.Length; ++index)
      this.CreatePool(this.startupPool[index].prefab, this.startupPool[index].size);
  }

  public void CreatePool(GameObject prefab, int initialPoolSize)
  {
    ObjectPool.CreatePool(prefab, initialPoolSize);
  }

  public void DestroyMyPooledObjects()
  {
    if (this.startupPool != null && this.startupPool.Length != 0)
    {
      for (int index = 0; index < this.startupPool.Length; ++index)
        ObjectPool.DestroyPooled(this.startupPool[index].prefab, this.startupPool[index].size);
    }
    this.gm.DestroyPersonalPools -= new GameManager.DestroyPooledObjects(this.DestroyMyPooledObjects);
  }
}
