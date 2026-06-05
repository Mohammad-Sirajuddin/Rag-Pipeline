// Decompiled with JetBrains decompiler
// Type: Inventor.OGSRenderItem
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>OGS Render Item Object.</summary>
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[Guid("429D036C-4F9D-4F72-9F77-AB5789FCC6E9")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface OGSRenderItem
{
  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Propod that gets the ambient color.</summary>
  [DispId(100705537)]
  Color AmbientColor { [DispId(100705537), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Propod that gets the diffuse color.</summary>
  [DispId(100705538)]
  Color DiffuseColor { [DispId(100705538), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Propod that gets the specular color.</summary>
  [DispId(100705539)]
  Color SpecularColor { [DispId(100705539), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Propod that gets the emissive color.</summary>
  [DispId(100705540)]
  Color EmissiveColor { [DispId(100705540), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the Transmission color.</summary>
  [DispId(100705541)]
  Color TransmissionColor { [DispId(100705541), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the opacity.</summary>
  [DispId(100705542)]
  double Opacity { [DispId(100705542), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the AmbientFactor.</summary>
  [DispId(100705543)]
  double AmbientFactor { [DispId(100705543), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the DiffuseFactor.</summary>
  [DispId(100705544)]
  double DiffuseFactor { [DispId(100705544), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the Shininess.</summary>
  [DispId(100705545)]
  double Shininess { [DispId(100705545), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the Gloss.</summary>
  [DispId(100705546)]
  double Gloss { [DispId(100705546), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the OGS Geometry Type.</summary>
  [DispId(100705547)]
  OGSGeometryTypeEnum OGSGeometryType { [DispId(100705547), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the OGS Primitive Type.</summary>
  [DispId(100705548)]
  OGSPrimitiveTypeEnum OGSPrimitiveType { [DispId(100705548), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets Texture full File Name.</summary>
  [DispId(100705549)]
  string TextureFilename { [DispId(100705549), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(100705554)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetMaterialString(
    [In] OGSMaterialStringTypeEnum sType,
    [MarshalAs(UnmanagedType.BStr)] out string materialX,
    [MarshalAs(UnmanagedType.BStr)] out string itemName);

  /// <summary>Gets the Vertex Data.</summary>
  /// <param name="VertexCount">
  ///     <summary />
  /// </param>
  /// <param name="VertexCoordinates">
  ///     <summary />
  /// </param>
  /// <param name="NormalVectors">
  ///     <summary />
  /// </param>
  /// <param name="VertexIndices">
  ///     <summary />
  /// </param>
  /// <param name="TextureCoordinates">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(100705550)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetVerticesData(
    out int VertexCount,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] VertexCoordinates,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] NormalVectors,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] VertexIndices,
    [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_R8)] out double[] TextureCoordinates);

  /// <summary>Gets the RenderItemsEnumerator.</summary>
  [DispId(100705551)]
  OGSRenderItemsEnumerator SubRenderItems { [DispId(100705551), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the transformation of the diffuse texture.</summary>
  [DispId(100705552)]
  Matrix TextureTransformation { [DispId(100705552), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the transformation of this render item.</summary>
  [DispId(100705553)]
  Matrix Transformation { [DispId(100705553), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
