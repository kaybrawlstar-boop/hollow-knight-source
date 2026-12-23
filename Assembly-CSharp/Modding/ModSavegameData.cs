// Decompiled with JetBrains decompiler
// Type: Modding.ModSavegameData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using Newtonsoft.Json.Linq;
using System.Collections.Generic;

#nullable disable
namespace Modding;

internal class ModSavegameData
{
  public Dictionary<string, string> loadedMods;
  public Dictionary<string, JToken> modData = new Dictionary<string, JToken>();
}
