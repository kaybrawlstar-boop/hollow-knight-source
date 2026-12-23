// Decompiled with JetBrains decompiler
// Type: tk2dRuntime.TileMap.RenderMeshBuilder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace tk2dRuntime.TileMap;

public static class RenderMeshBuilder
{
  public static void BuildForChunk(
    tk2dTileMap tileMap,
    SpriteChunk chunk,
    ColorChunk colorChunk,
    bool useColor,
    bool skipPrefabs,
    int baseX,
    int baseY)
  {
    List<Vector3> vector3List = new List<Vector3>();
    List<Color> colorList = new List<Color>();
    List<Vector2> vector2List1 = new List<Vector2>();
    List<Vector2> vector2List2 = new List<Vector2>();
    int[] spriteIds = chunk.spriteIds;
    Vector3 tileSize = tileMap.data.tileSize;
    int length = tileMap.SpriteCollectionInst.spriteDefinitions.Length;
    Object[] tilePrefabs = (Object[]) tileMap.data.tilePrefabs;
    tk2dSpriteDefinition firstValidDefinition = tileMap.SpriteCollectionInst.FirstValidDefinition;
    bool flag1 = firstValidDefinition != null && firstValidDefinition.normals != null && firstValidDefinition.normals.Length != 0;
    bool generateUv2 = tileMap.data.generateUv2;
    tk2dTileMapData.ColorMode colorMode = tileMap.data.colorMode;
    Color32 color32 = (Color32) (!useColor || tileMap.ColorChannel == null ? Color.white : tileMap.ColorChannel.clearColor);
    if (colorChunk == null || colorChunk.colors.Length == 0)
      useColor = false;
    int x0;
    int x1;
    int dx;
    int y0;
    int y1;
    int dy;
    BuilderUtil.GetLoopOrder(tileMap.data.sortMethod, tileMap.partitionSizeX, tileMap.partitionSizeY, out x0, out x1, out dx, out y0, out y1, out dy);
    float x = 0.0f;
    float y = 0.0f;
    tileMap.data.GetTileOffset(out x, out y);
    List<int>[] intListArray = new List<int>[tileMap.SpriteCollectionInst.materials.Length];
    for (int index = 0; index < intListArray.Length; ++index)
      intListArray[index] = new List<int>();
    int num1 = tileMap.partitionSizeX + 1;
    for (int index1 = y0; index1 != y1; index1 += dy)
    {
      float num2 = (float) (baseY + index1 & 1) * x;
      for (int index2 = x0; index2 != x1; index2 += dx)
      {
        int rawTile = spriteIds[index1 * tileMap.partitionSizeX + index2];
        int tileFromRawTile = BuilderUtil.GetTileFromRawTile(rawTile);
        bool flipH = BuilderUtil.IsRawTileFlagSet(rawTile, tk2dTileFlags.FlipX);
        bool flipV = BuilderUtil.IsRawTileFlagSet(rawTile, tk2dTileFlags.FlipY);
        bool rot90 = BuilderUtil.IsRawTileFlagSet(rawTile, tk2dTileFlags.Rot90);
        Vector3 vector3_1 = new Vector3(tileSize.x * ((float) index2 + num2), tileSize.y * (float) index1, 0.0f);
        if (tileFromRawTile >= 0 && tileFromRawTile < length && (!skipPrefabs || !(bool) tilePrefabs[tileFromRawTile]))
        {
          tk2dSpriteDefinition spriteDefinition = tileMap.SpriteCollectionInst.spriteDefinitions[tileFromRawTile];
          int count = vector3List.Count;
          for (int index3 = 0; index3 < spriteDefinition.positions.Length; ++index3)
          {
            Vector3 vector3_2 = BuilderUtil.ApplySpriteVertexTileFlags(tileMap, spriteDefinition, spriteDefinition.positions[index3], flipH, flipV, rot90);
            if (useColor && colorChunk != null)
            {
              Color color1 = (Color) colorChunk.colors[index1 * num1 + index2];
              Color color2 = (Color) colorChunk.colors[index1 * num1 + index2 + 1];
              Color color3 = (Color) colorChunk.colors[(index1 + 1) * num1 + index2];
              Color color4 = (Color) colorChunk.colors[(index1 + 1) * num1 + (index2 + 1)];
              switch (colorMode)
              {
                case tk2dTileMapData.ColorMode.Interpolate:
                  Vector3 vector3_3 = vector3_2 - spriteDefinition.untrimmedBoundsData[0] + tileMap.data.tileSize * 0.5f;
                  float t1 = Mathf.Clamp01(vector3_3.x / tileMap.data.tileSize.x);
                  float t2 = Mathf.Clamp01(vector3_3.y / tileMap.data.tileSize.y);
                  Color color5 = Color.Lerp(Color.Lerp(color1, color2, t1), Color.Lerp(color3, color4, t1), t2);
                  colorList.Add(color5);
                  break;
                case tk2dTileMapData.ColorMode.Solid:
                  colorList.Add(color1);
                  break;
              }
            }
            else
              colorList.Add((Color) color32);
            if (generateUv2)
            {
              if (spriteDefinition.normalizedUvs.Length == 0)
                vector2List2.Add(Vector2.zero);
              else
                vector2List2.Add(spriteDefinition.normalizedUvs[index3]);
            }
            vector3List.Add(vector3_1 + vector3_2);
            vector2List1.Add(spriteDefinition.uvs[index3]);
          }
          bool flag2 = false;
          if (flipH)
            flag2 = !flag2;
          if (flipV)
            flag2 = !flag2;
          List<int> intList = intListArray[spriteDefinition.materialId];
          for (int index4 = 0; index4 < spriteDefinition.indices.Length; ++index4)
          {
            int index5 = flag2 ? spriteDefinition.indices.Length - 1 - index4 : index4;
            intList.Add(count + spriteDefinition.indices[index5]);
          }
        }
      }
    }
    if ((Object) chunk.mesh == (Object) null)
      chunk.mesh = tk2dUtil.CreateMesh();
    chunk.mesh.Clear();
    chunk.mesh.vertices = vector3List.ToArray();
    chunk.mesh.uv = vector2List1.ToArray();
    if (generateUv2)
      chunk.mesh.uv2 = vector2List2.ToArray();
    chunk.mesh.colors = colorList.ToArray();
    List<Material> materialList = new List<Material>();
    int index6 = 0;
    int num3 = 0;
    foreach (List<int> intList in intListArray)
    {
      if (intList.Count > 0)
      {
        materialList.Add(tileMap.SpriteCollectionInst.materialInsts[index6]);
        ++num3;
      }
      ++index6;
    }
    if (num3 > 0)
    {
      chunk.mesh.subMeshCount = num3;
      chunk.gameObject.GetComponent<Renderer>().materials = materialList.ToArray();
      int submesh = 0;
      foreach (List<int> intList in intListArray)
      {
        if (intList.Count > 0)
        {
          chunk.mesh.SetTriangles(intList.ToArray(), submesh);
          ++submesh;
        }
      }
    }
    chunk.mesh.RecalculateBounds();
    if (flag1)
      chunk.mesh.RecalculateNormals();
    chunk.gameObject.GetComponent<MeshFilter>().sharedMesh = chunk.mesh;
  }

  public static void Build(tk2dTileMap tileMap, bool editMode, bool forceBuild)
  {
    bool skipPrefabs = !editMode;
    bool flag1 = !forceBuild;
    int numLayers = tileMap.data.NumLayers;
    for (int index = 0; index < numLayers; ++index)
    {
      Layer layer1 = tileMap.Layers[index];
      if (!layer1.IsEmpty)
      {
        LayerInfo layer2 = tileMap.data.Layers[index];
        bool useColor = !tileMap.ColorChannel.IsEmpty && tileMap.data.Layers[index].useColor;
        bool useSortingLayers = tileMap.data.useSortingLayers;
        for (int y = 0; y < layer1.numRows; ++y)
        {
          int baseY = y * layer1.divY;
          for (int x = 0; x < layer1.numColumns; ++x)
          {
            int baseX = x * layer1.divX;
            SpriteChunk chunk1 = layer1.GetChunk(x, y);
            ColorChunk chunk2 = tileMap.ColorChannel.GetChunk(x, y);
            bool flag2 = chunk2 != null && chunk2.Dirty;
            if (!flag1 || flag2 || chunk1.Dirty)
            {
              if ((Object) chunk1.mesh != (Object) null)
                chunk1.mesh.Clear();
              if (!chunk1.IsEmpty)
              {
                if (editMode || !editMode && !layer2.skipMeshGeneration)
                {
                  RenderMeshBuilder.BuildForChunk(tileMap, chunk1, chunk2, useColor, skipPrefabs, baseX, baseY);
                  if ((Object) chunk1.gameObject != (Object) null & useSortingLayers)
                  {
                    Renderer component = chunk1.gameObject.GetComponent<Renderer>();
                    if ((Object) component != (Object) null)
                    {
                      component.sortingLayerName = layer2.sortingLayerName;
                      component.sortingOrder = layer2.sortingOrder;
                    }
                  }
                }
                if ((Object) chunk1.mesh != (Object) null)
                  tileMap.TouchMesh(chunk1.mesh);
              }
            }
          }
        }
      }
    }
  }
}
