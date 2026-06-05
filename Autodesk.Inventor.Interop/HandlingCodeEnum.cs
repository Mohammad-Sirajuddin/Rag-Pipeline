// Decompiled with JetBrains decompiler
// Type: Inventor.HandlingCodeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Codes returned from some Event's methods.</summary>
[Guid("70109AAE-63C1-11D2-B78B-0060B0EC020B")]
public enum HandlingCodeEnum
{
  /// <summary>Handled: Return this code if Inventor should now bypass its native behaviour.</summary>
  kEventHandled = 513, // 0x00000201
  /// <summary>Not Handled: Return this code if Inventor should carry on with its native behaviour.</summary>
  kEventNotHandled = 514, // 0x00000202
  /// <summary>Canceled: Return this code if you want Inventor's native 'cancel' or 'fail' behaviour.</summary>
  kEventCanceled = 515, // 0x00000203
}
