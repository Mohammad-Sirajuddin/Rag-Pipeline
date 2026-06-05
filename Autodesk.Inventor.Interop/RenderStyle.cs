// Decompiled with JetBrains decompiler
// Type: Inventor.RenderStyle
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The RenderStyle object provides access to all of the properties that define a specific rendering style.</summary>
[Guid("D480B516-E785-4CEE-B43C-FD4E3B6055F4")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface RenderStyle
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property returning the parent of the object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that gets the diffuse color of the rendering style.</summary>
  /// <param name="Red">
  ///     <summary>Output Byte that specifies the red component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Output Byte that specifies the green component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Output Byte that specifies the blue component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50359297)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetDiffuseColor(out byte Red, out byte Green, out byte Blue);

  /// <summary>Method that sets the diffuse color of the rendering style.</summary>
  /// <param name="Red">
  ///     <summary>Input Byte that specifies the red component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Input Byte that specifies the green component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Input Byte that specifies the blue component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50359298)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetDiffuseColor([In] byte Red, [In] byte Green, [In] byte Blue);

  /// <summary>Method that gets the specular color of the rendering style.</summary>
  /// <param name="Red">
  ///     <summary>Output Byte that specifies the red component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Output Byte that specifies the green component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Output Byte that specifies the blue component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50359299)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSpecularColor(out byte Red, out byte Green, out byte Blue);

  /// <summary>Method that sets the specular color of the rendering style.</summary>
  /// <param name="Red">
  ///     <summary>Input Byte that specifies the red component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Input Byte that specifies the green component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Input Byte that specifies the blue component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50359300)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSpecularColor([In] byte Red, [In] byte Green, [In] byte Blue);

  /// <summary>Method that gets the emissive color of the rendering style.</summary>
  /// <param name="Red">
  ///     <summary>Output Byte that specifies the red component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Output Byte that specifies the green component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Output Byte that specifies the blue component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50359301)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetEmissiveColor(out byte Red, out byte Green, out byte Blue);

  /// <summary>Method that sets the emissive color of the rendering style.</summary>
  /// <param name="Red">
  ///     <summary>Input Byte that specifies the red component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Input Byte that specifies the green component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Input Byte that specifies the blue component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50359302)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetEmissiveColor([In] byte Red, [In] byte Green, [In] byte Blue);

  /// <summary>Method that gets the ambient color of the rendering style.</summary>
  /// <param name="Red">
  ///     <summary>Output Byte that specifies the red component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Output Byte that specifies the green component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Output Byte that specifies the blue component of the color. This value will be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50359303)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetAmbientColor(out byte Red, out byte Green, out byte Blue);

  /// <summary>Method that sets the ambient color of the rendering style.</summary>
  /// <param name="Red">
  ///     <summary>Input Byte that specifies the red component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Green">
  ///     <summary>Input Byte that specifies the green component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <param name="Blue">
  ///     <summary>Input Byte that specifies the blue component of the color. This value must be between 0 and 255.</summary>
  /// </param>
  /// <returns />
  [DispId(50359304)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetAmbientColor([In] byte Red, [In] byte Green, [In] byte Blue);

  /// <summary>Property that gets and sets the opacity of the render style. The opacity is defined using a value between 0 and 1. A value of 0 results in a completely translucent style while a value of 1 is completely opaque.</summary>
  [DispId(50359305)]
  double Opacity { [DispId(50359305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359305), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets and sets the reflectivity of the render style. The reflectivity is defined using a value between 0 and 1. A value of 0 results in a non-reflective rendering style while a value of 1 is very reflective.</summary>
  [DispId(50359306)]
  double Reflectivity { [DispId(50359306), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359306), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that copies the rendering style and assigns the specified name to the copy. The new style is returned by the method.</summary>
  /// <param name="NewName">
  ///     <summary>Input String that specifies the name for the new rendering style. This name must be unique with respect to all other rendering styles in the document. If it is not unique the method will fail.</summary>
  /// </param>
  /// <returns />
  [DispId(50359307)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RenderStyle Copy([MarshalAs(UnmanagedType.BStr), In] string NewName);

  /// <summary>Method that deletes the RenderStyle.</summary>
  /// <returns />
  [DispId(50359308)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Property that gets and sets the filename of the bitmap used for the texture. The texture can be cleared by setting this to an empty string.</summary>
  [DispId(50359309)]
  string TextureFilename { [DispId(50359309), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50359309), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that gets and sets the scale of the texture.</summary>
  [DispId(50359310)]
  double TextureScale { [DispId(50359310), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359310), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets and sets the rotation of the texture. The angle is defined in radians.</summary>
  [DispId(50359311)]
  double TextureRotation { [DispId(50359311), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359311), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that indicates the name of this object or instance.</summary>
  [DispId(50359312)]
  string Name { [DispId(50359312), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50359312), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that generates and returns the reference key for this entity.</summary>
  /// <param name="ReferenceKey">
  ///     <summary>Input/output array of Bytes that contains the reference key.</summary>
  /// </param>
  /// <param name="KeyContext">
  ///     <summary>Input Long that specifies the key context. The key context must be supplied when working with any B-Rep entities (and SurfaceBody, FaceShell, Face, Edge, EdgeUse and Vertex objects). A key context is created using the CreateKeyContext method of the ReferenceKeyManager object. For all other object types, the key context argument is not used and is ignored if provided.</summary>
  /// </param>
  /// <returns />
  [DispId(2130706454)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetReferenceKey([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey, [In] int KeyContext = 0);

  /// <summary>Property that returns the AttributeSets collection object associated with this object.</summary>
  [DispId(2130706452)]
  AttributeSets AttributeSets { [DispId(2130706452), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that gets and sets the visibility of interior faces.</summary>
  [DispId(50359313)]
  bool DisplayInteriorFaces { [DispId(50359313), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359313), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets the internal name of the render style.</summary>
  [DispId(50359314)]
  string InternalName { [DispId(50359314), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>This method saves this style to the global repository. If a style with the same name is found in the repository, that style is updated.</summary>
  /// <returns />
  [DispId(50359315)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SaveToGlobal();

  /// <summary>Method that updates this style from the global repository.</summary>
  /// <returns />
  [DispId(50359316)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void UpdateFromGlobal();

  /// <summary>If a property of both a Local and Global style is changed, its UpToDate property returns False until UpdateFromGlobal is called. UpdateFromGlobal undoes any changes made locally on this style, so then the UpToDate property will return True.</summary>
  [DispId(50359317)]
  bool UpToDate { [DispId(50359317), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that indicates the location status ( ) of this render style.</summary>
  [DispId(50359318)]
  StyleLocationEnum StyleLocation { [DispId(50359318), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that creates a local cached copy of a global style and returns the local style. This method fails if this style is already local. Use the Local property to determine whether the style is local.</summary>
  /// <returns />
  [DispId(50359319)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  RenderStyle ConvertToLocal();

  /// <summary>Property that indicates if this render style is in use in the document.</summary>
  [DispId(50359320)]
  bool InUse { [DispId(50359320), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets and sets the filename of the bitmap used for the bump map. The bump map image can be cleared by setting this to an empty string.</summary>
  [DispId(50359324)]
  string BumpMapImageFilename { [DispId(50359324), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50359324), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that gets and sets the amount of apparent bumpiness provided by the bump image. Valid range of values is from 0 to 1.</summary>
  [DispId(50359325)]
  double BumpMapAmount { [DispId(50359325), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359325), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets and sets the scale of the bump map. Valid range of values is .01 to 10 indicating a range of 1% to 1000%.</summary>
  [DispId(50359326)]
  double BumpMapScale { [DispId(50359326), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359326), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets and sets the rotation of the bump map. The angle is defined in radians.</summary>
  [DispId(50359327)]
  double BumpMapRotation { [DispId(50359327), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359327), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets and sets whether to invert the bump effect on the surface.</summary>
  [DispId(50359329)]
  bool BumpMapInvert { [DispId(50359329), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359329), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets and sets the realistic material associated with this render style using the internal name of the realistic material. This property returns a null string if there is no associated realistic material and can be set to a null string to clear the associated material.</summary>
  [DispId(50359330)]
  string RealisticAppearanceInternalName { [DispId(50359330), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50359330), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that gets and sets the realistic material associated with this render style using the display name of the realistic material. This property returns a null string if there is no associated realistic material and can be set to a null string to clear the associated material.</summary>
  [DispId(50359331)]
  string RealisticAppearanceName { [DispId(50359331), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50359331), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that gets and sets the rotation to be applied to the realistic appearance texture. The angle is defined in radians. This property returns 0 if there is no associated realistic material.</summary>
  [DispId(50359332)]
  double RealisticAppearanceRotation { [DispId(50359332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that gets and sets the scale to be applied to the realistic appearance texture. Valid range of values is .01 to 10 indicating a range of 1% to 1000%. This property returns 1 if there is no associated realistic material.</summary>
  [DispId(50359333)]
  double RealisticAppearanceScale { [DispId(50359333), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359333), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the thumbnail image of the associated realistic material. This property returns Nothing if there is no associated realistic material.</summary>
  [DispId(50359334)]
  [ComAliasName("stdole.IPictureDisp")]
  stdole.IPictureDisp RealisticAppearanceThumbnail { [DispId(50359334), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: ComAliasName("stdole.IPictureDisp"), MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that extracts information (such as ambient color, diffuse color, etc.) from the associated realistic material and assigns it to the render style. Calling this method \returns an error if there is no associated realistic material.</summary>
  /// <returns />
  [DispId(50359335)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ApproximateFromRealisticAppearance();

  /// <summary>Gets/Sets the category of the render style.</summary>
  [DispId(50359328)]
  string Category { [DispId(50359328), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50359328), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets/Sets the Reflection image file name of the render style.</summary>
  [DispId(50359322)]
  string ReflectionImageFilename { [DispId(50359322), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50359322), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets/Sets the Refraction of the render style.</summary>
  [DispId(50359323)]
  double Refraction { [DispId(50359323), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50359323), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the Protein asset associated with the RenderStyle object as an IStream.</summary>
  /// <param name="Stream">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50359336)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetProteinAsset([MarshalAs(UnmanagedType.IUnknown)] out object Stream);
}
