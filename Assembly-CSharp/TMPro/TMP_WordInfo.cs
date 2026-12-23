// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_WordInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace TMPro;

public struct TMP_WordInfo
{
  public TMP_Text textComponent;
  public int firstCharacterIndex;
  public int lastCharacterIndex;
  public int characterCount;

  public string GetWord()
  {
    string empty = string.Empty;
    TMP_CharacterInfo[] characterInfo = this.textComponent.textInfo.characterInfo;
    for (int firstCharacterIndex = this.firstCharacterIndex; firstCharacterIndex < this.lastCharacterIndex + 1; ++firstCharacterIndex)
      empty += characterInfo[firstCharacterIndex].character.ToString();
    return empty;
  }
}
