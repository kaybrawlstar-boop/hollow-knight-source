// Decompiled with JetBrains decompiler
// Type: Microsoft.Xbox.ErrorEventArgs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;

#nullable disable
namespace Microsoft.Xbox;

public class ErrorEventArgs : EventArgs
{
  public string ErrorCode { get; private set; }

  public string ErrorMessage { get; private set; }

  public ErrorEventArgs(string errorCode, string errorMessage)
  {
    this.ErrorCode = errorCode;
    this.ErrorMessage = errorMessage;
  }
}
