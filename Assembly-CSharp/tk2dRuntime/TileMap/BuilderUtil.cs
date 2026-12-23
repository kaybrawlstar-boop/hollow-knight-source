// Decompiled with JetBrains decompiler
// Type: tk2dRuntime.TileMap.BuilderUtil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace tk2dRuntime.TileMap;

public static class BuilderUtil
{
  private static List<int> TilePrefabsX;
  private static List<int> TilePrefabsY;
  private static List<int> TilePrefabsLayer;
  private static List<GameObject> TilePrefabsInstance;
  private const int tileMask = 16777215 /*0xFFFFFF*/;

  public static bool InitDataStore(tk2dTileMap tileMap)
  {
    bool flag1 = false;
    int numLayers = tileMap.data.NumLayers;
    if (tileMap.Layers == null)
    {
      tileMap.Layers = new Layer[numLayers];
      for (int index = 0; index < numLayers; ++index)
        tileMap.Layers[index] = new Layer(tileMap.data.Layers[index].hash, tileMap.width, tileMap.height, tileMap.partitionSizeX, tileMap.partitionSizeY);
      flag1 = true;
    }
    else
    {
      Layer[] layerArray = new Layer[numLayers];
      for (int index1 = 0; index1 < numLayers; ++index1)
      {
        LayerInfo layer = tileMap.data.Layers[index1];
        bool flag2 = false;
        for (int index2 = 0; index2 < tileMap.Layers.Length; ++index2)
        {
          if (tileMap.Layers[index2].hash == layer.hash)
          {
            layerArray[index1] = tileMap.Layers[index2];
            flag2 = true;
            break;
          }
        }
        if (!flag2)
          layerArray[index1] = new Layer(layer.hash, tileMap.width, tileMap.height, tileMap.partitionSizeX, tileMap.partitionSizeY);
      }
      int num1 = 0;
      foreach (Layer layer in layerArray)
      {
        if (!layer.IsEmpty)
          ++num1;
      }
      int num2 = 0;
      foreach (Layer layer in tileMap.Layers)
      {
        if (!layer.IsEmpty)
          ++num2;
      }
      if (num1 != num2)
        flag1 = true;
      tileMap.Layers = layerArray;
    }
    if (tileMap.ColorChannel == null)
      tileMap.ColorChannel = new ColorChannel(tileMap.width, tileMap.height, tileMap.partitionSizeX, tileMap.partitionSizeY);
    return flag1;
  }

  private static GameObject GetExistingTilePrefabInstance(
    tk2dTileMap tileMap,
    int tileX,
    int tileY,
    int tileLayer)
  {
    int prefabsListCount = tileMap.GetTilePrefabsListCount();
    for (int index = 0; index < prefabsListCount; ++index)
    {
      int x;
      int y;
      int layer;
      GameObject instance;
      tileMap.GetTilePrefabsListItem(index, out x, out y, out layer, out instance);
      if (x == tileX && y == tileY && layer == tileLayer)
        return instance;
    }
    return (GameObject) null;
  }

  public static void SpawnPrefabsForChunk(
    tk2dTileMap tileMap,
    SpriteChunk chunk,
    int baseX,
    int baseY,
    int layer,
    int[] prefabCounts)
  {
    int[] spriteIds = chunk.spriteIds;
    GameObject[] tilePrefabs = tileMap.data.tilePrefabs;
    Vector3 tileSize = tileMap.data.tileSize;
    Transform transform = chunk.gameObject.transform;
    float x = 0.0f;
    float y = 0.0f;
    tileMap.data.GetTileOffset(out x, out y);
    for (int index1 = 0; index1 < tileMap.partitionSizeY; ++index1)
    {
      float num = (float) (baseY + index1 & 1) * x;
      for (int index2 = 0; index2 < tileMap.partitionSizeX; ++index2)
      {
        int tileFromRawTile = BuilderUtil.GetTileFromRawTile(spriteIds[index1 * tileMap.partitionSizeX + index2]);
        if (tileFromRawTile >= 0 && tileFromRawTile < tilePrefabs.Length)
        {
          Object original = (Object) tilePrefabs[tileFromRawTile];
          if (original != (Object) null)
          {
            ++prefabCounts[tileFromRawTile];
            GameObject gameObject1 = BuilderUtil.GetExistingTilePrefabInstance(tileMap, baseX + index2, baseY + index1, layer);
            bool flag1 = (Object) gameObject1 != (Object) null;
            if ((Object) gameObject1 == (Object) null)
              gameObject1 = Object.Instantiate(original, Vector3.zero, Quaternion.identity) as GameObject;
            if ((Object) gameObject1 != (Object) null)
            {
              GameObject gameObject2 = original as GameObject;
              Vector3 vector3 = new Vector3(tileSize.x * ((float) index2 + num), tileSize.y * (float) index1, 0.0f);
              bool flag2 = false;
              TileInfo tileInfoForSprite = tileMap.data.GetTileInfoForSprite(tileFromRawTile);
              if (tileInfoForSprite != null)
                flag2 = tileInfoForSprite.enablePrefabOffset;
              if (flag2 && (Object) gameObject2 != (Object) null)
                vector3 += gameObject2.transform.position;
              if (!flag1)
                gameObject1.name = $"{original.name} {prefabCounts[tileFromRawTile].ToString()}";
              tk2dUtil.SetTransformParent(gameObject1.transform, transform);
              gameObject1.transform.localPosition = vector3;
              BuilderUtil.TilePrefabsX.Add(baseX + index2);
              BuilderUtil.TilePrefabsY.Add(baseY + index1);
              BuilderUtil.TilePrefabsLayer.Add(layer);
              BuilderUtil.TilePrefabsInstance.Add(gameObject1);
            }
          }
        }
      }
    }
  }

  public static void SpawnPrefabs(tk2dTileMap tileMap, bool forceBuild)
  {
    BuilderUtil.TilePrefabsX = new List<int>();
    BuilderUtil.TilePrefabsY = new List<int>();
    BuilderUtil.TilePrefabsLayer = new List<int>();
    BuilderUtil.TilePrefabsInstance = new List<GameObject>();
    int[] prefabCounts = new int[tileMap.data.tilePrefabs.Length];
    int length = tileMap.Layers.Length;
    for (int layer1 = 0; layer1 < length; ++layer1)
    {
      Layer layer2 = tileMap.Layers[layer1];
      LayerInfo layer3 = tileMap.data.Layers[layer1];
      if (!layer2.IsEmpty && !layer3.skipMeshGeneration)
      {
        for (int y = 0; y < layer2.numRows; ++y)
        {
          int baseY = y * layer2.divY;
          for (int x = 0; x < layer2.numColumns; ++x)
          {
            int baseX = x * layer2.divX;
            SpriteChunk chunk = layer2.GetChunk(x, y);
            if (!chunk.IsEmpty && (forceBuild || chunk.Dirty))
              BuilderUtil.SpawnPrefabsForChunk(tileMap, chunk, baseX, baseY, layer1, prefabCounts);
          }
        }
      }
    }
    tileMap.SetTilePrefabsList(BuilderUtil.TilePrefabsX, BuilderUtil.TilePrefabsY, BuilderUtil.TilePrefabsLayer, BuilderUtil.TilePrefabsInstance);
  }

  public static void HideTileMapPrefabs(tk2dTileMap tileMap)
  {
    if ((Object) tileMap.renderData == (Object) null || tileMap.Layers == null)
      return;
    if ((Object) tileMap.PrefabsRoot == (Object) null)
    {
      GameObject gameObject = tileMap.PrefabsRoot = tk2dUtil.CreateGameObject("Prefabs");
      gameObject.transform.parent = tileMap.renderData.transform;
      gameObject.transform.localPosition = Vector3.zero;
      gameObject.transform.localRotation = Quaternion.identity;
      gameObject.transform.localScale = Vector3.one;
    }
    int prefabsListCount = tileMap.GetTilePrefabsListCount();
    bool[] flagArray = new bool[prefabsListCount];
    for (int index1 = 0; index1 < tileMap.Layers.Length; ++index1)
    {
      Layer layer = tileMap.Layers[index1];
      for (int index2 = 0; index2 < layer.spriteChannel.chunks.Length; ++index2)
      {
        SpriteChunk chunk = layer.spriteChannel.chunks[index2];
        if (!((Object) chunk.gameObject == (Object) null))
        {
          Transform transform = chunk.gameObject.transform;
          int childCount = transform.childCount;
          for (int index3 = 0; index3 < childCount; ++index3)
          {
            GameObject gameObject = transform.GetChild(index3).gameObject;
            for (int index4 = 0; index4 < prefabsListCount; ++index4)
            {
              GameObject instance;
              tileMap.GetTilePrefabsListItem(index4, out int _, out int _, out int _, out instance);
              if ((Object) instance == (Object) gameObject)
              {
                flagArray[index4] = true;
                break;
              }
            }
          }
        }
      }
    }
    Object[] tilePrefabs = (Object[]) tileMap.data.tilePrefabs;
    List<int> xs = new List<int>();
    List<int> ys = new List<int>();
    List<int> layers = new List<int>();
    List<GameObject> instances = new List<GameObject>();
    for (int index5 = 0; index5 < prefabsListCount; ++index5)
    {
      int x;
      int y;
      int layer;
      GameObject instance;
      tileMap.GetTilePrefabsListItem(index5, out x, out y, out layer, out instance);
      if (!flagArray[index5])
      {
        int index6 = x < 0 || x >= tileMap.width || y < 0 || y >= tileMap.height ? -1 : tileMap.GetTile(x, y, layer);
        if (index6 >= 0 && index6 < tilePrefabs.Length && tilePrefabs[index6] != (Object) null)
          flagArray[index5] = true;
      }
      if (flagArray[index5])
      {
        xs.Add(x);
        ys.Add(y);
        layers.Add(layer);
        instances.Add(instance);
        tk2dUtil.SetTransformParent(instance.transform, tileMap.PrefabsRoot.transform);
      }
    }
    tileMap.SetTilePrefabsList(xs, ys, layers, instances);
  }

  private static Vector3 GetTilePosition(tk2dTileMap tileMap, int x, int y)
  {
    return new Vector3(tileMap.data.tileSize.x * (float) x, tileMap.data.tileSize.y * (float) y, 0.0f);
  }

  public static void CreateRenderData(
    tk2dTileMap tileMap,
    bool editMode,
    Dictionary<Layer, bool> layersActive)
  {
    if ((Object) tileMap.renderData == (Object) null)
      tileMap.renderData = tk2dUtil.CreateGameObject(tileMap.name + " Render Data");
    tileMap.renderData.transform.position = tileMap.transform.position;
    float num1 = 0.0f;
    int index = 0;
    foreach (Layer layer in tileMap.Layers)
    {
      float z = tileMap.data.Layers[index].z;
      if (index != 0)
        num1 -= z;
      if (layer.IsEmpty && (Object) layer.gameObject != (Object) null)
      {
        tk2dUtil.DestroyImmediate((Object) layer.gameObject);
        layer.gameObject = (GameObject) null;
      }
      else if (!layer.IsEmpty && (Object) layer.gameObject == (Object) null)
        (layer.gameObject = tk2dUtil.CreateGameObject("")).transform.parent = tileMap.renderData.transform;
      int unityLayer = tileMap.data.Layers[index].unityLayer;
      if ((Object) layer.gameObject != (Object) null)
      {
        if (!editMode && layersActive.ContainsKey(layer) && layer.gameObject.activeSelf != layersActive[layer])
          layer.gameObject.SetActive(layersActive[layer]);
        layer.gameObject.name = tileMap.data.Layers[index].name;
        layer.gameObject.transform.localPosition = new Vector3(0.0f, 0.0f, tileMap.data.layersFixedZ ? -z : num1);
        layer.gameObject.transform.localRotation = Quaternion.identity;
        layer.gameObject.transform.localScale = Vector3.one;
        layer.gameObject.layer = unityLayer;
      }
      int x0;
      int x1;
      int dx;
      int y0;
      int y1;
      int dy;
      BuilderUtil.GetLoopOrder(tileMap.data.sortMethod, layer.numColumns, layer.numRows, out x0, out x1, out dx, out y0, out y1, out dy);
      float num2 = 0.0f;
      for (int y = y0; y != y1; y += dy)
      {
        for (int x = x0; x != x1; x += dx)
        {
          SpriteChunk chunk = layer.GetChunk(x, y);
          bool flag = layer.IsEmpty || chunk.IsEmpty;
          if (editMode)
            flag = false;
          if (flag && chunk.HasGameData)
            chunk.DestroyGameData(tileMap);
          else if (!flag && (Object) chunk.gameObject == (Object) null)
          {
            string name = $"Chunk {y.ToString()} {x.ToString()}";
            GameObject go = chunk.gameObject = tk2dUtil.CreateGameObject(name);
            go.transform.parent = layer.gameObject.transform;
            MeshFilter meshFilter = tk2dUtil.AddComponent<MeshFilter>(go);
            tk2dUtil.AddComponent<MeshRenderer>(go);
            chunk.mesh = tk2dUtil.CreateMesh();
            meshFilter.mesh = chunk.mesh;
          }
          if ((Object) chunk.gameObject != (Object) null)
          {
            Vector3 tilePosition = BuilderUtil.GetTilePosition(tileMap, x * tileMap.partitionSizeX, y * tileMap.partitionSizeY);
            tilePosition.z += num2;
            chunk.gameObject.transform.localPosition = tilePosition;
            chunk.gameObject.transform.localRotation = Quaternion.identity;
            chunk.gameObject.transform.localScale = Vector3.one;
            chunk.gameObject.layer = unityLayer;
            if (editMode)
              chunk.DestroyColliderData(tileMap);
          }
          num2 -= 1E-06f;
        }
      }
      ++index;
    }
  }

  public static void GetLoopOrder(
    tk2dTileMapData.SortMethod sortMethod,
    int w,
    int h,
    out int x0,
    out int x1,
    out int dx,
    out int y0,
    out int y1,
    out int dy)
  {
    switch (sortMethod)
    {
      case tk2dTileMapData.SortMethod.BottomLeft:
        x0 = 0;
        x1 = w;
        dx = 1;
        y0 = 0;
        y1 = h;
        dy = 1;
        break;
      case tk2dTileMapData.SortMethod.TopLeft:
        x0 = 0;
        x1 = w;
        dx = 1;
        y0 = h - 1;
        y1 = -1;
        dy = -1;
        break;
      case tk2dTileMapData.SortMethod.BottomRight:
        x0 = w - 1;
        x1 = -1;
        dx = -1;
        y0 = 0;
        y1 = h;
        dy = 1;
        break;
      case tk2dTileMapData.SortMethod.TopRight:
        x0 = w - 1;
        x1 = -1;
        dx = -1;
        y0 = h - 1;
        y1 = -1;
        dy = -1;
        break;
      default:
        Debug.LogError((object) "Unhandled sort method");
        goto case tk2dTileMapData.SortMethod.BottomLeft;
    }
  }

  public static int GetTileFromRawTile(int rawTile)
  {
    return rawTile == -1 ? -1 : rawTile & 16777215 /*0xFFFFFF*/;
  }

  public static bool IsRawTileFlagSet(int rawTile, tk2dTileFlags flag)
  {
    return rawTile != -1 && ((tk2dTileFlags) rawTile & flag) != 0;
  }

  public static void SetRawTileFlag(ref int rawTile, tk2dTileFlags flag, bool setValue)
  {
    if (rawTile == -1)
      return;
    rawTile = setValue ? (int) ((tk2dTileFlags) rawTile | flag) : (int) ((tk2dTileFlags) rawTile & ~flag);
  }

  public static void InvertRawTileFlag(ref int rawTile, tk2dTileFlags flag)
  {
    if (rawTile == -1)
      return;
    bool flag1 = ((tk2dTileFlags) rawTile & flag) == tk2dTileFlags.None;
    rawTile = flag1 ? (int) ((tk2dTileFlags) rawTile | flag) : (int) ((tk2dTileFlags) rawTile & ~flag);
  }

  public static Vector3 ApplySpriteVertexTileFlags(
    tk2dTileMap tileMap,
    tk2dSpriteDefinition spriteDef,
    Vector3 pos,
    bool flipH,
    bool flipV,
    bool rot90)
  {
    float num1 = tileMap.data.tileOrigin.x + 0.5f * tileMap.data.tileSize.x;
    float num2 = tileMap.data.tileOrigin.y + 0.5f * tileMap.data.tileSize.y;
    float num3 = pos.x - num1;
    float num4 = pos.y - num2;
    if (rot90)
    {
      double num5 = (double) num3;
      num3 = num4;
      num4 = (float) -num5;
    }
    if (flipH)
      num3 *= -1f;
    if (flipV)
      num4 *= -1f;
    pos.x = num1 + num3;
    pos.y = num2 + num4;
    return pos;
  }

  public static Vector2 ApplySpriteVertexTileFlags(
    tk2dTileMap tileMap,
    tk2dSpriteDefinition spriteDef,
    Vector2 pos,
    bool flipH,
    bool flipV,
    bool rot90)
  {
    float num1 = tileMap.data.tileOrigin.x + 0.5f * tileMap.data.tileSize.x;
    float num2 = tileMap.data.tileOrigin.y + 0.5f * tileMap.data.tileSize.y;
    float num3 = pos.x - num1;
    float num4 = pos.y - num2;
    if (rot90)
    {
      double num5 = (double) num3;
      num3 = num4;
      num4 = (float) -num5;
    }
    if (flipH)
      num3 *= -1f;
    if (flipV)
      num4 *= -1f;
    pos.x = num1 + num3;
    pos.y = num2 + num4;
    return pos;
  }
}
