// Decompiled with JetBrains decompiler
// Type: Inventor.ClientGraphicsTypeEnum
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Read-only property that gets the type of the ClientGraphics.</summary>
[Guid("956447B1-866B-4189-A267-DF8E831B8AE0")]
public enum ClientGraphicsTypeEnum
{
  /// <summary>The ClientGraphics object is transacted, and was created using the Add method.</summary>
  kTransientClientGraphics = 45313, // 0x0000B101
  /// <summary>The ClientGraphics object is non-transacted, and was created using the AddAsPreview method.</summary>
  kPreviewClientGraphics = 45314, // 0x0000B102
}
