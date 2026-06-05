// Decompiled with JetBrains decompiler
// Type: Inventor.ApprenticeDrawingPrintManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ApprenticeDrawingPrintManager object supports properties and methods that allow you to get and set the printing parameters and submit the print job.</summary>
[Guid("F90311E1-7249-40AF-A597-8AFF681BFA93")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("Type")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ApprenticeDrawingPrintManager
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets/Sets the name of the printer. This is the printer's identifier. Defaults to default printer for this machine.</summary>
  [DispId(50390785)]
  string Printer { [DispId(50390785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50390785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Gets/Sets the number of copies to be printed. Defaults to 1.</summary>
  [DispId(50390786)]
  int NumberOfCopies { [DispId(50390786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50390786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the orientation of the printer. Defaults to the printer's default.</summary>
  [DispId(50390787)]
  PrintOrientationEnum Orientation { [DispId(50390787), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50390787), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the size of the paper to be printed. Defaults to the printer's default.</summary>
  [DispId(50390788)]
  PaperSizeEnum PaperSize { [DispId(50390788), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50390788), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the height of the paper to be printed. Setting this, sets PaperSize to kPaperSizeCustom.</summary>
  [DispId(50390789)]
  double PaperHeight { [DispId(50390789), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50390789), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the width of the paper to be printed. Setting this, sets PaperSize to kPaperSizeCustom.</summary>
  [DispId(50390790)]
  double PaperWidth { [DispId(50390790), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50390790), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the paper source (tray) on the printer. This is printer specific. Defaults to printer's default (denoted by -1).</summary>
  [DispId(50390791)]
  int PaperSource { [DispId(50390791), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50390791), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the color mode to be used for printing. Defaults to using kPrintGrayScale.</summary>
  [DispId(50390792)]
  PrintColorModeEnum ColorMode { [DispId(50390792), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50390792), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that prints using the current property settings defined by the ApprenticePrintManager object.</summary>
  /// <returns />
  [DispId(50390793)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SubmitPrint();

  /// <summary>Method that prints to the specified file using the current property settings defined by the ApprenticePrintManager object.</summary>
  /// <param name="FileName">
  ///     <summary>Input String that specifies the full path of the file to write the print information to. If the specified file already exists it will be overwritten.</summary>
  /// </param>
  /// <returns />
  [DispId(50390794)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PrintToFile([MarshalAs(UnmanagedType.BStr), In] string FileName);

  /// <summary>Property to set the current view, to be used for printing.</summary>
  /// <param name="CurrentView">
  ///     <summary>Input ClientView that defines the area to print.</summary>
  /// </param>
  /// <returns />
  [DispId(50390795)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCurrentView([MarshalAs(UnmanagedType.Interface), In] ClientView CurrentView);

  /// <summary>Gets/Sets the printer's device context.</summary>
  [DispId(50390796)]
  int PrinterDeviceContext { [DispId(50390796), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50390796), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the mode by which the scale of the print is defined. Defaults to kPrintBestFitScale.</summary>
  [DispId(50391041)]
  PrintScaleModeEnum ScaleMode { [DispId(50391041), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50391041), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the scale of the print. Meaningless when the ScaleMode is not kPrintCustomScale.</summary>
  [DispId(50391042)]
  double Scale { [DispId(50391042), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50391042), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets information about which sheets are to be printed. Defaults to kPrintCurrentSheet.</summary>
  [DispId(50391043)]
  PrintRangeEnum PrintRange { [DispId(50391043), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50391043), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property to indicate the range of Sheets to be printed. Valid only when PrintRange is set to kPrintSheetRange.</summary>
  /// <param name="FromSheet">
  ///     <summary>Specifies the first sheet of the range to print.</summary>
  /// </param>
  /// <param name="ToSheet">
  ///     <summary>Specifies the last sheet of the range to print.</summary>
  /// </param>
  /// <returns />
  [DispId(50391045)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSheetRange([In] int FromSheet, [In] int ToSheet);

  /// <summary>Method that gets the sheet range to print. The sheet range is only used when the PrintRange property is set to kPrintSheetRange.</summary>
  /// <param name="FromSheet">
  ///     <summary>Output Long value that specifies the first sheet of the range to print.</summary>
  /// </param>
  /// <param name="ToSheet">
  ///     <summary>Output Long value that specifies the last sheet of the range to print.</summary>
  /// </param>
  /// <returns />
  [DispId(50391046)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSheetRange(out int FromSheet, out int ToSheet);

  /// <summary>Gets/Sets the Boolean flag indicating whether the Drawing should be rotated 90-deg in the print.</summary>
  [DispId(50391047)]
  bool Rotate90Degrees { [DispId(50391047), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50391047), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Boolean flag indicating whether all the Drawing colors should be black in the print.</summary>
  [DispId(50391048)]
  bool AllColorsAsBlack { [DispId(50391048), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50391048), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Boolean flag indicating whether the Drawing line weights should be removed in the print.</summary>
  [DispId(50391049)]
  bool RemoveLineWeights { [DispId(50391049), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50391049), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets/Sets the Boolean flag indicating whether excluded sheets (when PrintRange is set to kPrintAllSheets or kPrintSheetRange) should be printed. Defaults to FALSE.</summary>
  [DispId(50391044)]
  bool PrintExcludedSheets { [DispId(50391044), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50391044), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
