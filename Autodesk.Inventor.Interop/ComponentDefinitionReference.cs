// Decompiled with JetBrains decompiler
// Type: Inventor.ComponentDefinitionReference
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Use F1 key to display help topic.</summary>
[Guid("5DF8601F-6B16-11D3-B794-0060B0F159EF")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ComponentDefinitionReference
{
  /// <summary>Use F1 key to display help topic.</summary>
  [DispId(67113521)]
  ComponentOccurrencesEnumerator ImmediateOccurrences { [DispId(67113521), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Use F1 key to display help topic.</summary>
  [DispId(67113522)]
  ComponentDefinition ReferencedDefinition { [DispId(67113522), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Get the ReferencedFileDescriptor of the document containing the referenced component definition.</summary>
  [DispId(67113523)]
  ReferencedFileDescriptor ReferencedFileDescriptor { [DispId(67113523), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
