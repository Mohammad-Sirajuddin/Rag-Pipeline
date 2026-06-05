// Decompiled with JetBrains decompiler
// Type: Inventor.TransientObjects
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object through which all general transient objects are constructed.</summary>
[Guid("6BA435D7-BBD6-11D4-8DE6-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface TransientObjects
{
  /// <summary>Constructs a new TranslationContext object, used in TranslatorAddin workflows.</summary>
  /// <returns />
  [DispId(50350337)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TranslationContext CreateTranslationContext();

  /// <summary>Method that constructs a new DataMedium object.</summary>
  /// <returns />
  [DispId(50350338)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DataMedium CreateDataMedium();

  /// <summary>Constructs a new NameValueMap object.</summary>
  /// <returns />
  [DispId(50350339)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  NameValueMap CreateNameValueMap();

  /// <summary>Constructs a new ObjectCollection object. If an ObjectsEnumerator is passed in, the collection starts off containing the enumerated objects.</summary>
  /// <param name="ObjectsEnumerator">
  ///     <summary>Input Variant that contains the enumerated objects to place in the collection.</summary>
  /// </param>
  /// <returns />
  [DispId(50350340)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectCollection CreateObjectCollection([MarshalAs(UnmanagedType.Struct), In, Optional] object ObjectsEnumerator);

  /// <summary>Constructs a new ObjectCollectionByVariant object. If an ObjectsEnumeratorByVariant is passed in, the collection starts off containing the enumerated objects.</summary>
  /// <param name="ObjectsEnumeratorByVariant">
  ///     <summary>Input Variant that contains the enumerated objects to place in the collection.</summary>
  /// </param>
  /// <returns />
  [DispId(50350341)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ObjectCollectionByVariant CreateObjectCollectionByVariant([MarshalAs(UnmanagedType.Struct), In, Optional] object ObjectsEnumeratorByVariant);

  /// <summary>Method creates a new EdgeCollection object. Optionally, the resulting EdgeCollection can be initialized with the contents of an enumerator containing edges that is passed in. Typically, an empty EdgeCollection will be created and populated using the Add method of the EdgeCollection object.</summary>
  /// <param name="ObjectsEnumerator">
  ///     <summary>Input enumerator object that contains edges. For example, the Edges object returned by the Edges property of a face can be used.</summary>
  /// </param>
  /// <returns />
  [DispId(50350342)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  EdgeCollection CreateEdgeCollection([MarshalAs(UnmanagedType.Struct), In, Optional] object ObjectsEnumerator);

  /// <summary>Constructs a new FaceCollection object. If an ObjectsEnumerator is passed in, the collection starts off containing the enumerated objects.</summary>
  /// <param name="ObjectsEnumerator">
  ///     <summary>Optional objects enumerator.</summary>
  /// </param>
  /// <returns />
  [DispId(50350344)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FaceCollection CreateFaceCollection([MarshalAs(UnmanagedType.Struct), In, Optional] object ObjectsEnumerator);

  /// <summary>Method to construct a new Color object.</summary>
  /// <param name="Red">
  ///     <summary>Input Byte that specifies the red component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Input Byte that specifies the green component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Input Byte that specifies the blue component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Opacity">
  ///     <summary>Optional input Double that specifies the opacity of the color. The opacity is defined using a value between 0 and 1. A value of 0 indicates complete translucency while a value of 1 is completely opaque. If not specified this argument defaults to 1.</summary>
  /// </param>
  /// <returns />
  [DispId(50350343)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Color CreateColor([In] byte Red, [In] byte Green, [In] byte Blue, [In] double Opacity = 1.0);

  /// <summary>Constructs a unique signature for a string.</summary>
  /// <param name="StringToSign">
  ///     <summary>Input String value to get the signature GUID.</summary>
  /// </param>
  /// <returns />
  [DispId(50350345)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string CreateSignatureString([MarshalAs(UnmanagedType.BStr), In] string StringToSign);

  /// <summary>Method that creates a new FileMetadata object. The newly created FileMetadata is returned.</summary>
  /// <param name="FullFileName">
  ///     <summary>Optional input string object that specifies a full file name (with the extension and the path).</summary>
  /// </param>
  /// <returns />
  [DispId(50350346)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FileMetadata CreateFileMetadata([MarshalAs(UnmanagedType.Struct), In, Optional] object FullFileName);

  /// <summary>Constructs a new Camera object.</summary>
  /// <returns />
  [DispId(50350347)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  Camera CreateCamera();
}
