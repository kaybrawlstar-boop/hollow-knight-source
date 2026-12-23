// Decompiled with JetBrains decompiler
// Type: TrackTriggerObjects
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class TrackTriggerObjects : MonoBehaviour
{
  [SerializeField]
  private LayerMask ignoreLayers;
  private List<GameObject> insideGameObjects = new List<GameObject>();
  private int layerMask = -1;
  private bool gottenOverlappedColliders;
  private bool subscribed;
  private static readonly Collider2D[] _tempResults = new Collider2D[10];
  private static readonly List<GameObject> _refreshTemp = new List<GameObject>();

  public int InsideCount
  {
    get
    {
      int insideCount = 0;
      foreach (Object insideGameObject in this.insideGameObjects)
      {
        if ((bool) insideGameObject)
          ++insideCount;
      }
      return insideCount;
    }
  }

  private void OnDisable()
  {
    this.insideGameObjects.Clear();
    this.gottenOverlappedColliders = false;
    if (!this.subscribed)
      return;
    HeroController silentInstance = HeroController.SilentInstance;
    if ((bool) (Object) silentInstance)
      silentInstance.heroInPosition -= new HeroController.HeroInPosition(this.OnHeroInPosition);
    this.subscribed = false;
  }

  private void OnEnable()
  {
    if (this.layerMask < 0)
      this.layerMask = Helper.GetCollidingLayerMaskForLayer(this.gameObject.layer);
    HeroController instance = HeroController.instance;
    if ((bool) (Object) instance && !instance.isHeroInPosition)
    {
      HeroController.instance.heroInPosition += new HeroController.HeroInPosition(this.OnHeroInPosition);
      this.subscribed = true;
    }
    else
      this.GetOverlappedColliders();
  }

  private void FixedUpdate()
  {
    for (int index = this.insideGameObjects.Count - 1; index >= 0; --index)
    {
      GameObject insideGameObject = this.insideGameObjects[index];
      if (!(bool) (Object) insideGameObject || !insideGameObject.activeInHierarchy)
        this.insideGameObjects.RemoveAt(index);
    }
  }

  private void OnHeroInPosition(bool forceDirect)
  {
    if (this.subscribed)
    {
      HeroController.instance.heroInPosition -= new HeroController.HeroInPosition(this.OnHeroInPosition);
      this.subscribed = false;
    }
    if (!(bool) (Object) this)
      Debug.LogError((object) "TrackTriggerObjects native Object was destroyed! This should not happen...", (Object) this);
    else
      this.GetOverlappedColliders();
  }

  private void GetOverlappedColliders(bool isRefresh = false)
  {
    if (!this.enabled || !this.gameObject.activeInHierarchy || this.gottenOverlappedColliders && !isRefresh)
      return;
    this.gottenOverlappedColliders = true;
    Collider2D[] components = this.GetComponents<Collider2D>();
    foreach (Collider2D collider2D in components)
    {
      ContactFilter2D contactFilter = new ContactFilter2D()
      {
        useTriggers = true,
        useLayerMask = true,
        layerMask = (LayerMask) this.layerMask
      };
      Collider2D[] tempResults = TrackTriggerObjects._tempResults;
      if (collider2D.OverlapCollider(contactFilter, tempResults) > 0)
      {
        foreach (Collider2D tempResult in TrackTriggerObjects._tempResults)
        {
          if ((bool) (Object) tempResult)
            this.OnTriggerEnter2D(tempResult);
        }
      }
    }
    for (int index = 0; index < TrackTriggerObjects._tempResults.Length; ++index)
      TrackTriggerObjects._tempResults[index] = (Collider2D) null;
    if (!isRefresh)
      return;
    TrackTriggerObjects._refreshTemp.AddRange((IEnumerable<GameObject>) this.insideGameObjects);
    foreach (GameObject gameObject in TrackTriggerObjects._refreshTemp)
    {
      bool flag = false;
      foreach (Component component in components)
      {
        if ((Object) component.gameObject == (Object) gameObject)
        {
          flag = true;
          break;
        }
      }
      if (!flag)
        this.OnExit(gameObject);
    }
    TrackTriggerObjects._refreshTemp.Clear();
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (!this.gottenOverlappedColliders)
      return;
    GameObject gameObject = collision.gameObject;
    if (this.IsIgnored(gameObject) || this.insideGameObjects.Contains(gameObject))
      return;
    this.insideGameObjects.Add(gameObject);
  }

  private void OnTriggerExit2D(Collider2D collision) => this.OnExit(collision.gameObject);

  private void OnExit(GameObject obj) => this.insideGameObjects.Remove(obj);

  private bool IsIgnored(GameObject obj)
  {
    int num = 1 << obj.layer;
    return (this.ignoreLayers.value & num) == num;
  }
}
