// Decompiled with JetBrains decompiler
// Type: SaveSlotOverrides
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using UnityEngine;

#nullable disable
public class SaveSlotOverrides : MonoBehaviour
{
  [Tooltip("Insert an UNENCRYPTED save file into the slots that should be overridden.")]
  public TextAsset[] overrideFiles = new TextAsset[4];

  private void OnValidate()
  {
    if (this.overrideFiles.Length == 4)
      return;
    TextAsset[] textAssetArray = new TextAsset[4];
    for (int index = 0; index < Mathf.Min(textAssetArray.Length, this.overrideFiles.Length); ++index)
      textAssetArray[index] = this.overrideFiles[index];
    this.overrideFiles = textAssetArray;
  }

  private void Awake()
  {
    try
    {
      for (int index = 0; index < this.overrideFiles.Length; ++index)
      {
        if ((UnityEngine.Object) this.overrideFiles[index] != (UnityEngine.Object) null)
        {
          int slotIndex = index + 1;
          string text = this.overrideFiles[index].text;
          if (!Platform.Current.IsFileSystemProtected)
          {
            string str = Encryption.Encrypt(text);
            BinaryFormatter binaryFormatter = new BinaryFormatter();
            MemoryStream memoryStream = new MemoryStream();
            MemoryStream serializationStream = memoryStream;
            string graph = str;
            binaryFormatter.Serialize((Stream) serializationStream, (object) graph);
            Platform.Current.WriteSaveSlot(slotIndex, memoryStream.ToArray(), (Action<bool>) null);
            memoryStream.Close();
          }
          else
            Platform.Current.WriteSaveSlot(slotIndex, Encoding.UTF8.GetBytes(text), (Action<bool>) null);
        }
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("GM Save - There was an error overriding save files!" + ex?.ToString()));
    }
  }
}
