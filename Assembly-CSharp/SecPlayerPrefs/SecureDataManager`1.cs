// Decompiled with JetBrains decompiler
// Type: SecPlayerPrefs.SecureDataManager`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

#nullable disable
namespace SecPlayerPrefs;

public class SecureDataManager<T> where T : new()
{
  private T stats;
  private string key;

  public SecureDataManager(string filename)
  {
    this.key = filename;
    this.stats = this.Load();
  }

  public T Get() => this.stats;

  private T Load()
  {
    return !SecurePlayerPrefs.HasKey(this.key) ? new T() : this.DeserializeObject(SecurePlayerPrefs.GetString(this.key));
  }

  public void Save(T stats)
  {
    SecurePlayerPrefs.SetString(this.key, this.SerializeObject(stats));
    SecurePlayerPrefs.Save();
  }

  private string SerializeObject(T pObject)
  {
    MemoryStream w = new MemoryStream();
    XmlSerializer xmlSerializer = new XmlSerializer(typeof (T));
    Encoding utF8 = Encoding.UTF8;
    XmlTextWriter xmlTextWriter = new XmlTextWriter((Stream) w, utF8);
    xmlSerializer.Serialize((XmlWriter) xmlTextWriter, (object) pObject);
    return SecureDataManager<T>.UTF8ByteArrayToString(((MemoryStream) xmlTextWriter.BaseStream).ToArray());
  }

  private T DeserializeObject(string pXmlizedString)
  {
    XmlSerializer xmlSerializer = new XmlSerializer(typeof (T));
    MemoryStream w = new MemoryStream(SecureDataManager<T>.StringToUTF8ByteArray(pXmlizedString));
    XmlTextWriter xmlTextWriter = new XmlTextWriter((Stream) w, Encoding.UTF8);
    MemoryStream memoryStream = w;
    return (T) xmlSerializer.Deserialize((Stream) memoryStream);
  }

  private static string UTF8ByteArrayToString(byte[] characters)
  {
    return new UTF8Encoding().GetString(characters);
  }

  private static byte[] StringToUTF8ByteArray(string pXmlString)
  {
    return new UTF8Encoding().GetBytes(pXmlString);
  }
}
