// Decompiled with JetBrains decompiler
// Type: SceneImporter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SceneImporter : MonoBehaviour
{
  public string xml_folder = "./Assets/_Porting/Scene XML/";
  public string prefabs_folder = "Prefabs/";
  public string xml_doc_filename;
  public string level_name;
  public int tile_size;
  public int scene_width;
  public int scene_height;
  public int layer_count;
  public GameObject placeholder_prefab;
  public int importMode = 1;
  public bool lookForPrefabsFirst = true;
  public bool debug_output;
}
