// Decompiled with JetBrains decompiler
// Type: TMPro.TMP_LinkInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace TMPro;

public struct TMP_LinkInfo
{
  public TMP_Text textComponent;
  public int hashCode;
  public int linkIdFirstCharacterIndex;
  public int linkIdLength;
  public int linkTextfirstCharacterIndex;
  public int linkTextLength;
  internal char[] linkID;

  internal void SetLinkID(char[] text, int startIndex, int length)
  {
    if (this.linkID == null || this.linkID.Length < length)
      this.linkID = new char[length];
    for (int index = 0; index < length; ++index)
      this.linkID[index] = text[startIndex + index];
  }

  public string GetLinkText()
  {
    string empty = string.Empty;
    TMP_TextInfo textInfo = this.textComponent.textInfo;
    for (int textfirstCharacterIndex = this.linkTextfirstCharacterIndex; textfirstCharacterIndex < this.linkTextfirstCharacterIndex + this.linkTextLength; ++textfirstCharacterIndex)
      empty += textInfo.characterInfo[textfirstCharacterIndex].character.ToString();
    return empty;
  }

  public string GetLinkID()
  {
    return (Object) this.textComponent == (Object) null ? string.Empty : new string(this.linkID, 0, this.linkIdLength);
  }
}
