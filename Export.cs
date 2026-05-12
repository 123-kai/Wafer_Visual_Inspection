using HalconDotNet;

public partial class HDevelopExport
{
#if !(NO_EXPORT_MAIN || NO_EXPORT_APP_MAIN)
  public HDevelopExport()
  {
    // Default settings used in HDevelop
    HOperatorSet.SetSystem("width", 512);
    HOperatorSet.SetSystem("height", 512);
    if (HalconAPI.isWindows)
      HOperatorSet.SetSystem("use_window_thread","true");
    
  }
#endif

  // Procedures 
  // Chapter: Develop
  // Short Description: Open a new graphics window that preserves the aspect ratio of the given image. 
  public void dev_open_window_fit_image (HObject ho_Image, HTuple hv_Row, HTuple hv_Column, 
      HTuple hv_WidthLimit, HTuple hv_HeightLimit, out HTuple hv_WindowHandle)
  {




    // Local iconic variables 

    // Local control variables 

    HTuple hv_MinWidth = new HTuple(), hv_MaxWidth = new HTuple();
    HTuple hv_MinHeight = new HTuple(), hv_MaxHeight = new HTuple();
    HTuple hv_ResizeFactor = new HTuple(), hv_ImageWidth = new HTuple();
    HTuple hv_ImageHeight = new HTuple(), hv_TempWidth = new HTuple();
    HTuple hv_TempHeight = new HTuple(), hv_WindowWidth = new HTuple();
    HTuple hv_WindowHeight = new HTuple();
    // Initialize local and output iconic variables 
    hv_WindowHandle = new HTuple();
    //This procedure opens a new graphics window and adjusts the size
    //such that it fits into the limits specified by WidthLimit
    //and HeightLimit, but also maintains the correct image aspect ratio.
    //
    //If it is impossible to match the minimum and maximum extent requirements
    //at the same time (f.e. if the image is very long but narrow),
    //the maximum value gets a higher priority,
    //
    //Parse input tuple WidthLimit
    if ((int)((new HTuple((new HTuple(hv_WidthLimit.TupleLength())).TupleEqual(0))).TupleOr(
        new HTuple(hv_WidthLimit.TupleLess(0)))) != 0)
    {
      hv_MinWidth.Dispose();
      hv_MinWidth = 500;
      hv_MaxWidth.Dispose();
      hv_MaxWidth = 800;
    }
    else if ((int)(new HTuple((new HTuple(hv_WidthLimit.TupleLength())).TupleEqual(
        1))) != 0)
    {
      hv_MinWidth.Dispose();
      hv_MinWidth = 0;
      hv_MaxWidth.Dispose();
      hv_MaxWidth = new HTuple(hv_WidthLimit);
    }
    else
    {
      hv_MinWidth.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_MinWidth = hv_WidthLimit.TupleSelect(
          0);
      }
      hv_MaxWidth.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_MaxWidth = hv_WidthLimit.TupleSelect(
          1);
      }
    }
    //Parse input tuple HeightLimit
    if ((int)((new HTuple((new HTuple(hv_HeightLimit.TupleLength())).TupleEqual(0))).TupleOr(
        new HTuple(hv_HeightLimit.TupleLess(0)))) != 0)
    {
      hv_MinHeight.Dispose();
      hv_MinHeight = 400;
      hv_MaxHeight.Dispose();
      hv_MaxHeight = 600;
    }
    else if ((int)(new HTuple((new HTuple(hv_HeightLimit.TupleLength())).TupleEqual(
        1))) != 0)
    {
      hv_MinHeight.Dispose();
      hv_MinHeight = 0;
      hv_MaxHeight.Dispose();
      hv_MaxHeight = new HTuple(hv_HeightLimit);
    }
    else
    {
      hv_MinHeight.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_MinHeight = hv_HeightLimit.TupleSelect(
          0);
      }
      hv_MaxHeight.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_MaxHeight = hv_HeightLimit.TupleSelect(
          1);
      }
    }
    //
    //Test, if window size has to be changed.
    hv_ResizeFactor.Dispose();
    hv_ResizeFactor = 1;
    hv_ImageWidth.Dispose();hv_ImageHeight.Dispose();
    HOperatorSet.GetImageSize(ho_Image, out hv_ImageWidth, out hv_ImageHeight);
    //First, expand window to the minimum extents (if necessary).
    if ((int)((new HTuple(hv_MinWidth.TupleGreater(hv_ImageWidth))).TupleOr(new HTuple(hv_MinHeight.TupleGreater(
        hv_ImageHeight)))) != 0)
    {
      hv_ResizeFactor.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_ResizeFactor = (((((hv_MinWidth.TupleReal()
          )/hv_ImageWidth)).TupleConcat((hv_MinHeight.TupleReal())/hv_ImageHeight))).TupleMax()
          ;
      }
    }
    hv_TempWidth.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_TempWidth = hv_ImageWidth*hv_ResizeFactor;
    }
    hv_TempHeight.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_TempHeight = hv_ImageHeight*hv_ResizeFactor;
    }
    //Then, shrink window to maximum extents (if necessary).
    if ((int)((new HTuple(hv_MaxWidth.TupleLess(hv_TempWidth))).TupleOr(new HTuple(hv_MaxHeight.TupleLess(
        hv_TempHeight)))) != 0)
    {
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_ResizeFactor = hv_ResizeFactor*((((((hv_MaxWidth.TupleReal()
          )/hv_TempWidth)).TupleConcat((hv_MaxHeight.TupleReal())/hv_TempHeight))).TupleMin()
          );
      hv_ResizeFactor.Dispose();
      hv_ResizeFactor = ExpTmpLocalVar_ResizeFactor;
      }
      }
    }
    hv_WindowWidth.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_WindowWidth = hv_ImageWidth*hv_ResizeFactor;
    }
    hv_WindowHeight.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_WindowHeight = hv_ImageHeight*hv_ResizeFactor;
    }
    //Resize window
    HOperatorSet.SetWindowAttr("background_color","black");
    HOperatorSet.OpenWindow(hv_Row,hv_Column,hv_WindowWidth,hv_WindowHeight,0,"visible","",out hv_WindowHandle);
    HDevWindowStack.Push(hv_WindowHandle);
    if (HDevWindowStack.IsOpen())
    {
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      HOperatorSet.SetPart(HDevWindowStack.GetActive(), 0, 0, hv_ImageHeight-1, hv_ImageWidth-1);
      }
    }

    hv_MinWidth.Dispose();
    hv_MaxWidth.Dispose();
    hv_MinHeight.Dispose();
    hv_MaxHeight.Dispose();
    hv_ResizeFactor.Dispose();
    hv_ImageWidth.Dispose();
    hv_ImageHeight.Dispose();
    hv_TempWidth.Dispose();
    hv_TempHeight.Dispose();
    hv_WindowWidth.Dispose();
    hv_WindowHeight.Dispose();

    return;
  }

  // Chapter: Develop
  // Short Description: Switch dev_update_pc, dev_update_var, and dev_update_window to 'off'. 
  public void dev_update_off ()
  {

    // Initialize local and output iconic variables 
    //This procedure sets different update settings to 'off'.
    //This is useful to get the best performance and reduce overhead.
    //
    // dev_update_pc(...); only in hdevelop
    // dev_update_var(...); only in hdevelop
    // dev_update_window(...); only in hdevelop


    return;
  }

  // Chapter: Graphics / Text
  // Short Description: Write one or multiple text messages. 
  public void disp_message (HTuple hv_WindowHandle, HTuple hv_String, HTuple hv_CoordSystem, 
      HTuple hv_Row, HTuple hv_Column, HTuple hv_Color, HTuple hv_Box)
  {



    // Local iconic variables 

    // Local control variables 

    HTuple hv_GenParamName = new HTuple(), hv_GenParamValue = new HTuple();
    HTuple   hv_Color_COPY_INP_TMP = new HTuple(hv_Color);
    HTuple   hv_Column_COPY_INP_TMP = new HTuple(hv_Column);
    HTuple   hv_CoordSystem_COPY_INP_TMP = new HTuple(hv_CoordSystem);
    HTuple   hv_Row_COPY_INP_TMP = new HTuple(hv_Row);

    // Initialize local and output iconic variables 
    //This procedure displays text in a graphics window.
    //
    //Input parameters:
    //WindowHandle: The WindowHandle of the graphics window, where
    //   the message should be displayed.
    //String: A tuple of strings containing the text messages to be displayed.
    //CoordSystem: If set to 'window', the text position is given
    //   with respect to the window coordinate system.
    //   If set to 'image', image coordinates are used.
    //   (This may be useful in zoomed images.)
    //Row: The row coordinate of the desired text position.
    //   You can pass a single value or a tuple of values.
    //   See the explanation below.
    //   Default: 12.
    //Column: The column coordinate of the desired text position.
    //   You can pass a single value or a tuple of values.
    //   See the explanation below.
    //   Default: 12.
    //Color: defines the color of the text as string.
    //   If set to [] or '' the currently set color is used.
    //   If a tuple of strings is passed, the colors are used cyclically
    //   for every text position defined by Row and Column,
    //   or every new text line in case of |Row| == |Column| == 1.
    //Box: A tuple controlling a possible box surrounding the text.
    //   Its entries:
    //   - Box[0]: Controls the box and its color. Possible values:
    //     -- 'true' (Default): An orange box is displayed.
    //     -- 'false': No box is displayed.
    //     -- color string: A box is displayed in the given color, e.g., 'white', '#FF00CC'.
    //   - Box[1] (Optional): Controls the shadow of the box. Possible values:
    //     -- 'true' (Default): A shadow is displayed in
    //               darker orange if Box[0] is not a color and in 'white' otherwise.
    //     -- 'false': No shadow is displayed.
    //     -- color string: A shadow is displayed in the given color, e.g., 'white', '#FF00CC'.
    //
    //It is possible to display multiple text strings in a single call.
    //In this case, some restrictions apply on the
    //parameters String, Row, and Column:
    //They can only have either 1 entry or n entries.
    //Behavior in the different cases:
    //   - Multiple text positions are specified, i.e.,
    //       - |Row| == n, |Column| == n
    //       - |Row| == n, |Column| == 1
    //       - |Row| == 1, |Column| == n
    //     In this case we distinguish:
    //       - |String| == n: Each element of String is displayed
    //                        at the corresponding position.
    //       - |String| == 1: String is displayed n times
    //                        at the corresponding positions.
    //   - Exactly one text position is specified,
    //      i.e., |Row| == |Column| == 1:
    //      Each element of String is display in a new textline.
    //
    //
    //Convert the parameters for disp_text.
    if ((int)((new HTuple(hv_Row_COPY_INP_TMP.TupleEqual(new HTuple()))).TupleOr(
        new HTuple(hv_Column_COPY_INP_TMP.TupleEqual(new HTuple())))) != 0)
    {

      hv_Color_COPY_INP_TMP.Dispose();
      hv_Column_COPY_INP_TMP.Dispose();
      hv_CoordSystem_COPY_INP_TMP.Dispose();
      hv_Row_COPY_INP_TMP.Dispose();
      hv_GenParamName.Dispose();
      hv_GenParamValue.Dispose();

      return;
    }
    if ((int)(new HTuple(hv_Row_COPY_INP_TMP.TupleEqual(-1))) != 0)
    {
      hv_Row_COPY_INP_TMP.Dispose();
      hv_Row_COPY_INP_TMP = 12;
    }
    if ((int)(new HTuple(hv_Column_COPY_INP_TMP.TupleEqual(-1))) != 0)
    {
      hv_Column_COPY_INP_TMP.Dispose();
      hv_Column_COPY_INP_TMP = 12;
    }
    //
    //Convert the parameter Box to generic parameters.
    hv_GenParamName.Dispose();
    hv_GenParamName = new HTuple();
    hv_GenParamValue.Dispose();
    hv_GenParamValue = new HTuple();
    if ((int)(new HTuple((new HTuple(hv_Box.TupleLength())).TupleGreater(0))) != 0)
    {
      if ((int)(new HTuple(((hv_Box.TupleSelect(0))).TupleEqual("false"))) != 0)
      {
        //Display no box
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_GenParamName = hv_GenParamName.TupleConcat(
            "box");
        hv_GenParamName.Dispose();
        hv_GenParamName = ExpTmpLocalVar_GenParamName;
        }
        }
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_GenParamValue = hv_GenParamValue.TupleConcat(
            "false");
        hv_GenParamValue.Dispose();
        hv_GenParamValue = ExpTmpLocalVar_GenParamValue;
        }
        }
      }
      else if ((int)(new HTuple(((hv_Box.TupleSelect(0))).TupleNotEqual("true"))) != 0)
      {
        //Set a color other than the default.
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_GenParamName = hv_GenParamName.TupleConcat(
            "box_color");
        hv_GenParamName.Dispose();
        hv_GenParamName = ExpTmpLocalVar_GenParamName;
        }
        }
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_GenParamValue = hv_GenParamValue.TupleConcat(
            hv_Box.TupleSelect(0));
        hv_GenParamValue.Dispose();
        hv_GenParamValue = ExpTmpLocalVar_GenParamValue;
        }
        }
      }
    }
    if ((int)(new HTuple((new HTuple(hv_Box.TupleLength())).TupleGreater(1))) != 0)
    {
      if ((int)(new HTuple(((hv_Box.TupleSelect(1))).TupleEqual("false"))) != 0)
      {
        //Display no shadow.
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_GenParamName = hv_GenParamName.TupleConcat(
            "shadow");
        hv_GenParamName.Dispose();
        hv_GenParamName = ExpTmpLocalVar_GenParamName;
        }
        }
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_GenParamValue = hv_GenParamValue.TupleConcat(
            "false");
        hv_GenParamValue.Dispose();
        hv_GenParamValue = ExpTmpLocalVar_GenParamValue;
        }
        }
      }
      else if ((int)(new HTuple(((hv_Box.TupleSelect(1))).TupleNotEqual("true"))) != 0)
      {
        //Set a shadow color other than the default.
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_GenParamName = hv_GenParamName.TupleConcat(
            "shadow_color");
        hv_GenParamName.Dispose();
        hv_GenParamName = ExpTmpLocalVar_GenParamName;
        }
        }
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_GenParamValue = hv_GenParamValue.TupleConcat(
            hv_Box.TupleSelect(1));
        hv_GenParamValue.Dispose();
        hv_GenParamValue = ExpTmpLocalVar_GenParamValue;
        }
        }
      }
    }
    //Restore default CoordSystem behavior.
    if ((int)(new HTuple(hv_CoordSystem_COPY_INP_TMP.TupleNotEqual("window"))) != 0)
    {
      hv_CoordSystem_COPY_INP_TMP.Dispose();
      hv_CoordSystem_COPY_INP_TMP = "image";
    }
    //
    if ((int)(new HTuple(hv_Color_COPY_INP_TMP.TupleEqual(""))) != 0)
    {
      //disp_text does not accept an empty string for Color.
      hv_Color_COPY_INP_TMP.Dispose();
      hv_Color_COPY_INP_TMP = new HTuple();
    }
    //
    HOperatorSet.DispText(hv_WindowHandle, hv_String, hv_CoordSystem_COPY_INP_TMP, 
        hv_Row_COPY_INP_TMP, hv_Column_COPY_INP_TMP, hv_Color_COPY_INP_TMP, hv_GenParamName, 
        hv_GenParamValue);

    hv_Color_COPY_INP_TMP.Dispose();
    hv_Column_COPY_INP_TMP.Dispose();
    hv_CoordSystem_COPY_INP_TMP.Dispose();
    hv_Row_COPY_INP_TMP.Dispose();
    hv_GenParamName.Dispose();
    hv_GenParamValue.Dispose();

    return;
  }

  // Local procedures 
  public void Border_processing_function (HObject ho_weichuli_wangge, HObject ho_Image, 
      out HObject ho_biankaung_shuxian, out HObject ho_biankuang_hengxian, out HObject ho_biankuang, 
      out HObject ho_chuli_wangge, out HObject ho_maoci_wangge, out HObject ho_jiacu_hengxian)
  {



    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_closing_weichuli_wangge, ho_biankaung_shuxian_0;
    HObject ho_biankaung_shuxian_1, ho_old_lisan_biankaung_shuxian;
    HObject ho_lisan_biankaung_shuxian, ho_RegionFillUp1, ho_biankuang_hengxian_0;
    HObject ho_RegionDilation, ho_RegionOpening, ho_ConnectedRegions;
    HObject ho_SelectedRegions, ho_RegionFillUp, ho_RegionOpening1;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_biankaung_shuxian);
    HOperatorSet.GenEmptyObj(out ho_biankuang_hengxian);
    HOperatorSet.GenEmptyObj(out ho_biankuang);
    HOperatorSet.GenEmptyObj(out ho_chuli_wangge);
    HOperatorSet.GenEmptyObj(out ho_maoci_wangge);
    HOperatorSet.GenEmptyObj(out ho_jiacu_hengxian);
    HOperatorSet.GenEmptyObj(out ho_closing_weichuli_wangge);
    HOperatorSet.GenEmptyObj(out ho_biankaung_shuxian_0);
    HOperatorSet.GenEmptyObj(out ho_biankaung_shuxian_1);
    HOperatorSet.GenEmptyObj(out ho_old_lisan_biankaung_shuxian);
    HOperatorSet.GenEmptyObj(out ho_lisan_biankaung_shuxian);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp1);
    HOperatorSet.GenEmptyObj(out ho_biankuang_hengxian_0);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
    //*着手形成封闭框
    //*处理竖线
    ho_closing_weichuli_wangge.Dispose();
    HOperatorSet.ClosingCircle(ho_weichuli_wangge, out ho_closing_weichuli_wangge, 
        1);
    ho_biankaung_shuxian_0.Dispose();
    HOperatorSet.OpeningRectangle1(ho_closing_weichuli_wangge, out ho_biankaung_shuxian_0, 
        1, 20);
    ho_biankaung_shuxian_1.Dispose();
    HOperatorSet.OpeningRectangle1(ho_biankaung_shuxian_0, out ho_biankaung_shuxian_1, 
        1, 50);
    ho_old_lisan_biankaung_shuxian.Dispose();
    HOperatorSet.Connection(ho_biankaung_shuxian_1, out ho_old_lisan_biankaung_shuxian
        );

    ho_lisan_biankaung_shuxian.Dispose();
    HOperatorSet.SelectShape(ho_old_lisan_biankaung_shuxian, out ho_lisan_biankaung_shuxian, 
        "height", "and", 50, 99999);
    //closing_circle (weichuli_wangge, closing_weichuli_wangge, 1)


    //*把横着的连接区域连接一下
    ho_RegionFillUp1.Dispose();
    HOperatorSet.FillUpShape(ho_weichuli_wangge, out ho_RegionFillUp1, "area", 1, 
        1);
    //difference (RegionFillUp1, biankaung_shuxian_1, RegionDifference)
    ho_biankuang_hengxian_0.Dispose();
    HOperatorSet.OpeningRectangle1(ho_weichuli_wangge, out ho_biankuang_hengxian_0, 
        20, 1);

    ho_RegionDilation.Dispose();
    HOperatorSet.DilationRectangle1(ho_biankuang_hengxian_0, out ho_RegionDilation, 
        5, 1);
    ho_RegionOpening.Dispose();
    HOperatorSet.OpeningRectangle1(ho_RegionDilation, out ho_RegionOpening, 35, 1);
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
    ho_SelectedRegions.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "width", 
        "and", 60, 99999);
    ho_jiacu_hengxian.Dispose();
    HOperatorSet.DilationRectangle1(ho_SelectedRegions, out ho_jiacu_hengxian, 35, 
        1);
    //*得到处理后的边框
    ho_biankaung_shuxian.Dispose();
    HOperatorSet.Union1(ho_lisan_biankaung_shuxian, out ho_biankaung_shuxian);
    ho_biankuang_hengxian.Dispose();
    HOperatorSet.Union1(ho_SelectedRegions, out ho_biankuang_hengxian);
    //union2 (biankaung_shuxian, biankuang_hengxian, maoci_wangge)
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.Union1(ho_jiacu_hengxian, out ExpTmpOutVar_0);
    ho_jiacu_hengxian.Dispose();
    ho_jiacu_hengxian = ExpTmpOutVar_0;
    }
    ho_maoci_wangge.Dispose();
    HOperatorSet.Union2(ho_jiacu_hengxian, ho_biankaung_shuxian, out ho_maoci_wangge
        );
    //closing_rectangle1 (maoci_wangge, chuli_wangge_1, 1, 5)
    //closing_rectangle1 (chuli_wangge_1, chuli_wangge_2, 5, 1)

    //*得到处理后的网格
    ho_RegionFillUp.Dispose();
    HOperatorSet.FillUp(ho_maoci_wangge, out ho_RegionFillUp);
    ho_RegionOpening1.Dispose();
    HOperatorSet.OpeningRectangle1(ho_RegionFillUp, out ho_RegionOpening1, 1, 10);
    ho_biankuang.Dispose();
    HOperatorSet.OpeningRectangle1(ho_RegionOpening1, out ho_biankuang, 10, 1);
    ho_chuli_wangge.Dispose();
    HOperatorSet.Intersection(ho_biankuang, ho_maoci_wangge, out ho_chuli_wangge);


    //union1 (jiacu_hengxian, jiacu_hengxian)
    //union2 (jiacu_hengxian, biankaung_shuxian, maoci_wangge)


    ho_closing_weichuli_wangge.Dispose();
    ho_biankaung_shuxian_0.Dispose();
    ho_biankaung_shuxian_1.Dispose();
    ho_old_lisan_biankaung_shuxian.Dispose();
    ho_lisan_biankaung_shuxian.Dispose();
    ho_RegionFillUp1.Dispose();
    ho_biankuang_hengxian_0.Dispose();
    ho_RegionDilation.Dispose();
    ho_RegionOpening.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_SelectedRegions.Dispose();
    ho_RegionFillUp.Dispose();
    ho_RegionOpening1.Dispose();


    return;
  }

  public void Chip_marking (HObject ho_Image, HObject ho_neibu_modian, HObject ho_waibu_modian, 
      HObject ho_neibu_wafer, out HObject ho_Good_wafer, out HObject ho_Bad_wafer, 
      out HTuple hv_Good_wafer_num, out HTuple hv_Bad_wafer_num, out HTuple hv_Total_wafer_num, 
      out HTuple hv_Bad_wafer_num_inside)
  {



    // Local iconic variables 

    HObject ho_Total_wafer;

    // Local control variables 

    HTuple hv_waibu_modian_num = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_Good_wafer);
    HOperatorSet.GenEmptyObj(out ho_Bad_wafer);
    HOperatorSet.GenEmptyObj(out ho_Total_wafer);
    hv_Good_wafer_num = new HTuple();
    hv_Bad_wafer_num = new HTuple();
    hv_Total_wafer_num = new HTuple();
    hv_Bad_wafer_num_inside = new HTuple();

    //好坏的墨点标记
    ho_Total_wafer.Dispose();
    HOperatorSet.Connection(ho_neibu_wafer, out ho_Total_wafer);
    ho_Bad_wafer.Dispose();
    HOperatorSet.SelectShapeProto(ho_Total_wafer, ho_neibu_modian, out ho_Bad_wafer, 
        "overlaps_abs", 1, 100);
    ho_Good_wafer.Dispose();
    HOperatorSet.Difference(ho_Total_wafer, ho_Bad_wafer, out ho_Good_wafer);



    hv_Bad_wafer_num_inside.Dispose();
    HOperatorSet.CountObj(ho_Bad_wafer, out hv_Bad_wafer_num_inside);
    hv_Total_wafer_num.Dispose();
    HOperatorSet.CountObj(ho_Total_wafer, out hv_Total_wafer_num);
    hv_waibu_modian_num.Dispose();
    HOperatorSet.CountObj(ho_waibu_modian, out hv_waibu_modian_num);
    hv_Bad_wafer_num.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Bad_wafer_num = hv_Bad_wafer_num_inside+hv_waibu_modian_num;
    }
    hv_Good_wafer_num.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Good_wafer_num = hv_Total_wafer_num-hv_Bad_wafer_num_inside;
    }







    //stop ()
    ho_Total_wafer.Dispose();

    hv_waibu_modian_num.Dispose();

    return;
  }

  public void counter_connect (HObject ho_RegionIntersection, out HObject ho_weichuli_line_region, 
      out HObject ho_weichuli_line_xld, HTuple hv_Width, HTuple hv_Height, HTuple hv_Min, 
      HTuple hv_kuan, HTuple hv_gao)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_BinImage, ho_ProjImage, ho_tmpReg=null;
    HObject ho_Region3, ho_Region3_Moved, ho_ConnectedRegions;
    HObject ho_SingleRegion=null, ho_RegionBlock=null, ho_Skeleton=null;
    HObject ho_ConnectedSkeletons=null, ho_Contours=null, ho_SortedXLDs=null;
    HObject ho_Obj=null, ho_Obj2=null, ho_xld_link=null, ho_RegionTmp=null;
    HObject ho_Line=null, ho_Region=null;

    // Local copy input parameter variables 
    HObject ho_RegionIntersection_COPY_INP_TMP;
    ho_RegionIntersection_COPY_INP_TMP = new HObject(ho_RegionIntersection);



    // Local control variables 

    HTuple hv_HorProjection = new HTuple(), hv_VertProjection = new HTuple();
    HTuple hv_ProjLen = new HTuple(), hv_ProjHeight = new HTuple();
    HTuple hv_Col = new HTuple(), hv_GrayVal = new HTuple();
    HTuple hv_BarHeight = new HTuple(), hv_Row1_1 = new HTuple();
    HTuple hv_Col1_1 = new HTuple(), hv_Row1_2 = new HTuple();
    HTuple hv_Col1_2 = new HTuple(), hv_Row2_1 = new HTuple();
    HTuple hv_Col2_1 = new HTuple(), hv_Col2_2 = new HTuple();
    HTuple hv_OffsetRow = new HTuple(), hv_OffsetCol = new HTuple();
    HTuple hv_Number1 = new HTuple(), hv_Index1 = new HTuple();
    HTuple hv_Number = new HTuple(), hv_Used = new HTuple();
    HTuple hv_i = new HTuple(), hv_Rows = new HTuple(), hv_Cols = new HTuple();
    HTuple hv_MinRow = new HTuple(), hv_Indices = new HTuple();
    HTuple hv_Index = new HTuple(), hv_Len = new HTuple();
    HTuple hv_RowPart1 = new HTuple(), hv_ColPart1 = new HTuple();
    HTuple hv_RowPart2 = new HTuple(), hv_ColPart2 = new HTuple();
    HTuple hv_RowRearranged = new HTuple(), hv_ColRearranged = new HTuple();
    HTuple hv_MaxRow = new HTuple(), hv_Indices2 = new HTuple();
    HTuple hv_Index2 = new HTuple(), hv_AllRows = new HTuple();
    HTuple hv_AllCols = new HTuple(), hv_LastMaxRow = new HTuple();
    HTuple hv_j = new HTuple(), hv_R2 = new HTuple(), hv_C2 = new HTuple();
    HTuple hv_MinRow2 = new HTuple(), hv_Ind2 = new HTuple();
    HTuple hv_Idx2 = new HTuple(), hv_MinCol2 = new HTuple();
    HTuple hv_L2 = new HTuple(), hv_R21 = new HTuple(), hv_C21 = new HTuple();
    HTuple hv_R22 = new HTuple(), hv_C22 = new HTuple(), hv_Rr = new HTuple();
    HTuple hv_Cr = new HTuple(), hv_MaxRow2 = new HTuple();
    HTuple hv_Ind2b = new HTuple(), hv_Idx2b = new HTuple();
    HTuple hv_DistLine = new HTuple(), hv_DirOK = new HTuple();
    HTuple hv_NumClean = new HTuple(), hv_k = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_region);
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_xld);
    HOperatorSet.GenEmptyObj(out ho_BinImage);
    HOperatorSet.GenEmptyObj(out ho_ProjImage);
    HOperatorSet.GenEmptyObj(out ho_tmpReg);
    HOperatorSet.GenEmptyObj(out ho_Region3);
    HOperatorSet.GenEmptyObj(out ho_Region3_Moved);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_SingleRegion);
    HOperatorSet.GenEmptyObj(out ho_RegionBlock);
    HOperatorSet.GenEmptyObj(out ho_Skeleton);
    HOperatorSet.GenEmptyObj(out ho_ConnectedSkeletons);
    HOperatorSet.GenEmptyObj(out ho_Contours);
    HOperatorSet.GenEmptyObj(out ho_SortedXLDs);
    HOperatorSet.GenEmptyObj(out ho_Obj);
    HOperatorSet.GenEmptyObj(out ho_Obj2);
    HOperatorSet.GenEmptyObj(out ho_xld_link);
    HOperatorSet.GenEmptyObj(out ho_RegionTmp);
    HOperatorSet.GenEmptyObj(out ho_Line);
    HOperatorSet.GenEmptyObj(out ho_Region);
    //=====================================================
    //1. 形态学预处理
    //=====================================================
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.OpeningRectangle1(ho_RegionIntersection_COPY_INP_TMP, out ExpTmpOutVar_0, 
        1, 5);
    ho_RegionIntersection_COPY_INP_TMP.Dispose();
    ho_RegionIntersection_COPY_INP_TMP = ExpTmpOutVar_0;
    }

    //=====================================================
    //2. 投影生成二值图（竖线）
    //=====================================================
    ho_BinImage.Dispose();
    HOperatorSet.RegionToBin(ho_RegionIntersection_COPY_INP_TMP, out ho_BinImage, 
        255, 0, hv_Width, hv_Height);

    hv_HorProjection.Dispose();hv_VertProjection.Dispose();
    HOperatorSet.GrayProjections(ho_RegionIntersection_COPY_INP_TMP, ho_BinImage, 
        "simple", out hv_HorProjection, out hv_VertProjection);

    hv_ProjLen.Dispose();
    HOperatorSet.TupleLength(hv_VertProjection, out hv_ProjLen);

    hv_ProjHeight.Dispose();
    hv_ProjHeight = new HTuple(hv_Height);

    //?? 修复点：宽高顺序必须正确
    ho_ProjImage.Dispose();
    HOperatorSet.GenImageConst(out ho_ProjImage, "byte", hv_ProjLen, hv_ProjHeight);

    HTuple end_val19 = hv_ProjLen-1;
    HTuple step_val19 = 1;
    for (hv_Col=0; hv_Col.Continue(end_val19, step_val19); hv_Col = hv_Col.TupleAdd(step_val19))
    {

      hv_GrayVal.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_GrayVal = hv_VertProjection.TupleSelect(
          hv_Col);
      }
      hv_BarHeight.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_BarHeight = (((hv_GrayVal*hv_ProjHeight)/255.0)).TupleInt()
          ;
      }

      if ((int)(new HTuple(hv_BarHeight.TupleGreater(0))) != 0)
      {
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        ho_tmpReg.Dispose();
        HOperatorSet.GenRectangle1(out ho_tmpReg, hv_ProjHeight-hv_BarHeight, hv_Col, 
            hv_ProjHeight-1, hv_Col);
        }
        {
        HObject ExpTmpOutVar_0;
        HOperatorSet.PaintRegion(ho_tmpReg, ho_ProjImage, out ExpTmpOutVar_0, 255, 
            "fill");
        ho_ProjImage.Dispose();
        ho_ProjImage = ExpTmpOutVar_0;
        }
      }

    }

    ho_Region3.Dispose();
    HOperatorSet.Threshold(ho_ProjImage, out ho_Region3, 128, 255);

    //=====================================================
    //3. 对齐
    //=====================================================
    hv_Row1_1.Dispose();hv_Col1_1.Dispose();hv_Row1_2.Dispose();hv_Col1_2.Dispose();
    HOperatorSet.SmallestRectangle1(ho_Region3, out hv_Row1_1, out hv_Col1_1, out hv_Row1_2, 
        out hv_Col1_2);
    hv_Row2_1.Dispose();hv_Col2_1.Dispose();hv_Col2_2.Dispose();hv_Col2_2.Dispose();
    HOperatorSet.SmallestRectangle1(ho_RegionIntersection_COPY_INP_TMP, out hv_Row2_1, 
        out hv_Col2_1, out hv_Col2_2, out hv_Col2_2);

    hv_OffsetRow.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_OffsetRow = hv_Row1_1-hv_Row2_1;
    }
    hv_OffsetCol.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_OffsetCol = hv_Col1_1-hv_Col2_1;
    }

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Region3_Moved.Dispose();
    HOperatorSet.MoveRegion(ho_Region3, out ho_Region3_Moved, -hv_OffsetRow, -hv_OffsetCol);
    }

    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_Region3_Moved, out ho_ConnectedRegions);

    hv_Number1.Dispose();
    HOperatorSet.CountObj(ho_ConnectedRegions, out hv_Number1);

    ho_weichuli_line_region.Dispose();
    HOperatorSet.GenEmptyRegion(out ho_weichuli_line_region);
    ho_weichuli_line_xld.Dispose();
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_xld);

    if ((int)(new HTuple(hv_Number1.TupleLess(1))) != 0)
    {
      ho_RegionIntersection_COPY_INP_TMP.Dispose();
      ho_BinImage.Dispose();
      ho_ProjImage.Dispose();
      ho_tmpReg.Dispose();
      ho_Region3.Dispose();
      ho_Region3_Moved.Dispose();
      ho_ConnectedRegions.Dispose();
      ho_SingleRegion.Dispose();
      ho_RegionBlock.Dispose();
      ho_Skeleton.Dispose();
      ho_ConnectedSkeletons.Dispose();
      ho_Contours.Dispose();
      ho_SortedXLDs.Dispose();
      ho_Obj.Dispose();
      ho_Obj2.Dispose();
      ho_xld_link.Dispose();
      ho_RegionTmp.Dispose();
      ho_Line.Dispose();
      ho_Region.Dispose();

      hv_HorProjection.Dispose();
      hv_VertProjection.Dispose();
      hv_ProjLen.Dispose();
      hv_ProjHeight.Dispose();
      hv_Col.Dispose();
      hv_GrayVal.Dispose();
      hv_BarHeight.Dispose();
      hv_Row1_1.Dispose();
      hv_Col1_1.Dispose();
      hv_Row1_2.Dispose();
      hv_Col1_2.Dispose();
      hv_Row2_1.Dispose();
      hv_Col2_1.Dispose();
      hv_Col2_2.Dispose();
      hv_OffsetRow.Dispose();
      hv_OffsetCol.Dispose();
      hv_Number1.Dispose();
      hv_Index1.Dispose();
      hv_Number.Dispose();
      hv_Used.Dispose();
      hv_i.Dispose();
      hv_Rows.Dispose();
      hv_Cols.Dispose();
      hv_MinRow.Dispose();
      hv_Indices.Dispose();
      hv_Index.Dispose();
      hv_Len.Dispose();
      hv_RowPart1.Dispose();
      hv_ColPart1.Dispose();
      hv_RowPart2.Dispose();
      hv_ColPart2.Dispose();
      hv_RowRearranged.Dispose();
      hv_ColRearranged.Dispose();
      hv_MaxRow.Dispose();
      hv_Indices2.Dispose();
      hv_Index2.Dispose();
      hv_AllRows.Dispose();
      hv_AllCols.Dispose();
      hv_LastMaxRow.Dispose();
      hv_j.Dispose();
      hv_R2.Dispose();
      hv_C2.Dispose();
      hv_MinRow2.Dispose();
      hv_Ind2.Dispose();
      hv_Idx2.Dispose();
      hv_MinCol2.Dispose();
      hv_L2.Dispose();
      hv_R21.Dispose();
      hv_C21.Dispose();
      hv_R22.Dispose();
      hv_C22.Dispose();
      hv_Rr.Dispose();
      hv_Cr.Dispose();
      hv_MaxRow2.Dispose();
      hv_Ind2b.Dispose();
      hv_Idx2b.Dispose();
      hv_DistLine.Dispose();
      hv_DirOK.Dispose();
      hv_NumClean.Dispose();
      hv_k.Dispose();

      return;
    }

    //=====================================================
    //4. 外层：分块处理（竖线仿横线结构）
    //=====================================================
    HTuple end_val58 = hv_Number1;
    HTuple step_val58 = 1;
    for (hv_Index1=1; hv_Index1.Continue(end_val58, step_val58); hv_Index1 = hv_Index1.TupleAdd(step_val58))
    {

      ho_SingleRegion.Dispose();
      HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_SingleRegion, hv_Index1);

      ho_RegionBlock.Dispose();
      HOperatorSet.Intersection(ho_SingleRegion, ho_RegionIntersection_COPY_INP_TMP, 
          out ho_RegionBlock);

      ho_Skeleton.Dispose();
      HOperatorSet.Skeleton(ho_RegionBlock, out ho_Skeleton);
      ho_ConnectedSkeletons.Dispose();
      HOperatorSet.Connection(ho_Skeleton, out ho_ConnectedSkeletons);

      ho_Contours.Dispose();
      HOperatorSet.GenContourRegionXld(ho_ConnectedSkeletons, out ho_Contours, "center");

      //?? 竖线关键修正：必须 row 排序（仿横线结构）
      ho_SortedXLDs.Dispose();
      HOperatorSet.SortContoursXld(ho_Contours, out ho_SortedXLDs, "upper_left", 
          "true", "row");

      hv_Number.Dispose();
      HOperatorSet.CountObj(ho_SortedXLDs, out hv_Number);
      hv_Used.Dispose();
      HOperatorSet.TupleGenConst(hv_Number, 0, out hv_Used);

      //=================================================
      //块内拼接（完全仿横线结构）
      //=================================================
      HTuple end_val78 = hv_Number;
      HTuple step_val78 = 1;
      for (hv_i=1; hv_i.Continue(end_val78, step_val78); hv_i = hv_i.TupleAdd(step_val78))
      {

        if ((int)(new HTuple(((hv_Used.TupleSelect(hv_i-1))).TupleEqual(1))) != 0)
        {

        }
        else
        {

          ho_Obj.Dispose();
          HOperatorSet.SelectObj(ho_SortedXLDs, out ho_Obj, hv_i);
          hv_Rows.Dispose();hv_Cols.Dispose();
          HOperatorSet.GetContourXld(ho_Obj, out hv_Rows, out hv_Cols);

          //-----------------------------
          //起点重排（竖线：用 ROW）
          //-----------------------------
          hv_MinRow.Dispose();
          HOperatorSet.TupleMin(hv_Rows, out hv_MinRow);
          hv_Indices.Dispose();
          HOperatorSet.TupleFind(hv_Rows, hv_MinRow, out hv_Indices);

          if ((int)(new HTuple((new HTuple(hv_Indices.TupleLength())).TupleEqual(
              0))) != 0)
          {
            continue;
          }

          hv_Index.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_Index = hv_Indices.TupleSelect(
              0);
          }

          hv_Len.Dispose();
          HOperatorSet.TupleLength(hv_Rows, out hv_Len);

          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_RowPart1.Dispose();
          HOperatorSet.TupleSelectRange(hv_Rows, hv_Index, hv_Len-1, out hv_RowPart1);
          }
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_ColPart1.Dispose();
          HOperatorSet.TupleSelectRange(hv_Cols, hv_Index, hv_Len-1, out hv_ColPart1);
          }

          if ((int)(new HTuple(hv_Index.TupleGreater(0))) != 0)
          {
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
            hv_RowPart2.Dispose();
            HOperatorSet.TupleSelectRange(hv_Rows, 0, hv_Index-1, out hv_RowPart2);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
            hv_ColPart2.Dispose();
            HOperatorSet.TupleSelectRange(hv_Cols, 0, hv_Index-1, out hv_ColPart2);
            }
          }
          else
          {
            hv_RowPart2.Dispose();
            hv_RowPart2 = new HTuple();
            hv_ColPart2.Dispose();
            hv_ColPart2 = new HTuple();
          }

          hv_RowRearranged.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_RowRearranged = new HTuple();
          hv_RowRearranged = hv_RowRearranged.TupleConcat(hv_RowPart1, hv_RowPart2);
          }
          hv_ColRearranged.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_ColRearranged = new HTuple();
          hv_ColRearranged = hv_ColRearranged.TupleConcat(hv_ColPart1, hv_ColPart2);
          }

          hv_MaxRow.Dispose();
          HOperatorSet.TupleMax(hv_Rows, out hv_MaxRow);
          hv_Indices2.Dispose();
          HOperatorSet.TupleFind(hv_Rows, hv_MaxRow, out hv_Indices2);

          if ((int)(new HTuple((new HTuple(hv_Indices2.TupleLength())).TupleEqual(
              0))) != 0)
          {
            continue;
          }

          hv_Index2.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_Index2 = hv_Indices2.TupleSelect(
              0);
          }

          hv_Rows.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_Rows = hv_RowRearranged.TupleSelectRange(
              0,hv_Index2);
          }
          hv_Cols.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_Cols = hv_ColRearranged.TupleSelectRange(
              0,hv_Index2);
          }

          hv_AllRows.Dispose();
          hv_AllRows = new HTuple(hv_Rows);
          hv_AllCols.Dispose();
          hv_AllCols = new HTuple(hv_Cols);

          hv_LastMaxRow.Dispose();
          hv_LastMaxRow = new HTuple(hv_MaxRow);
          if (hv_Used == null)
            hv_Used = new HTuple();
          hv_Used[hv_i-1] = 1;

          //=================================================
          //关键拼接逻辑（竖线仿横线）
          //=================================================
          HTuple end_val136 = hv_Number;
          HTuple step_val136 = 1;
          for (hv_j=hv_i+1; hv_j.Continue(end_val136, step_val136); hv_j = hv_j.TupleAdd(step_val136))
          {

            if ((int)(new HTuple(((hv_Used.TupleSelect(hv_j-1))).TupleEqual(1))) != 0)
            {

            }
            else
            {

              ho_Obj2.Dispose();
              HOperatorSet.SelectObj(ho_SortedXLDs, out ho_Obj2, hv_j);
              hv_R2.Dispose();hv_C2.Dispose();
              HOperatorSet.GetContourXld(ho_Obj2, out hv_R2, out hv_C2);

              hv_MinRow2.Dispose();
              HOperatorSet.TupleMin(hv_R2, out hv_MinRow2);
              hv_Ind2.Dispose();
              HOperatorSet.TupleFind(hv_R2, hv_MinRow2, out hv_Ind2);

              if ((int)(new HTuple((new HTuple(hv_Ind2.TupleLength())).TupleEqual(
                  0))) != 0)
              {
                continue;
              }

              hv_Idx2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_Idx2 = hv_Ind2.TupleSelect(
                  0);
              }

              hv_MinRow2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_MinRow2 = hv_R2.TupleSelect(
                  hv_Idx2);
              }
              hv_MinCol2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_MinCol2 = hv_C2.TupleSelect(
                  hv_Idx2);
              }

              hv_L2.Dispose();
              HOperatorSet.TupleLength(hv_R2, out hv_L2);

              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_R21.Dispose();
              HOperatorSet.TupleSelectRange(hv_R2, hv_Idx2, hv_L2-1, out hv_R21);
              }
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_C21.Dispose();
              HOperatorSet.TupleSelectRange(hv_C2, hv_Idx2, hv_L2-1, out hv_C21);
              }

              if ((int)(new HTuple(hv_Idx2.TupleGreater(0))) != 0)
              {
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                hv_R22.Dispose();
                HOperatorSet.TupleSelectRange(hv_R2, 0, hv_Idx2-1, out hv_R22);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                hv_C22.Dispose();
                HOperatorSet.TupleSelectRange(hv_C2, 0, hv_Idx2-1, out hv_C22);
                }
              }
              else
              {
                hv_R22.Dispose();
                hv_R22 = new HTuple();
                hv_C22.Dispose();
                hv_C22 = new HTuple();
              }

              hv_Rr.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_Rr = new HTuple();
              hv_Rr = hv_Rr.TupleConcat(hv_R21, hv_R22);
              }
              hv_Cr.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_Cr = new HTuple();
              hv_Cr = hv_Cr.TupleConcat(hv_C21, hv_C22);
              }

              hv_MaxRow2.Dispose();
              HOperatorSet.TupleMax(hv_Rr, out hv_MaxRow2);
              hv_Ind2b.Dispose();
              HOperatorSet.TupleFind(hv_Rr, hv_MaxRow2, out hv_Ind2b);

              if ((int)(new HTuple((new HTuple(hv_Ind2b.TupleLength())).TupleEqual(
                  0))) != 0)
              {
                continue;
              }

              hv_Idx2b.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_Idx2b = hv_Ind2b.TupleSelect(
                  0);
              }

              hv_R2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_R2 = hv_Rr.TupleSelectRange(
                  0,hv_Idx2b);
              }
              hv_C2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_C2 = hv_Cr.TupleSelectRange(
                  0,hv_Idx2b);
              }

              //-------------------------
              //距离判断（仿横线）
              //-------------------------
              if ((int)(new HTuple((new HTuple(hv_AllRows.TupleLength())).TupleGreater(
                  1))) != 0)
              {
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                hv_DistLine.Dispose();
                HOperatorSet.DistancePl(hv_MinRow2, hv_MinCol2, hv_AllRows.TupleSelect(
                    0), hv_AllCols.TupleSelect(0), hv_AllRows.TupleSelect((new HTuple(hv_AllRows.TupleLength()
                    ))-1), hv_AllCols.TupleSelect((new HTuple(hv_AllCols.TupleLength()
                    ))-1), out hv_DistLine);
                }
              }
              else
              {
                hv_DistLine.Dispose();
                hv_DistLine = 999999;
              }

              hv_DirOK.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_DirOK = new HTuple(hv_MinRow2.TupleGreater(
                  hv_LastMaxRow-20));
              }

              if ((int)(hv_DirOK.TupleAnd(new HTuple(hv_DistLine.TupleLess(hv_kuan)))) != 0)
              {

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                {
                HTuple 
                  ExpTmpLocalVar_AllRows = hv_AllRows.TupleConcat(
                    hv_R2);
                hv_AllRows.Dispose();
                hv_AllRows = ExpTmpLocalVar_AllRows;
                }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                {
                HTuple 
                  ExpTmpLocalVar_AllCols = hv_AllCols.TupleConcat(
                    hv_C2);
                hv_AllCols.Dispose();
                hv_AllCols = ExpTmpLocalVar_AllCols;
                }
                }

                if (hv_Used == null)
                  hv_Used = new HTuple();
                hv_Used[hv_j-1] = 1;
                hv_LastMaxRow.Dispose();
                hv_LastMaxRow = new HTuple(hv_MaxRow2);

              }

            }

          }

          //=================================================
          //输出当前竖线块
          //=================================================
          ho_xld_link.Dispose();
          HOperatorSet.GenContourPolygonXld(out ho_xld_link, hv_AllRows, hv_AllCols);
          {
          HObject ExpTmpOutVar_0;
          HOperatorSet.ConcatObj(ho_weichuli_line_xld, ho_xld_link, out ExpTmpOutVar_0
              );
          ho_weichuli_line_xld.Dispose();
          ho_weichuli_line_xld = ExpTmpOutVar_0;
          }

          ho_RegionTmp.Dispose();
          HOperatorSet.GenRegionPolygon(out ho_RegionTmp, hv_AllRows, hv_AllCols);
          {
          HObject ExpTmpOutVar_0;
          HOperatorSet.ConcatObj(ho_weichuli_line_region, ho_RegionTmp, out ExpTmpOutVar_0
              );
          ho_weichuli_line_region.Dispose();
          ho_weichuli_line_region = ExpTmpOutVar_0;
          }

        }

      }
    }

    //=====================================================
    //6. 面积过滤
    //=====================================================
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.SelectShape(ho_weichuli_line_region, out ExpTmpOutVar_0, "area", 
        "and", 1, 99999999);
    ho_weichuli_line_region.Dispose();
    ho_weichuli_line_region = ExpTmpOutVar_0;
    }

    //=====================================================
    //7. XLD → Region
    //=====================================================
    ho_weichuli_line_region.Dispose();
    HOperatorSet.GenEmptyRegion(out ho_weichuli_line_region);

    hv_NumClean.Dispose();
    HOperatorSet.CountObj(ho_weichuli_line_xld, out hv_NumClean);

    HTuple end_val236 = hv_NumClean;
    HTuple step_val236 = 1;
    for (hv_k=1; hv_k.Continue(end_val236, step_val236); hv_k = hv_k.TupleAdd(step_val236))
    {

      ho_Line.Dispose();
      HOperatorSet.SelectObj(ho_weichuli_line_xld, out ho_Line, hv_k);
      ho_Region.Dispose();
      HOperatorSet.GenRegionContourXld(ho_Line, out ho_Region, "filled");
      {
      HObject ExpTmpOutVar_0;
      HOperatorSet.ConcatObj(ho_weichuli_line_region, ho_Region, out ExpTmpOutVar_0
          );
      ho_weichuli_line_region.Dispose();
      ho_weichuli_line_region = ExpTmpOutVar_0;
      }

    }
    //stop ()
    ho_RegionIntersection_COPY_INP_TMP.Dispose();
    ho_BinImage.Dispose();
    ho_ProjImage.Dispose();
    ho_tmpReg.Dispose();
    ho_Region3.Dispose();
    ho_Region3_Moved.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_SingleRegion.Dispose();
    ho_RegionBlock.Dispose();
    ho_Skeleton.Dispose();
    ho_ConnectedSkeletons.Dispose();
    ho_Contours.Dispose();
    ho_SortedXLDs.Dispose();
    ho_Obj.Dispose();
    ho_Obj2.Dispose();
    ho_xld_link.Dispose();
    ho_RegionTmp.Dispose();
    ho_Line.Dispose();
    ho_Region.Dispose();

    hv_HorProjection.Dispose();
    hv_VertProjection.Dispose();
    hv_ProjLen.Dispose();
    hv_ProjHeight.Dispose();
    hv_Col.Dispose();
    hv_GrayVal.Dispose();
    hv_BarHeight.Dispose();
    hv_Row1_1.Dispose();
    hv_Col1_1.Dispose();
    hv_Row1_2.Dispose();
    hv_Col1_2.Dispose();
    hv_Row2_1.Dispose();
    hv_Col2_1.Dispose();
    hv_Col2_2.Dispose();
    hv_OffsetRow.Dispose();
    hv_OffsetCol.Dispose();
    hv_Number1.Dispose();
    hv_Index1.Dispose();
    hv_Number.Dispose();
    hv_Used.Dispose();
    hv_i.Dispose();
    hv_Rows.Dispose();
    hv_Cols.Dispose();
    hv_MinRow.Dispose();
    hv_Indices.Dispose();
    hv_Index.Dispose();
    hv_Len.Dispose();
    hv_RowPart1.Dispose();
    hv_ColPart1.Dispose();
    hv_RowPart2.Dispose();
    hv_ColPart2.Dispose();
    hv_RowRearranged.Dispose();
    hv_ColRearranged.Dispose();
    hv_MaxRow.Dispose();
    hv_Indices2.Dispose();
    hv_Index2.Dispose();
    hv_AllRows.Dispose();
    hv_AllCols.Dispose();
    hv_LastMaxRow.Dispose();
    hv_j.Dispose();
    hv_R2.Dispose();
    hv_C2.Dispose();
    hv_MinRow2.Dispose();
    hv_Ind2.Dispose();
    hv_Idx2.Dispose();
    hv_MinCol2.Dispose();
    hv_L2.Dispose();
    hv_R21.Dispose();
    hv_C21.Dispose();
    hv_R22.Dispose();
    hv_C22.Dispose();
    hv_Rr.Dispose();
    hv_Cr.Dispose();
    hv_MaxRow2.Dispose();
    hv_Ind2b.Dispose();
    hv_Idx2b.Dispose();
    hv_DistLine.Dispose();
    hv_DirOK.Dispose();
    hv_NumClean.Dispose();
    hv_k.Dispose();

    return;
  }

  public void counter_connect1 (HObject ho_RegionIntersection2, out HObject ho_weichuli_line_region2, 
      out HObject ho_weichuli_line_xld2, HTuple hv_Width, HTuple hv_Height, HTuple hv_Min, 
      HTuple hv_kuan, HTuple hv_gao)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_BinImage, ho_ProjImage, ho_tmpReg=null;
    HObject ho_Region3, ho_Region3_Moved, ho_ConnectedRegions;
    HObject ho_SingleRegion=null, ho_RegionBlock=null, ho_Skeleton=null;
    HObject ho_ConnectedSkeletons=null, ho_Contours=null, ho_SortedXLDs=null;
    HObject ho_Obj=null, ho_Obj2=null, ho_xld_link=null, ho_RegionTmp=null;
    HObject ho_Line=null, ho_Region=null;

    // Local copy input parameter variables 
    HObject ho_RegionIntersection2_COPY_INP_TMP;
    ho_RegionIntersection2_COPY_INP_TMP = new HObject(ho_RegionIntersection2);



    // Local control variables 

    HTuple hv_HorProjection = new HTuple(), hv_VertProjection = new HTuple();
    HTuple hv_Projwidth = new HTuple(), hv_ProjLen = new HTuple();
    HTuple hv_Row = new HTuple(), hv_GrayVal = new HTuple();
    HTuple hv_BarHeight = new HTuple(), hv_Row1_1 = new HTuple();
    HTuple hv_Col1_1 = new HTuple(), hv_Row1_2 = new HTuple();
    HTuple hv_Col1_2 = new HTuple(), hv_Row2_1 = new HTuple();
    HTuple hv_Col2_1 = new HTuple(), hv_Row2_2 = new HTuple();
    HTuple hv_Col2_2 = new HTuple(), hv_OffsetRow = new HTuple();
    HTuple hv_OffsetCol = new HTuple(), hv_Number1 = new HTuple();
    HTuple hv_Index1 = new HTuple(), hv_Number = new HTuple();
    HTuple hv_Used = new HTuple(), hv_i = new HTuple(), hv_Rows = new HTuple();
    HTuple hv_Cols = new HTuple(), hv_MinCol = new HTuple();
    HTuple hv_Indices = new HTuple(), hv_Index = new HTuple();
    HTuple hv_Len = new HTuple(), hv_RowPart1 = new HTuple();
    HTuple hv_ColPart1 = new HTuple(), hv_RowPart2 = new HTuple();
    HTuple hv_ColPart2 = new HTuple(), hv_RowRearranged = new HTuple();
    HTuple hv_ColRearranged = new HTuple(), hv_MaxCol = new HTuple();
    HTuple hv_Indices2 = new HTuple(), hv_Index2 = new HTuple();
    HTuple hv_AllRows = new HTuple(), hv_AllCols = new HTuple();
    HTuple hv_LastMaxCol = new HTuple(), hv_j = new HTuple();
    HTuple hv_R2 = new HTuple(), hv_C2 = new HTuple(), hv_MinCol2 = new HTuple();
    HTuple hv_Ind2 = new HTuple(), hv_Idx2 = new HTuple();
    HTuple hv_MinRow2 = new HTuple(), hv_L2 = new HTuple();
    HTuple hv_R21 = new HTuple(), hv_C21 = new HTuple(), hv_R22 = new HTuple();
    HTuple hv_C22 = new HTuple(), hv_Rr = new HTuple(), hv_Cr = new HTuple();
    HTuple hv_MaxCol2 = new HTuple(), hv_Ind2b = new HTuple();
    HTuple hv_Idx2b = new HTuple(), hv_DistLine = new HTuple();
    HTuple hv_DirOK = new HTuple(), hv_NumClean = new HTuple();
    HTuple hv_k = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_region2);
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_xld2);
    HOperatorSet.GenEmptyObj(out ho_BinImage);
    HOperatorSet.GenEmptyObj(out ho_ProjImage);
    HOperatorSet.GenEmptyObj(out ho_tmpReg);
    HOperatorSet.GenEmptyObj(out ho_Region3);
    HOperatorSet.GenEmptyObj(out ho_Region3_Moved);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_SingleRegion);
    HOperatorSet.GenEmptyObj(out ho_RegionBlock);
    HOperatorSet.GenEmptyObj(out ho_Skeleton);
    HOperatorSet.GenEmptyObj(out ho_ConnectedSkeletons);
    HOperatorSet.GenEmptyObj(out ho_Contours);
    HOperatorSet.GenEmptyObj(out ho_SortedXLDs);
    HOperatorSet.GenEmptyObj(out ho_Obj);
    HOperatorSet.GenEmptyObj(out ho_Obj2);
    HOperatorSet.GenEmptyObj(out ho_xld_link);
    HOperatorSet.GenEmptyObj(out ho_RegionTmp);
    HOperatorSet.GenEmptyObj(out ho_Line);
    HOperatorSet.GenEmptyObj(out ho_Region);
    //=====================================================
    //1. 形态学预处理
    //=====================================================
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.OpeningRectangle1(ho_RegionIntersection2_COPY_INP_TMP, out ExpTmpOutVar_0, 
        5, 1);
    ho_RegionIntersection2_COPY_INP_TMP.Dispose();
    ho_RegionIntersection2_COPY_INP_TMP = ExpTmpOutVar_0;
    }

    //=====================================================
    //2. 投影生成二值图
    //=====================================================
    ho_BinImage.Dispose();
    HOperatorSet.RegionToBin(ho_RegionIntersection2_COPY_INP_TMP, out ho_BinImage, 
        255, 0, hv_Width, hv_Height);

    hv_HorProjection.Dispose();hv_VertProjection.Dispose();
    HOperatorSet.GrayProjections(ho_RegionIntersection2_COPY_INP_TMP, ho_BinImage, 
        "simple", out hv_HorProjection, out hv_VertProjection);

    hv_Projwidth.Dispose();
    HOperatorSet.TupleLength(hv_HorProjection, out hv_Projwidth);

    hv_ProjLen.Dispose();
    hv_ProjLen = new HTuple(hv_Width);
    ho_ProjImage.Dispose();
    HOperatorSet.GenImageConst(out ho_ProjImage, "byte", hv_ProjLen, hv_Projwidth);

    HTuple end_val17 = hv_Projwidth-1;
    HTuple step_val17 = 1;
    for (hv_Row=0; hv_Row.Continue(end_val17, step_val17); hv_Row = hv_Row.TupleAdd(step_val17))
    {
      hv_GrayVal.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_GrayVal = hv_HorProjection.TupleSelect(
          hv_Row);
      }
      hv_BarHeight.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_BarHeight = (((hv_GrayVal*hv_Projwidth)/255.0)).TupleInt()
          ;
      }

      if ((int)(new HTuple(hv_BarHeight.TupleGreater(0))) != 0)
      {
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        ho_tmpReg.Dispose();
        HOperatorSet.GenRectangle1(out ho_tmpReg, hv_Row, 0, hv_Row, hv_Projwidth-1);
        }
        {
        HObject ExpTmpOutVar_0;
        HOperatorSet.PaintRegion(ho_tmpReg, ho_ProjImage, out ExpTmpOutVar_0, 255, 
            "fill");
        ho_ProjImage.Dispose();
        ho_ProjImage = ExpTmpOutVar_0;
        }
      }
    }

    ho_Region3.Dispose();
    HOperatorSet.Threshold(ho_ProjImage, out ho_Region3, 128, 255);

    //=====================================================
    //3. 对齐
    //=====================================================
    hv_Row1_1.Dispose();hv_Col1_1.Dispose();hv_Row1_2.Dispose();hv_Col1_2.Dispose();
    HOperatorSet.SmallestRectangle1(ho_Region3, out hv_Row1_1, out hv_Col1_1, out hv_Row1_2, 
        out hv_Col1_2);
    hv_Row2_1.Dispose();hv_Col2_1.Dispose();hv_Row2_2.Dispose();hv_Col2_2.Dispose();
    HOperatorSet.SmallestRectangle1(ho_RegionIntersection2_COPY_INP_TMP, out hv_Row2_1, 
        out hv_Col2_1, out hv_Row2_2, out hv_Col2_2);

    hv_OffsetRow.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_OffsetRow = hv_Row1_1-hv_Row2_1;
    }
    hv_OffsetCol.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_OffsetCol = hv_Col1_1-hv_Col2_1;
    }

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Region3_Moved.Dispose();
    HOperatorSet.MoveRegion(ho_Region3, out ho_Region3_Moved, -hv_OffsetRow, -hv_OffsetCol);
    }

    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_Region3_Moved, out ho_ConnectedRegions);

    hv_Number1.Dispose();
    HOperatorSet.CountObj(ho_ConnectedRegions, out hv_Number1);

    ho_weichuli_line_region2.Dispose();
    HOperatorSet.GenEmptyRegion(out ho_weichuli_line_region2);
    ho_weichuli_line_xld2.Dispose();
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_xld2);

    if ((int)(new HTuple(hv_Number1.TupleLess(1))) != 0)
    {
      // stop(...); only in hdevelop
      ho_RegionIntersection2_COPY_INP_TMP.Dispose();
      ho_BinImage.Dispose();
      ho_ProjImage.Dispose();
      ho_tmpReg.Dispose();
      ho_Region3.Dispose();
      ho_Region3_Moved.Dispose();
      ho_ConnectedRegions.Dispose();
      ho_SingleRegion.Dispose();
      ho_RegionBlock.Dispose();
      ho_Skeleton.Dispose();
      ho_ConnectedSkeletons.Dispose();
      ho_Contours.Dispose();
      ho_SortedXLDs.Dispose();
      ho_Obj.Dispose();
      ho_Obj2.Dispose();
      ho_xld_link.Dispose();
      ho_RegionTmp.Dispose();
      ho_Line.Dispose();
      ho_Region.Dispose();

      hv_HorProjection.Dispose();
      hv_VertProjection.Dispose();
      hv_Projwidth.Dispose();
      hv_ProjLen.Dispose();
      hv_Row.Dispose();
      hv_GrayVal.Dispose();
      hv_BarHeight.Dispose();
      hv_Row1_1.Dispose();
      hv_Col1_1.Dispose();
      hv_Row1_2.Dispose();
      hv_Col1_2.Dispose();
      hv_Row2_1.Dispose();
      hv_Col2_1.Dispose();
      hv_Row2_2.Dispose();
      hv_Col2_2.Dispose();
      hv_OffsetRow.Dispose();
      hv_OffsetCol.Dispose();
      hv_Number1.Dispose();
      hv_Index1.Dispose();
      hv_Number.Dispose();
      hv_Used.Dispose();
      hv_i.Dispose();
      hv_Rows.Dispose();
      hv_Cols.Dispose();
      hv_MinCol.Dispose();
      hv_Indices.Dispose();
      hv_Index.Dispose();
      hv_Len.Dispose();
      hv_RowPart1.Dispose();
      hv_ColPart1.Dispose();
      hv_RowPart2.Dispose();
      hv_ColPart2.Dispose();
      hv_RowRearranged.Dispose();
      hv_ColRearranged.Dispose();
      hv_MaxCol.Dispose();
      hv_Indices2.Dispose();
      hv_Index2.Dispose();
      hv_AllRows.Dispose();
      hv_AllCols.Dispose();
      hv_LastMaxCol.Dispose();
      hv_j.Dispose();
      hv_R2.Dispose();
      hv_C2.Dispose();
      hv_MinCol2.Dispose();
      hv_Ind2.Dispose();
      hv_Idx2.Dispose();
      hv_MinRow2.Dispose();
      hv_L2.Dispose();
      hv_R21.Dispose();
      hv_C21.Dispose();
      hv_R22.Dispose();
      hv_C22.Dispose();
      hv_Rr.Dispose();
      hv_Cr.Dispose();
      hv_MaxCol2.Dispose();
      hv_Ind2b.Dispose();
      hv_Idx2b.Dispose();
      hv_DistLine.Dispose();
      hv_DirOK.Dispose();
      hv_NumClean.Dispose();
      hv_k.Dispose();

      return;
    }

    //=====================================================
    //4. 外层：分块处理
    //=====================================================
    HTuple end_val55 = hv_Number1;
    HTuple step_val55 = 1;
    for (hv_Index1=1; hv_Index1.Continue(end_val55, step_val55); hv_Index1 = hv_Index1.TupleAdd(step_val55))
    {

      ho_SingleRegion.Dispose();
      HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_SingleRegion, hv_Index1);

      ho_RegionBlock.Dispose();
      HOperatorSet.Intersection(ho_SingleRegion, ho_RegionIntersection2_COPY_INP_TMP, 
          out ho_RegionBlock);

      //=================================================
      //5. 块内骨架处理 + 拼接（核心）
      //=================================================

      ho_Skeleton.Dispose();
      HOperatorSet.Skeleton(ho_RegionBlock, out ho_Skeleton);
      ho_ConnectedSkeletons.Dispose();
      HOperatorSet.Connection(ho_Skeleton, out ho_ConnectedSkeletons);

      ho_Contours.Dispose();
      HOperatorSet.GenContourRegionXld(ho_ConnectedSkeletons, out ho_Contours, "center");

      ho_SortedXLDs.Dispose();
      HOperatorSet.SortContoursXld(ho_Contours, out ho_SortedXLDs, "upper_left", 
          "true", "column");

      hv_Number.Dispose();
      HOperatorSet.CountObj(ho_SortedXLDs, out hv_Number);

      hv_Used.Dispose();
      HOperatorSet.TupleGenConst(hv_Number, 0, out hv_Used);

      //=================================================
      //块内拼接
      //=================================================
      HTuple end_val79 = hv_Number;
      HTuple step_val79 = 1;
      for (hv_i=1; hv_i.Continue(end_val79, step_val79); hv_i = hv_i.TupleAdd(step_val79))
      {

        if ((int)(new HTuple(((hv_Used.TupleSelect(hv_i-1))).TupleEqual(1))) != 0)
        {
          //HALCON兼容性：避免 continue
        }
        else
        {

          ho_Obj.Dispose();
          HOperatorSet.SelectObj(ho_SortedXLDs, out ho_Obj, hv_i);
          hv_Rows.Dispose();hv_Cols.Dispose();
          HOperatorSet.GetContourXld(ho_Obj, out hv_Rows, out hv_Cols);

          //-----------------------------
          //起点重排
          //-----------------------------
          hv_MinCol.Dispose();
          HOperatorSet.TupleMin(hv_Cols, out hv_MinCol);
          hv_Indices.Dispose();
          HOperatorSet.TupleFind(hv_Cols, hv_MinCol, out hv_Indices);
          hv_Index.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_Index = hv_Indices.TupleSelect(
              0);
          }

          hv_Len.Dispose();
          HOperatorSet.TupleLength(hv_Rows, out hv_Len);

          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_RowPart1.Dispose();
          HOperatorSet.TupleSelectRange(hv_Rows, hv_Index, hv_Len-1, out hv_RowPart1);
          }
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_ColPart1.Dispose();
          HOperatorSet.TupleSelectRange(hv_Cols, hv_Index, hv_Len-1, out hv_ColPart1);
          }

          if ((int)(new HTuple(hv_Index.TupleGreater(0))) != 0)
          {
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
            hv_RowPart2.Dispose();
            HOperatorSet.TupleSelectRange(hv_Rows, 0, hv_Index-1, out hv_RowPart2);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
            hv_ColPart2.Dispose();
            HOperatorSet.TupleSelectRange(hv_Cols, 0, hv_Index-1, out hv_ColPart2);
            }
          }
          else
          {
            hv_RowPart2.Dispose();
            hv_RowPart2 = new HTuple();
            hv_ColPart2.Dispose();
            hv_ColPart2 = new HTuple();
          }

          hv_RowRearranged.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_RowRearranged = new HTuple();
          hv_RowRearranged = hv_RowRearranged.TupleConcat(hv_RowPart1, hv_RowPart2);
          }
          hv_ColRearranged.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_ColRearranged = new HTuple();
          hv_ColRearranged = hv_ColRearranged.TupleConcat(hv_ColPart1, hv_ColPart2);
          }

          hv_MaxCol.Dispose();
          HOperatorSet.TupleMax(hv_ColRearranged, out hv_MaxCol);
          hv_Indices2.Dispose();
          HOperatorSet.TupleFind(hv_ColRearranged, hv_MaxCol, out hv_Indices2);
          hv_Index2.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_Index2 = hv_Indices2.TupleSelect(
              0);
          }

          hv_Rows.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_Rows = hv_RowRearranged.TupleSelectRange(
              0,hv_Index2);
          }
          hv_Cols.Dispose();
          using (HDevDisposeHelper dh = new HDevDisposeHelper())
          {
          hv_Cols = hv_ColRearranged.TupleSelectRange(
              0,hv_Index2);
          }

          hv_AllRows.Dispose();
          hv_AllRows = new HTuple(hv_Rows);
          hv_AllCols.Dispose();
          hv_AllCols = new HTuple(hv_Cols);

          hv_LastMaxCol.Dispose();
          hv_LastMaxCol = new HTuple(hv_MaxCol);
          if (hv_Used == null)
            hv_Used = new HTuple();
          hv_Used[hv_i-1] = 1;

          //=================================================
          //关键拼接逻辑
          //=================================================
          HTuple end_val127 = hv_Number;
          HTuple step_val127 = 1;
          for (hv_j=hv_i+1; hv_j.Continue(end_val127, step_val127); hv_j = hv_j.TupleAdd(step_val127))
          {

            if ((int)(new HTuple(((hv_Used.TupleSelect(hv_j-1))).TupleEqual(1))) != 0)
            {
              //skip
            }
            else
            {

              ho_Obj2.Dispose();
              HOperatorSet.SelectObj(ho_SortedXLDs, out ho_Obj2, hv_j);
              hv_R2.Dispose();hv_C2.Dispose();
              HOperatorSet.GetContourXld(ho_Obj2, out hv_R2, out hv_C2);

              //-------------------------
              //找最左点
              //-------------------------
              hv_MinCol2.Dispose();
              HOperatorSet.TupleMin(hv_C2, out hv_MinCol2);
              hv_Ind2.Dispose();
              HOperatorSet.TupleFind(hv_C2, hv_MinCol2, out hv_Ind2);
              hv_Idx2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_Idx2 = hv_Ind2.TupleSelect(
                  0);
              }

              hv_MinRow2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_MinRow2 = hv_R2.TupleSelect(
                  hv_Idx2);
              }
              hv_MinCol2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_MinCol2 = hv_C2.TupleSelect(
                  hv_Idx2);
              }

              hv_L2.Dispose();
              HOperatorSet.TupleLength(hv_R2, out hv_L2);

              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_R21.Dispose();
              HOperatorSet.TupleSelectRange(hv_R2, hv_Idx2, hv_L2-1, out hv_R21);
              }
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_C21.Dispose();
              HOperatorSet.TupleSelectRange(hv_C2, hv_Idx2, hv_L2-1, out hv_C21);
              }

              if ((int)(new HTuple(hv_Idx2.TupleGreater(0))) != 0)
              {
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                hv_R22.Dispose();
                HOperatorSet.TupleSelectRange(hv_R2, 0, hv_Idx2-1, out hv_R22);
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                hv_C22.Dispose();
                HOperatorSet.TupleSelectRange(hv_C2, 0, hv_Idx2-1, out hv_C22);
                }
              }
              else
              {
                hv_R22.Dispose();
                hv_R22 = new HTuple();
                hv_C22.Dispose();
                hv_C22 = new HTuple();
              }

              hv_Rr.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_Rr = new HTuple();
              hv_Rr = hv_Rr.TupleConcat(hv_R21, hv_R22);
              }
              hv_Cr.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_Cr = new HTuple();
              hv_Cr = hv_Cr.TupleConcat(hv_C21, hv_C22);
              }

              hv_MaxCol2.Dispose();
              HOperatorSet.TupleMax(hv_Cr, out hv_MaxCol2);
              hv_Ind2b.Dispose();
              HOperatorSet.TupleFind(hv_Cr, hv_MaxCol2, out hv_Ind2b);
              hv_Idx2b.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_Idx2b = hv_Ind2b.TupleSelect(
                  0);
              }

              hv_R2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_R2 = hv_Rr.TupleSelectRange(
                  0,hv_Idx2b);
              }
              hv_C2.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_C2 = hv_Cr.TupleSelectRange(
                  0,hv_Idx2b);
              }

              //-------------------------
              //安全距离计算
              //-------------------------
              if ((int)(new HTuple((new HTuple(hv_AllRows.TupleLength())).TupleGreater(
                  1))) != 0)
              {

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                hv_DistLine.Dispose();
                HOperatorSet.DistancePl(hv_MinRow2, hv_MinCol2, hv_AllRows.TupleSelect(
                    0), hv_AllCols.TupleSelect(0), hv_AllRows.TupleSelect((new HTuple(hv_AllRows.TupleLength()
                    ))-1), hv_AllCols.TupleSelect((new HTuple(hv_AllCols.TupleLength()
                    ))-1), out hv_DistLine);
                }
              }
              else
              {
                hv_DistLine.Dispose();
                hv_DistLine = 999999;
              }

              hv_DirOK.Dispose();
              using (HDevDisposeHelper dh = new HDevDisposeHelper())
              {
              hv_DirOK = new HTuple(hv_MinCol2.TupleGreater(
                  hv_LastMaxCol-20));
              }

              if ((int)(hv_DirOK.TupleAnd(new HTuple(hv_DistLine.TupleLess(hv_gao)))) != 0)
              {

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                {
                HTuple 
                  ExpTmpLocalVar_AllRows = hv_AllRows.TupleConcat(
                    hv_R2);
                hv_AllRows.Dispose();
                hv_AllRows = ExpTmpLocalVar_AllRows;
                }
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                {
                HTuple 
                  ExpTmpLocalVar_AllCols = hv_AllCols.TupleConcat(
                    hv_C2);
                hv_AllCols.Dispose();
                hv_AllCols = ExpTmpLocalVar_AllCols;
                }
                }

                if (hv_Used == null)
                  hv_Used = new HTuple();
                hv_Used[hv_j-1] = 1;
                hv_LastMaxCol.Dispose();
                hv_LastMaxCol = new HTuple(hv_MaxCol2);

              }

            }

          }

          //=================================================
          //输出当前块
          //=================================================
          ho_xld_link.Dispose();
          HOperatorSet.GenContourPolygonXld(out ho_xld_link, hv_AllRows, hv_AllCols);
          {
          HObject ExpTmpOutVar_0;
          HOperatorSet.ConcatObj(ho_weichuli_line_xld2, ho_xld_link, out ExpTmpOutVar_0
              );
          ho_weichuli_line_xld2.Dispose();
          ho_weichuli_line_xld2 = ExpTmpOutVar_0;
          }

          ho_RegionTmp.Dispose();
          HOperatorSet.GenRegionPolygon(out ho_RegionTmp, hv_AllRows, hv_AllCols);
          {
          HObject ExpTmpOutVar_0;
          HOperatorSet.ConcatObj(ho_weichuli_line_region2, ho_RegionTmp, out ExpTmpOutVar_0
              );
          ho_weichuli_line_region2.Dispose();
          ho_weichuli_line_region2 = ExpTmpOutVar_0;
          }

        }

      }
    }

    //=====================================================
    //6. 面积过滤
    //=====================================================
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.SelectShape(ho_weichuli_line_region2, out ExpTmpOutVar_0, "area", 
        "and", 1, 99999999);
    ho_weichuli_line_region2.Dispose();
    ho_weichuli_line_region2 = ExpTmpOutVar_0;
    }

    //=====================================================
    //7. XLD → Region
    //=====================================================
    ho_weichuli_line_region2.Dispose();
    HOperatorSet.GenEmptyRegion(out ho_weichuli_line_region2);

    hv_NumClean.Dispose();
    HOperatorSet.CountObj(ho_weichuli_line_xld2, out hv_NumClean);

    HTuple end_val221 = hv_NumClean;
    HTuple step_val221 = 1;
    for (hv_k=1; hv_k.Continue(end_val221, step_val221); hv_k = hv_k.TupleAdd(step_val221))
    {

      ho_Line.Dispose();
      HOperatorSet.SelectObj(ho_weichuli_line_xld2, out ho_Line, hv_k);
      ho_Region.Dispose();
      HOperatorSet.GenRegionContourXld(ho_Line, out ho_Region, "filled");
      {
      HObject ExpTmpOutVar_0;
      HOperatorSet.ConcatObj(ho_weichuli_line_region2, ho_Region, out ExpTmpOutVar_0
          );
      ho_weichuli_line_region2.Dispose();
      ho_weichuli_line_region2 = ExpTmpOutVar_0;
      }

    }

    //stop ()
    ho_RegionIntersection2_COPY_INP_TMP.Dispose();
    ho_BinImage.Dispose();
    ho_ProjImage.Dispose();
    ho_tmpReg.Dispose();
    ho_Region3.Dispose();
    ho_Region3_Moved.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_SingleRegion.Dispose();
    ho_RegionBlock.Dispose();
    ho_Skeleton.Dispose();
    ho_ConnectedSkeletons.Dispose();
    ho_Contours.Dispose();
    ho_SortedXLDs.Dispose();
    ho_Obj.Dispose();
    ho_Obj2.Dispose();
    ho_xld_link.Dispose();
    ho_RegionTmp.Dispose();
    ho_Line.Dispose();
    ho_Region.Dispose();

    hv_HorProjection.Dispose();
    hv_VertProjection.Dispose();
    hv_Projwidth.Dispose();
    hv_ProjLen.Dispose();
    hv_Row.Dispose();
    hv_GrayVal.Dispose();
    hv_BarHeight.Dispose();
    hv_Row1_1.Dispose();
    hv_Col1_1.Dispose();
    hv_Row1_2.Dispose();
    hv_Col1_2.Dispose();
    hv_Row2_1.Dispose();
    hv_Col2_1.Dispose();
    hv_Row2_2.Dispose();
    hv_Col2_2.Dispose();
    hv_OffsetRow.Dispose();
    hv_OffsetCol.Dispose();
    hv_Number1.Dispose();
    hv_Index1.Dispose();
    hv_Number.Dispose();
    hv_Used.Dispose();
    hv_i.Dispose();
    hv_Rows.Dispose();
    hv_Cols.Dispose();
    hv_MinCol.Dispose();
    hv_Indices.Dispose();
    hv_Index.Dispose();
    hv_Len.Dispose();
    hv_RowPart1.Dispose();
    hv_ColPart1.Dispose();
    hv_RowPart2.Dispose();
    hv_ColPart2.Dispose();
    hv_RowRearranged.Dispose();
    hv_ColRearranged.Dispose();
    hv_MaxCol.Dispose();
    hv_Indices2.Dispose();
    hv_Index2.Dispose();
    hv_AllRows.Dispose();
    hv_AllCols.Dispose();
    hv_LastMaxCol.Dispose();
    hv_j.Dispose();
    hv_R2.Dispose();
    hv_C2.Dispose();
    hv_MinCol2.Dispose();
    hv_Ind2.Dispose();
    hv_Idx2.Dispose();
    hv_MinRow2.Dispose();
    hv_L2.Dispose();
    hv_R21.Dispose();
    hv_C21.Dispose();
    hv_R22.Dispose();
    hv_C22.Dispose();
    hv_Rr.Dispose();
    hv_Cr.Dispose();
    hv_MaxCol2.Dispose();
    hv_Ind2b.Dispose();
    hv_Idx2b.Dispose();
    hv_DistLine.Dispose();
    hv_DirOK.Dispose();
    hv_NumClean.Dispose();
    hv_k.Dispose();

    return;
  }

  public void Data_visualization (HObject ho_Image, HObject ho_Good_wafer, HObject ho_Bad_wafer, 
      HObject ho_waibu_modian, HTuple hv_Good_wafer_num, HTuple hv_Bad_wafer_num, 
      HTuple hv_Total_wafer_num, HTuple hv_Bad_wafer_num_inside, HTuple hv_Time)
  {




    // Local iconic variables 

    // Local control variables 

    HTuple hv_WindowHandle = new HTuple(), hv_Display_Total_num = new HTuple();
    HTuple hv_Display_Bad_wafer_num = new HTuple(), hv_Display_Bad_wafer_num_inside = new HTuple();
    HTuple hv_yield = new HTuple(), hv_Display_Yield = new HTuple();
    HTuple hv_Display_Time = new HTuple();
    // Initialize local and output iconic variables 
    //可视化数据
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.CloseWindow(HDevWindowStack.Pop());
    }
    hv_WindowHandle.Dispose();
    dev_open_window_fit_image(ho_Image, 0, 0, -1, -1, out hv_WindowHandle);
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.DispObj(ho_Image, HDevWindowStack.GetActive());
    }
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
    }
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.DispObj(ho_Good_wafer, HDevWindowStack.GetActive());
    }
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
    }
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.DispObj(ho_Bad_wafer, HDevWindowStack.GetActive());
    }
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.DispObj(ho_waibu_modian, HDevWindowStack.GetActive());
    }

    hv_Display_Total_num.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Display_Total_num = "Total_wafer_num: "+hv_Total_wafer_num;
    }
    hv_Display_Bad_wafer_num.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Display_Bad_wafer_num = "Bad_wafer_num: "+hv_Bad_wafer_num;
    }
    hv_Display_Bad_wafer_num_inside.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Display_Bad_wafer_num_inside = "Bad_wafer_num_inside: "+hv_Bad_wafer_num_inside;
    }
    hv_yield.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_yield = (((hv_Good_wafer_num*1.0)/hv_Total_wafer_num)*100)+"%";
    }
    hv_Display_Yield.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Display_Yield = "Yield: "+hv_yield;
    }
    hv_Display_Time.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Display_Time = "Time: "+hv_Time;
    }


    disp_message(hv_WindowHandle, hv_Display_Total_num, "window", 1, 12, "black", 
        "true");
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    disp_message(hv_WindowHandle, hv_Display_Bad_wafer_num, "window", 12*3, 12, "black", 
        "true");
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    disp_message(hv_WindowHandle, hv_Display_Bad_wafer_num_inside, "window", 12*6, 
        12, "black", "true");
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    disp_message(hv_WindowHandle, hv_Display_Yield, "window", 12*9, 12, "black", 
        "true");
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    disp_message(hv_WindowHandle, hv_Display_Time, "window", 12*12, 12, "black", 
        "true");
    }














    // stop(...); only in hdevelop

    hv_WindowHandle.Dispose();
    hv_Display_Total_num.Dispose();
    hv_Display_Bad_wafer_num.Dispose();
    hv_Display_Bad_wafer_num_inside.Dispose();
    hv_yield.Dispose();
    hv_Display_Yield.Dispose();
    hv_Display_Time.Dispose();

    return;
  }

  public void Data_visualization_no_counter (HObject ho_image, HObject ho_total_wafer, 
      HObject ho_bad_wafer)
  {



    // Local iconic variables 

    HObject ho_SelectedRegions, ho_SelectedRegions1;
    HObject ho_good_wafer_region, ho_SelectedRegions2;

    // Local control variables 

    HTuple hv_Total_wafer_num = new HTuple(), hv_Bad_wafer_num = new HTuple();
    HTuple hv_Good_wafer_num = new HTuple(), hv_WindowHandle = new HTuple();
    HTuple hv_Display_Total_num = new HTuple(), hv_Display_Bad_wafer_num = new HTuple();
    HTuple hv_yield = new HTuple(), hv_Display_Yield = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
    HOperatorSet.GenEmptyObj(out ho_good_wafer_region);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions2);
    ho_SelectedRegions.Dispose();
    HOperatorSet.SelectShape(ho_total_wafer, out ho_SelectedRegions, "area", "and", 
        1, 99999);
    ho_SelectedRegions1.Dispose();
    HOperatorSet.SelectShape(ho_bad_wafer, out ho_SelectedRegions1, "area", "and", 
        1, 99999);



    hv_Total_wafer_num.Dispose();
    HOperatorSet.CountObj(ho_SelectedRegions, out hv_Total_wafer_num);
    hv_Bad_wafer_num.Dispose();
    HOperatorSet.CountObj(ho_SelectedRegions1, out hv_Bad_wafer_num);

    ho_good_wafer_region.Dispose();
    HOperatorSet.Difference(ho_SelectedRegions, ho_SelectedRegions1, out ho_good_wafer_region
        );
    ho_SelectedRegions2.Dispose();
    HOperatorSet.SelectShape(ho_good_wafer_region, out ho_SelectedRegions2, "area", 
        "and", 1, 99999);

    hv_Good_wafer_num.Dispose();
    HOperatorSet.CountObj(ho_SelectedRegions2, out hv_Good_wafer_num);



    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.CloseWindow(HDevWindowStack.Pop());
    }
    hv_WindowHandle.Dispose();
    dev_open_window_fit_image(ho_image, 0, 0, -1, -1, out hv_WindowHandle);
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.DispObj(ho_image, HDevWindowStack.GetActive());
    }
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
    }
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.DispObj(ho_good_wafer_region, HDevWindowStack.GetActive());
    }
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
    }
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.DispObj(ho_SelectedRegions1, HDevWindowStack.GetActive());
    }


    hv_Display_Total_num.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Display_Total_num = "Total_wafer_num: "+hv_Total_wafer_num;
    }
    hv_Display_Bad_wafer_num.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Display_Bad_wafer_num = "Bad_wafer_num: "+hv_Bad_wafer_num;
    }
    hv_yield.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_yield = (((hv_Good_wafer_num*1.0)/hv_Total_wafer_num)*100)+"%";
    }
    hv_Display_Yield.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Display_Yield = "Yield: "+hv_yield;
    }
    //Display_Time := ['Time: ' + Time]


    disp_message(hv_WindowHandle, hv_Display_Total_num, "window", 1, 12, "black", 
        "true");
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    disp_message(hv_WindowHandle, hv_Display_Bad_wafer_num, "window", 12*3, 12, "black", 
        "true");
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    disp_message(hv_WindowHandle, hv_Display_Yield, "window", 12*6, 12, "black", 
        "true");
    }
    //disp_message (WindowHandle, Display_Time, 'window', 12*9, 12, 'black', 'true')















    ho_SelectedRegions.Dispose();
    ho_SelectedRegions1.Dispose();
    ho_good_wafer_region.Dispose();
    ho_SelectedRegions2.Dispose();

    hv_Total_wafer_num.Dispose();
    hv_Bad_wafer_num.Dispose();
    hv_Good_wafer_num.Dispose();
    hv_WindowHandle.Dispose();
    hv_Display_Total_num.Dispose();
    hv_Display_Bad_wafer_num.Dispose();
    hv_yield.Dispose();
    hv_Display_Yield.Dispose();

    return;
  }

  public void deget_get_simple ()
  {

    // Initialize local and output iconic variables 


    return;
  }

  public void get_circle_counter (HObject ho_Wafer_image, out HObject ho_circle_counter, 
      HTuple hv_kuan, HTuple hv_gao)
  {




    // Local iconic variables 

    HObject ho_Region, ho_RegionFillUp;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_circle_counter);
    HOperatorSet.GenEmptyObj(out ho_Region);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
    //之前为了应付处理所随意调整的参数的代码（但是当时也没有办法完整的获得有切
    //边的晶圆外轮廓，属于没有办法的办法了）
    //threshold (Wafer_image, Region, 0, 177)
    //erosion_circle (Region, RegionErosion1, 3.5)
    //connection (RegionErosion1, ConnectedRegions6)
    //select_shape (ConnectedRegions6, SelectedRegions3, 'width', 'and', 150, 9999999)
    //region_features (SelectedRegions3, 'width', width)
    //tuple_max (width, Max)
    //tuple_find (width, Max, Indices)
    //select_obj (SelectedRegions3, ObjectSelected, Indices+1)
    //fill_up (ObjectSelected, RegionFillUp)
    //erosion_circle (RegionFillUp, RegionErosion, 25)
    //boundary (RegionErosion, RegionBorder, 'inner')
    //circle_counter := RegionErosion
    //拥有颜色处理之后的第二版代码的写法
    //先获得晶圆region区域
    ho_Region.Dispose();
    HOperatorSet.Threshold(ho_Wafer_image, out ho_Region, 1, 255);
    ho_RegionFillUp.Dispose();
    HOperatorSet.FillUp(ho_Region, out ho_RegionFillUp);
    //3*14 为3个方形芯片边长
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_circle_counter.Dispose();
    HOperatorSet.OpeningCircle(ho_RegionFillUp, out ho_circle_counter, 3*14);
    }





    //stop ()
    ho_Region.Dispose();
    ho_RegionFillUp.Dispose();


    return;
  }

  public void get_defect (HObject ho_image, HObject ho_wafer_region, out HObject ho_defect_region)
  {



    // Local iconic variables 

    HObject ho_RegionUnion, ho_ImageReduced, ho_ImageMean;
    HObject ho_RegionDynThresh, ho_RegionOpening;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_defect_region);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_ImageReduced);
    HOperatorSet.GenEmptyObj(out ho_ImageMean);
    HOperatorSet.GenEmptyObj(out ho_RegionDynThresh);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening);
    ho_RegionUnion.Dispose();
    HOperatorSet.Union1(ho_wafer_region, out ho_RegionUnion);
    ho_ImageReduced.Dispose();
    HOperatorSet.ReduceDomain(ho_image, ho_RegionUnion, out ho_ImageReduced);

    ho_ImageMean.Dispose();
    HOperatorSet.MeanImage(ho_ImageReduced, out ho_ImageMean, 41, 41);
    ho_RegionDynThresh.Dispose();
    HOperatorSet.DynThreshold(ho_image, ho_ImageMean, out ho_RegionDynThresh, 5, 
        "dark");

    ho_RegionOpening.Dispose();
    HOperatorSet.OpeningRectangle1(ho_RegionDynThresh, out ho_RegionOpening, 3, 3);

    ho_defect_region.Dispose();
    HOperatorSet.SelectShapeProto(ho_wafer_region, ho_RegionOpening, out ho_defect_region, 
        "overlaps_rel", 5, 100);





    ho_RegionUnion.Dispose();
    ho_ImageReduced.Dispose();
    ho_ImageMean.Dispose();
    ho_RegionDynThresh.Dispose();
    ho_RegionOpening.Dispose();


    return;
  }

  public void Get_defet (HObject ho_wafer_image, HObject ho_neibu_wafer, HObject ho_waibu_wafer, 
      out HObject ho_neibu_modian, out HObject ho_waibu_modian)
  {



    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_Mean, ho_RegionDyn1, ho_ConnectedRegions1;
    HObject ho_RegionDyn2, ho_RegionOpening, ho_ConnectedRegions2;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_neibu_modian);
    HOperatorSet.GenEmptyObj(out ho_waibu_modian);
    HOperatorSet.GenEmptyObj(out ho_Mean);
    HOperatorSet.GenEmptyObj(out ho_RegionDyn1);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
    HOperatorSet.GenEmptyObj(out ho_RegionDyn2);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
    //寻找内外部墨点

    //*寻找内部墨点

    ho_Mean.Dispose();
    HOperatorSet.MeanImage(ho_neibu_wafer, out ho_Mean, 21, 21);
    ho_RegionDyn1.Dispose();
    HOperatorSet.DynThreshold(ho_neibu_wafer, ho_Mean, out ho_RegionDyn1, 10, "dark");
    //*对墨点进行筛选
    ho_ConnectedRegions1.Dispose();
    HOperatorSet.Connection(ho_RegionDyn1, out ho_ConnectedRegions1);
    ho_neibu_modian.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_neibu_modian, "area", "and", 
        2, 99999);
    //* 寻找外部墨点
    ho_Mean.Dispose();
    HOperatorSet.MeanImage(ho_waibu_wafer, out ho_Mean, 21, 21);
    ho_RegionDyn2.Dispose();
    HOperatorSet.DynThreshold(ho_waibu_wafer, ho_Mean, out ho_RegionDyn2, 5, "dark");


    //opening_rectangle1 (RegionDyn2, RegionOpening, 1, 2)
    //opening_rectangle1 (RegionOpening, RegionOpening2, 2, 1)
    ho_ConnectedRegions2.Dispose();
    HOperatorSet.Connection(ho_RegionDyn2, out ho_ConnectedRegions2);
    ho_RegionOpening.Dispose();
    HOperatorSet.OpeningRectangle1(ho_ConnectedRegions2, out ho_RegionOpening, 2, 
        1);
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.OpeningRectangle1(ho_RegionOpening, out ExpTmpOutVar_0, 1, 2);
    ho_RegionOpening.Dispose();
    ho_RegionOpening = ExpTmpOutVar_0;
    }
    ho_waibu_modian.Dispose();
    HOperatorSet.SelectShape(ho_RegionOpening, out ho_waibu_modian, "area", "and", 
        2, 99999);

    //select_shape (SelectedRegions, SelectedRatioWide1, 'ratio', 'and', 0.45, 2.2)
    ho_waibu_modian.Dispose();
    HOperatorSet.SelectShape(ho_RegionOpening, out ho_waibu_modian, "column", "and", 
        155, 99999);


    ho_Mean.Dispose();
    ho_RegionDyn1.Dispose();
    ho_ConnectedRegions1.Dispose();
    ho_RegionDyn2.Dispose();
    ho_RegionOpening.Dispose();
    ho_ConnectedRegions2.Dispose();


    return;
  }

    //public void get_kuan_gao(HObject ho_Wafer_image2, out HTuple hv_kuan, out HTuple hv_gao)
    //{



    //    // Local iconic variables 

    //    HObject ho_Edges, ho_Segments, ho_Selected2;
    //    HObject ho_Selected3, ho_Region1;

    //    // Local control variables 

    //    HTuple hv_Length = new HTuple(), hv_Rounded = new HTuple();
    //    HTuple hv_Sorted = new HTuple(), hv_UniqValues = new HTuple();
    //    HTuple hv_Result = new HTuple(), hv_Selected = new HTuple();
    //    HTuple hv_MaxCount = new HTuple(), hv_ModeValue = new HTuple();
    //    HTuple hv_ModeIndices = new HTuple(), hv_I = new HTuple();
    //    HTuple hv_CurrentIndices = new HTuple(), hv_Count = new HTuple();
    //    // Initialize local and output iconic variables 
    //    HOperatorSet.GenEmptyObj(out ho_Edges);
    //    HOperatorSet.GenEmptyObj(out ho_Segments);
    //    HOperatorSet.GenEmptyObj(out ho_Selected2);
    //    HOperatorSet.GenEmptyObj(out ho_Selected3);
    //    HOperatorSet.GenEmptyObj(out ho_Region1);
    //    hv_kuan = new HTuple();
    //    hv_gao = new HTuple();
    //    ho_Edges.Dispose();
    //    HOperatorSet.EdgesSubPix(ho_Wafer_image2, out ho_Edges, "canny", 1.5, 20, 40);

    //    ho_Segments.Dispose();
    //    HOperatorSet.SegmentContoursXld(ho_Edges, out ho_Segments, "lines", 5, 2, 2);

    //    ho_Selected2.Dispose();
    //    HOperatorSet.SelectContoursXld(ho_Segments, out ho_Selected2, "direction", -0.2,
    //        0.2, 0, 0);
    //    ho_Selected3.Dispose();
    //    HOperatorSet.SelectContoursXld(ho_Segments, out ho_Selected3, "direction", 1.47,
    //        1.67, 0, 0);


    //    hv_Length.Dispose();
    //    HOperatorSet.LengthXld(ho_Selected2, out hv_Length);
    //    hv_Rounded.Dispose();
    //    HOperatorSet.TupleRound(hv_Length, out hv_Rounded);


    //    //2. 寻找众数
    //    //为了统计每个数出现的次数，先将数组排序并去重
    //    hv_Sorted.Dispose();
    //    HOperatorSet.TupleSort(hv_Rounded, out hv_Sorted);
    //    hv_UniqValues.Dispose();
    //    HOperatorSet.TupleUniq(hv_Sorted, out hv_UniqValues);
    //    hv_Result.Dispose();
    //    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    //    {
    //        hv_Result = hv_UniqValues.TupleGreaterElem(
    //            2);
    //    }
    //    hv_Selected.Dispose();
    //    HOperatorSet.TupleSelect(hv_UniqValues, hv_Result, out hv_Selected);
    //    {
    //        HTuple ExpTmpOutVar_0;
    //        HOperatorSet.TupleSelectMask(hv_UniqValues, hv_Result, out ExpTmpOutVar_0);
    //        hv_UniqValues.Dispose();
    //        hv_UniqValues = ExpTmpOutVar_0;
    //    }
    //    hv_MaxCount.Dispose();
    //    hv_MaxCount = 0;
    //    hv_ModeValue.Dispose();
    //    hv_ModeValue = new HTuple();
    //    hv_ModeIndices.Dispose();
    //    hv_ModeIndices = new HTuple();

    //    //遍历每一个唯一值，统计它在取整数组中出现的次数
    //    for (hv_I = 0; (int)hv_I <= (int)((new HTuple(hv_UniqValues.TupleLength())) - 1); hv_I = (int)hv_I + 1)
    //    {
    //        //查找当前元素在 TupleRounded 中的所有索引位置
    //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
    //        {
    //            hv_CurrentIndices.Dispose();
    //            HOperatorSet.TupleFind(hv_Rounded, hv_UniqValues.TupleSelect(hv_I), out hv_CurrentIndices);
    //        }

    //        //计算出现的次数
    //        hv_Count.Dispose();
    //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
    //        {
    //            hv_Count = new HTuple(hv_CurrentIndices.TupleLength()
    //                );
    //        }

    //        //如果当前次数大于之前记录的最大次数，则更新众数和对应的索引
    //        if ((int)(new HTuple(hv_Count.TupleGreater(hv_MaxCount))) != 0)
    //        {
    //            hv_MaxCount.Dispose();
    //            hv_MaxCount = new HTuple(hv_Count);
    //            hv_ModeValue.Dispose();
    //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
    //            {
    //                hv_ModeValue = hv_UniqValues.TupleSelect(
    //                    hv_I);
    //            }
    //            hv_ModeIndices.Dispose();
    //            hv_ModeIndices = new HTuple(hv_CurrentIndices);
    //        }
    //    }

    //    ho_Region1.Dispose();
    //    HOperatorSet.GenRegionContourXld(ho_Selected2, out ho_Region1, "filled");

    //    hv_kuan.Dispose();
    //    hv_kuan = new HTuple(hv_ModeValue);

    //    //***********

    //    //**得到高
    //    ho_Edges.Dispose();
    //    HOperatorSet.EdgesSubPix(ho_Wafer_image2, out ho_Edges, "canny", 1.5, 20, 40);

    //    ho_Segments.Dispose();
    //    HOperatorSet.SegmentContoursXld(ho_Edges, out ho_Segments, "lines", 5, 2, 2);

    //    ho_Selected2.Dispose();
    //    HOperatorSet.SelectContoursXld(ho_Segments, out ho_Selected2, "direction", -0.2,
    //        0.2, 0, 0);
    //    ho_Selected3.Dispose();
    //    HOperatorSet.SelectContoursXld(ho_Segments, out ho_Selected3, "direction", 1.47,
    //        1.67, 0, 0);


    //    hv_Length.Dispose();
    //    HOperatorSet.LengthXld(ho_Selected3, out hv_Length);
    //    hv_Rounded.Dispose();
    //    HOperatorSet.TupleRound(hv_Length, out hv_Rounded);


    //    //2. 寻找众数
    //    //为了统计每个数出现的次数，先将数组排序并去重
    //    hv_Sorted.Dispose();
    //    HOperatorSet.TupleSort(hv_Rounded, out hv_Sorted);
    //    hv_UniqValues.Dispose();
    //    HOperatorSet.TupleUniq(hv_Sorted, out hv_UniqValues);
    //    hv_Result.Dispose();
    //    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    //    {
    //        hv_Result = hv_UniqValues.TupleGreaterElem(
    //            2);
    //    }
    //    hv_Selected.Dispose();
    //    HOperatorSet.TupleSelect(hv_UniqValues, hv_Result, out hv_Selected);
    //    {
    //        HTuple ExpTmpOutVar_0;
    //        HOperatorSet.TupleSelectMask(hv_UniqValues, hv_Result, out ExpTmpOutVar_0);
    //        hv_UniqValues.Dispose();
    //        hv_UniqValues = ExpTmpOutVar_0;
    //    }
    //    hv_MaxCount.Dispose();
    //    hv_MaxCount = 0;
    //    hv_ModeValue.Dispose();
    //    hv_ModeValue = new HTuple();
    //    hv_ModeIndices.Dispose();
    //    hv_ModeIndices = new HTuple();

    //    //遍历每一个唯一值，统计它在取整数组中出现的次数
    //    for (hv_I = 0; (int)hv_I <= (int)((new HTuple(hv_UniqValues.TupleLength())) - 1); hv_I = (int)hv_I + 1)
    //    {
    //        //查找当前元素在 TupleRounded 中的所有索引位置
    //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
    //        {
    //            hv_CurrentIndices.Dispose();
    //            HOperatorSet.TupleFind(hv_Rounded, hv_UniqValues.TupleSelect(hv_I), out hv_CurrentIndices);
    //        }

    //        //计算出现的次数
    //        hv_Count.Dispose();
    //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
    //        {
    //            hv_Count = new HTuple(hv_CurrentIndices.TupleLength()
    //                );
    //        }

    //        //如果当前次数大于之前记录的最大次数，则更新众数和对应的索引
    //        if ((int)(new HTuple(hv_Count.TupleGreater(hv_MaxCount))) != 0)
    //        {
    //            hv_MaxCount.Dispose();
    //            hv_MaxCount = new HTuple(hv_Count);
    //            hv_ModeValue.Dispose();
    //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
    //            {
    //                hv_ModeValue = hv_UniqValues.TupleSelect(
    //                    hv_I);
    //            }
    //            hv_ModeIndices.Dispose();
    //            hv_ModeIndices = new HTuple(hv_CurrentIndices);
    //        }
    //    }



    //    hv_gao.Dispose();
    //    hv_gao = new HTuple(hv_ModeValue);
    //    ho_Edges.Dispose();
    //    ho_Segments.Dispose();
    //    ho_Selected2.Dispose();
    //    ho_Selected3.Dispose();
    //    ho_Region1.Dispose();

    //    hv_Length.Dispose();
    //    hv_Rounded.Dispose();
    //    hv_Sorted.Dispose();
    //    hv_UniqValues.Dispose();
    //    hv_Result.Dispose();
    //    hv_Selected.Dispose();
    //    hv_MaxCount.Dispose();
    //    hv_ModeValue.Dispose();
    //    hv_ModeIndices.Dispose();
    //    hv_I.Dispose();
    //    hv_CurrentIndices.Dispose();
    //    hv_Count.Dispose();

    //    return;
    //}
    public void get_kuan_gao(HObject ho_Wafer_image2, out HTuple hv_kuan, out HTuple hv_gao)
    {
        HObject ho_Edges, ho_Segments, ho_Selected2, ho_Selected3;
        HObject ho_LongSegments, ho_LongSegments2;
        HTuple hv_Length = new HTuple(), hv_Rounded = new HTuple(), hv_Sorted = new HTuple();
        HTuple hv_UniqValues = new HTuple(), hv_MaxCount = new HTuple();
        HTuple hv_ModeValue = new HTuple(), hv_CurrentIndices = new HTuple(), hv_I = new HTuple();

        HOperatorSet.GenEmptyObj(out ho_Edges); HOperatorSet.GenEmptyObj(out ho_Segments);
        HOperatorSet.GenEmptyObj(out ho_Selected2); HOperatorSet.GenEmptyObj(out ho_Selected3);
        HOperatorSet.GenEmptyObj(out ho_LongSegments); HOperatorSet.GenEmptyObj(out ho_LongSegments2);

        hv_kuan = new HTuple(150);
        hv_gao = new HTuple(150);

        try
        {
            HOperatorSet.EdgesSubPix(ho_Wafer_image2, out ho_Edges, "canny", 1.5, 20, 40);
            HOperatorSet.SegmentContoursXld(ho_Edges, out ho_Segments, "lines", 5, 2, 2);

            // **得到宽 (只统计长度大于20的长线，无视噪点)**
            HOperatorSet.SelectContoursXld(ho_Segments, out ho_Selected2, "direction", -0.2, 0.2, 0, 0);
            HOperatorSet.SelectContoursXld(ho_Selected2, out ho_LongSegments, "contour_length", 20, 99999, -0.5, 0.5);
            HOperatorSet.LengthXld(ho_LongSegments, out hv_Length);
            HOperatorSet.TupleRound(hv_Length, out hv_Rounded);

            if (hv_Rounded.Length > 0)
            {
                HOperatorSet.TupleSort(hv_Rounded, out hv_Sorted);
                HOperatorSet.TupleUniq(hv_Sorted, out hv_UniqValues);
                hv_MaxCount = 0; hv_ModeValue = 150;
                for (hv_I = 0; (int)hv_I <= (int)((new HTuple(hv_UniqValues.TupleLength())) - 1); hv_I = (int)hv_I + 1)
                {
                    HOperatorSet.TupleFind(hv_Rounded, hv_UniqValues.TupleSelect(hv_I), out hv_CurrentIndices);
                    if ((int)(new HTuple((new HTuple(hv_CurrentIndices.TupleLength())).TupleGreater(hv_MaxCount))) != 0)
                    {
                        hv_MaxCount = new HTuple(hv_CurrentIndices.TupleLength());
                        hv_ModeValue = hv_UniqValues.TupleSelect(hv_I);
                    }
                }
                hv_kuan = new HTuple(hv_ModeValue.TupleSelect(0));
            }
            if (hv_kuan.D < 20) hv_kuan = 150; // 终极防死循环保护

            // **得到高 (只统计长度大于20的长线)**
            HOperatorSet.SelectContoursXld(ho_Segments, out ho_Selected3, "direction", 1.47, 1.67, 0, 0);
            HOperatorSet.SelectContoursXld(ho_Selected3, out ho_LongSegments2, "contour_length", 20, 99999, -0.5, 0.5);
            HOperatorSet.LengthXld(ho_LongSegments2, out hv_Length);
            HOperatorSet.TupleRound(hv_Length, out hv_Rounded);

            if (hv_Rounded.Length > 0)
            {
                HOperatorSet.TupleSort(hv_Rounded, out hv_Sorted);
                HOperatorSet.TupleUniq(hv_Sorted, out hv_UniqValues);
                hv_MaxCount = 0; hv_ModeValue = 150;
                for (hv_I = 0; (int)hv_I <= (int)((new HTuple(hv_UniqValues.TupleLength())) - 1); hv_I = (int)hv_I + 1)
                {
                    HOperatorSet.TupleFind(hv_Rounded, hv_UniqValues.TupleSelect(hv_I), out hv_CurrentIndices);
                    if ((int)(new HTuple((new HTuple(hv_CurrentIndices.TupleLength())).TupleGreater(hv_MaxCount))) != 0)
                    {
                        hv_MaxCount = new HTuple(hv_CurrentIndices.TupleLength());
                        hv_ModeValue = hv_UniqValues.TupleSelect(hv_I);
                    }
                }
                hv_gao = new HTuple(hv_ModeValue.TupleSelect(0));
            }
            if (hv_gao.D < 20) hv_gao = 150; // 终极防呆
        }
        finally
        {
            ho_Edges.Dispose(); ho_Segments.Dispose(); ho_Selected2.Dispose(); ho_Selected3.Dispose();
            ho_LongSegments.Dispose(); ho_LongSegments2.Dispose();
        }
    }
    public void get_max_region (HObject ho_region, out HObject ho_max_region)
  {



    // Local iconic variables 

    HObject ho_ConnectedRegions;

    // Local control variables 

    HTuple hv_Value = new HTuple(), hv_Max = new HTuple();
    HTuple hv_Indices = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_max_region);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);

    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_region, out ho_ConnectedRegions);
    hv_Value.Dispose();
    HOperatorSet.RegionFeatures(ho_ConnectedRegions, "area", out hv_Value);
    hv_Max.Dispose();
    HOperatorSet.TupleMax(hv_Value, out hv_Max);
    hv_Indices.Dispose();
    HOperatorSet.TupleFind(hv_Value, hv_Max, out hv_Indices);
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_max_region.Dispose();
    HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_max_region, hv_Indices+1);
    }




    ho_ConnectedRegions.Dispose();

    hv_Value.Dispose();
    hv_Max.Dispose();
    hv_Indices.Dispose();

    return;
  }

  public void get_original_line (HObject ho_region, out HObject ho_original_region_heng, 
      out HObject ho_original_region_shu, HTuple hv_kuan, HTuple hv_gao)
  {




    // Local iconic variables 

    HObject ho_hengxian, ho_ConnectedRegions;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_original_region_heng);
    HOperatorSet.GenEmptyObj(out ho_original_region_shu);
    HOperatorSet.GenEmptyObj(out ho_hengxian);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);

    //目标：获得只有某一个方向的线，考虑到破碎问题，所以必须只去除最短的另一个方向的网格线，破碎的
    //短线也必须留着，用于亚像素的拟合

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_hengxian.Dispose();
    HOperatorSet.OpeningRectangle1(ho_region, out ho_hengxian, hv_kuan/2, 1);
    }
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_hengxian, out ho_ConnectedRegions);






    ho_hengxian.Dispose();
    ho_ConnectedRegions.Dispose();


    return;
  }

  public void get_rectangle_chip (HObject ho_image, HObject ho_image_cut, HObject ho_shuxian_region, 
      HObject ho_hengxian_region, HObject ho_goucao, HObject ho_wafer_counter, out HObject ho_rectangle_wafer, 
      HTuple hv_Flag_dark_counter)
  {




    // Local iconic variables 

    HObject ho_ConnectedRegions=null, ho_RegionErosion=null;
    HObject ho_RegionFillUp=null, ho_All_rectangle_wafer=null;
    HObject ho_RegionFillUp1=null, ho_RegionBorder=null, ho_RegionDilation=null;
    HObject ho_bianyuan_rectangle_wafer=null, ho_RegionUnion=null;
    HObject ho_RegionUnion1=null, ho_RegionDifference=null;
    HObject ho_ConnectedRegions2=null, ho_ImageReduced=null;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_rectangle_wafer);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_RegionErosion);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
    HOperatorSet.GenEmptyObj(out ho_All_rectangle_wafer);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp1);
    HOperatorSet.GenEmptyObj(out ho_RegionBorder);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation);
    HOperatorSet.GenEmptyObj(out ho_bianyuan_rectangle_wafer);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HOperatorSet.GenEmptyObj(out ho_RegionDifference);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
    HOperatorSet.GenEmptyObj(out ho_ImageReduced);
    //此函数获得内部规整的矩形芯片，方法是把最边缘的一圈芯片去除掉


    if ((int)(new HTuple(hv_Flag_dark_counter.TupleEqual(1))) != 0)
    {
      ho_ConnectedRegions.Dispose();
      HOperatorSet.Connection(ho_image_cut, out ho_ConnectedRegions);
      ho_RegionErosion.Dispose();
      HOperatorSet.ErosionCircle(ho_ConnectedRegions, out ho_RegionErosion, 1);
      ho_RegionFillUp.Dispose();
      HOperatorSet.FillUp(ho_goucao, out ho_RegionFillUp);
      ho_All_rectangle_wafer.Dispose();
      HOperatorSet.SelectShapeProto(ho_RegionErosion, ho_RegionFillUp, out ho_All_rectangle_wafer, 
          "overlaps_abs", 1, 9999);

      ho_RegionFillUp1.Dispose();
      HOperatorSet.FillUp(ho_goucao, out ho_RegionFillUp1);
      ho_RegionBorder.Dispose();
      HOperatorSet.Boundary(ho_RegionFillUp1, out ho_RegionBorder, "inner");
      ho_RegionDilation.Dispose();
      HOperatorSet.DilationCircle(ho_RegionBorder, out ho_RegionDilation, 10);
      ho_bianyuan_rectangle_wafer.Dispose();
      HOperatorSet.SelectShapeProto(ho_All_rectangle_wafer, ho_RegionDilation, out ho_bianyuan_rectangle_wafer, 
          "overlaps_abs", 1, 99999);


      ho_RegionUnion.Dispose();
      HOperatorSet.Union1(ho_All_rectangle_wafer, out ho_RegionUnion);
      ho_RegionUnion1.Dispose();
      HOperatorSet.Union1(ho_bianyuan_rectangle_wafer, out ho_RegionUnion1);
      ho_RegionDifference.Dispose();
      HOperatorSet.Difference(ho_RegionUnion, ho_RegionUnion1, out ho_RegionDifference
          );
      ho_ConnectedRegions2.Dispose();
      HOperatorSet.Connection(ho_RegionDifference, out ho_ConnectedRegions2);

      ho_rectangle_wafer.Dispose();
      ho_rectangle_wafer = new HObject(ho_ConnectedRegions2);

    }

    if ((int)(new HTuple(hv_Flag_dark_counter.TupleEqual(0))) != 0)
    {
      ho_ImageReduced.Dispose();
      HOperatorSet.ReduceDomain(ho_image, ho_wafer_counter, out ho_ImageReduced);

      ho_ConnectedRegions.Dispose();
      HOperatorSet.Connection(ho_image_cut, out ho_ConnectedRegions);
      ho_RegionErosion.Dispose();
      HOperatorSet.ErosionCircle(ho_ConnectedRegions, out ho_RegionErosion, 1.5);
      ho_RegionFillUp.Dispose();
      HOperatorSet.FillUp(ho_goucao, out ho_RegionFillUp);
      ho_All_rectangle_wafer.Dispose();
      HOperatorSet.SelectShapeProto(ho_RegionErosion, ho_RegionFillUp, out ho_All_rectangle_wafer, 
          "overlaps_abs", 1, 9999);

      ho_RegionFillUp1.Dispose();
      HOperatorSet.FillUp(ho_goucao, out ho_RegionFillUp1);
      ho_RegionBorder.Dispose();
      HOperatorSet.Boundary(ho_wafer_counter, out ho_RegionBorder, "inner");
      ho_RegionDilation.Dispose();
      HOperatorSet.DilationCircle(ho_RegionBorder, out ho_RegionDilation, 3);
      ho_bianyuan_rectangle_wafer.Dispose();
      HOperatorSet.SelectShapeProto(ho_All_rectangle_wafer, ho_RegionDilation, out ho_bianyuan_rectangle_wafer, 
          "overlaps_abs", 1, 99999);


      ho_RegionUnion.Dispose();
      HOperatorSet.Union1(ho_All_rectangle_wafer, out ho_RegionUnion);
      ho_RegionUnion1.Dispose();
      HOperatorSet.Union1(ho_bianyuan_rectangle_wafer, out ho_RegionUnion1);
      ho_RegionDifference.Dispose();
      HOperatorSet.Difference(ho_RegionUnion, ho_RegionUnion1, out ho_RegionDifference
          );
      ho_ConnectedRegions2.Dispose();
      HOperatorSet.Connection(ho_RegionDifference, out ho_ConnectedRegions2);

      ho_rectangle_wafer.Dispose();
      ho_rectangle_wafer = new HObject(ho_ConnectedRegions2);

      //select_region_spatial (ConnectedRegions2, ConnectedRegions2, 'left', RegionIndex1, RegionIndex2)



    }






    ho_ConnectedRegions.Dispose();
    ho_RegionErosion.Dispose();
    ho_RegionFillUp.Dispose();
    ho_All_rectangle_wafer.Dispose();
    ho_RegionFillUp1.Dispose();
    ho_RegionBorder.Dispose();
    ho_RegionDilation.Dispose();
    ho_bianyuan_rectangle_wafer.Dispose();
    ho_RegionUnion.Dispose();
    ho_RegionUnion1.Dispose();
    ho_RegionDifference.Dispose();
    ho_ConnectedRegions2.Dispose();
    ho_ImageReduced.Dispose();


    return;
  }

  public void Get_row_col (HObject ho_total_wafer, HObject ho_defect_wafer, HObject ho_shuxian_region, 
      HObject ho_hengxian_region, HTuple hv_kuan, HTuple hv_gao, out HTuple hv_data_col_row)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_RegionUnion, ho_RegionUnion1, ho_RegionUnion2;
    HObject ho_RegionUnion3, ho_RegionDilation, ho_Rectangle;
    HObject ho_RegionIntersection, ho_hengxian_region1, ho_shuxian_region1;
    HObject ho_RegionMoved, ho_ObjectSelected=null, ho_choosed_hengxian=null;
    HObject ho_choosed_shuxian=null, ho_RegionUnion4, ho_RegionDifference;
    HObject ho_ConnectedRegions, ho_good_wafer;

    // Local control variables 

    HTuple hv_Result = new HTuple(), hv_Row1 = new HTuple();
    HTuple hv_Column1 = new HTuple(), hv_Row2 = new HTuple();
    HTuple hv_Column2 = new HTuple(), hv_Number = new HTuple();
    HTuple hv_i = new HTuple(), hv_R1_Single = new HTuple();
    HTuple hv_C1_Single = new HTuple(), hv_R2_Single = new HTuple();
    HTuple hv_C2_Single = new HTuple(), hv_R1_All = new HTuple();
    HTuple hv_C1_All = new HTuple(), hv_R2_All = new HTuple();
    HTuple hv_C2_All = new HTuple(), hv_FoundTupleIndex_heng = new HTuple();
    HTuple hv_TargetRegionIndex_heng = new HTuple(), hv_FoundTupleIndex_shu = new HTuple();
    HTuple hv_TargetRegionIndex_shu = new HTuple(), hv_list = new HTuple();
    HTuple hv_Result1 = new HTuple(), hv_FileHandle = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion2);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion3);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation);
    HOperatorSet.GenEmptyObj(out ho_Rectangle);
    HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
    HOperatorSet.GenEmptyObj(out ho_hengxian_region1);
    HOperatorSet.GenEmptyObj(out ho_shuxian_region1);
    HOperatorSet.GenEmptyObj(out ho_RegionMoved);
    HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
    HOperatorSet.GenEmptyObj(out ho_choosed_hengxian);
    HOperatorSet.GenEmptyObj(out ho_choosed_shuxian);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion4);
    HOperatorSet.GenEmptyObj(out ho_RegionDifference);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_good_wafer);
    hv_data_col_row = new HTuple();
    hv_Result.Dispose();
    hv_Result = new HTuple();
    ho_RegionUnion.Dispose();
    HOperatorSet.Union1(ho_shuxian_region, out ho_RegionUnion);
    ho_RegionUnion1.Dispose();
    HOperatorSet.Union1(ho_hengxian_region, out ho_RegionUnion1);
    ho_RegionUnion2.Dispose();
    HOperatorSet.Union2(ho_RegionUnion, ho_RegionUnion1, out ho_RegionUnion2);
    ho_RegionUnion3.Dispose();
    HOperatorSet.Union1(ho_defect_wafer, out ho_RegionUnion3);
    ho_RegionDilation.Dispose();
    HOperatorSet.DilationCircle(ho_RegionUnion3, out ho_RegionDilation, 3);
    hv_Row1.Dispose();hv_Column1.Dispose();hv_Row2.Dispose();hv_Column2.Dispose();
    HOperatorSet.SmallestRectangle1(ho_RegionDilation, out hv_Row1, out hv_Column1, 
        out hv_Row2, out hv_Column2);
    ho_Rectangle.Dispose();
    HOperatorSet.GenRectangle1(out ho_Rectangle, hv_Row1, hv_Column1, hv_Row2, hv_Column2);

    ho_RegionIntersection.Dispose();
    HOperatorSet.Intersection(ho_RegionUnion2, ho_Rectangle, out ho_RegionIntersection
        );
    ho_hengxian_region1.Dispose();
    HOperatorSet.SelectShapeProto(ho_hengxian_region, ho_RegionIntersection, out ho_hengxian_region1, 
        "overlaps_abs", 1, 99999);
    ho_shuxian_region1.Dispose();
    HOperatorSet.SelectShapeProto(ho_shuxian_region, ho_RegionIntersection, out ho_shuxian_region1, 
        "overlaps_abs", 1, 99900);

    ho_RegionMoved.Dispose();
    HOperatorSet.MoveRegion(ho_defect_wafer, out ho_RegionMoved, -5, -5);

    hv_Number.Dispose();
    HOperatorSet.CountObj(ho_defect_wafer, out hv_Number);
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.SortRegion(ho_RegionMoved, out ExpTmpOutVar_0, "character", "true", 
        "row");
    ho_RegionMoved.Dispose();
    ho_RegionMoved = ExpTmpOutVar_0;
    }

    HTuple end_val18 = hv_Number;
    HTuple step_val18 = 1;
    for (hv_i=1; hv_i.Continue(end_val18, step_val18); hv_i = hv_i.TupleAdd(step_val18))
    {
      ho_ObjectSelected.Dispose();
      HOperatorSet.SelectObj(ho_RegionMoved, out ho_ObjectSelected, hv_i);
      //select_shape_proto (hengxian_region1, ObjectSelected, SelectedRegion_hang, 'overlaps_abs', 1, 99999)
      //select_shape_proto (shuxian_region1, ObjectSelected, SelectedRegion_lie, 'overlaps_abs', 1, 99999)

      //找列找行
      //找第几行
      ho_choosed_hengxian.Dispose();
      HOperatorSet.SelectShapeProto(ho_hengxian_region1, ho_ObjectSelected, out ho_choosed_hengxian, 
          "overlaps_abs", 1, 100);

      //1. 获取单一区域的特征坐标（smallest_rectangle1 算出来的坐标是严丝合缝的整数）
      hv_R1_Single.Dispose();hv_C1_Single.Dispose();hv_R2_Single.Dispose();hv_C2_Single.Dispose();
      HOperatorSet.SmallestRectangle1(ho_choosed_hengxian, out hv_R1_Single, out hv_C1_Single, 
          out hv_R2_Single, out hv_C2_Single);

      //2. 获取目标集合中所有区域的特征坐标数组
      hv_R1_All.Dispose();hv_C1_All.Dispose();hv_R2_All.Dispose();hv_C2_All.Dispose();
      HOperatorSet.SmallestRectangle1(ho_hengxian_region1, out hv_R1_All, out hv_C1_All, 
          out hv_R2_All, out hv_C2_All);

      //3. 在数组中寻找相同的坐标位置
      hv_FoundTupleIndex_heng.Dispose();
      HOperatorSet.TupleFind(hv_R1_All, hv_R1_Single, out hv_FoundTupleIndex_heng);

      //【核心陷阱注意】：
      //tuple_find 返回的 Tuple 数组索引是从 0 开始的！
      //而 Halcon 里面 Region 的对象索引（用 select_obj 提取时）是从 1 开始的！
      //所以必须加 1：
      hv_TargetRegionIndex_heng.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_TargetRegionIndex_heng = hv_FoundTupleIndex_heng+1;
      }


      //找第几列
      //先把竖线排序
      {
      HObject ExpTmpOutVar_0;
      HOperatorSet.SortRegion(ho_shuxian_region1, out ExpTmpOutVar_0, "character", 
          "true", "column");
      ho_shuxian_region1.Dispose();
      ho_shuxian_region1 = ExpTmpOutVar_0;
      }

      ho_choosed_shuxian.Dispose();
      HOperatorSet.SelectShapeProto(ho_shuxian_region1, ho_ObjectSelected, out ho_choosed_shuxian, 
          "overlaps_abs", 1, 100);
      //1. 获取单一区域的特征坐标（smallest_rectangle1 算出来的坐标是严丝合缝的整数）
      hv_R1_Single.Dispose();hv_C1_Single.Dispose();hv_R2_Single.Dispose();hv_C2_Single.Dispose();
      HOperatorSet.SmallestRectangle1(ho_choosed_shuxian, out hv_R1_Single, out hv_C1_Single, 
          out hv_R2_Single, out hv_C2_Single);

      //2. 获取目标集合中所有区域的特征坐标数组
      hv_R1_All.Dispose();hv_C1_All.Dispose();hv_R2_All.Dispose();hv_C2_All.Dispose();
      HOperatorSet.SmallestRectangle1(ho_shuxian_region1, out hv_R1_All, out hv_C1_All, 
          out hv_R2_All, out hv_C2_All);

      //3. 在数组中寻找相同的坐标位置
      hv_FoundTupleIndex_shu.Dispose();
      HOperatorSet.TupleFind(hv_C1_All, hv_C1_Single, out hv_FoundTupleIndex_shu);
      hv_TargetRegionIndex_shu.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_TargetRegionIndex_shu = hv_FoundTupleIndex_shu+1;
      }

      //把数据放在数组里
      hv_list.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_list = new HTuple();
      hv_list = hv_list.TupleConcat(hv_TargetRegionIndex_heng, hv_TargetRegionIndex_shu);
      hv_list = hv_list.TupleConcat(0);
      }
      {
      HTuple ExpTmpOutVar_0;
      HOperatorSet.TupleConcat(hv_Result, hv_list, out ExpTmpOutVar_0);
      hv_Result.Dispose();
      hv_Result = ExpTmpOutVar_0;
      }

    }

    //*********************************************
    //找好的芯片
    hv_Result1.Dispose();
    hv_Result1 = new HTuple();
    ho_RegionUnion.Dispose();
    HOperatorSet.Union1(ho_shuxian_region, out ho_RegionUnion);
    ho_RegionUnion1.Dispose();
    HOperatorSet.Union1(ho_hengxian_region, out ho_RegionUnion1);
    ho_RegionUnion2.Dispose();
    HOperatorSet.Union2(ho_RegionUnion, ho_RegionUnion1, out ho_RegionUnion2);
    ho_RegionUnion3.Dispose();
    HOperatorSet.Union1(ho_defect_wafer, out ho_RegionUnion3);
    ho_RegionUnion4.Dispose();
    HOperatorSet.Union1(ho_total_wafer, out ho_RegionUnion4);
    ho_RegionDifference.Dispose();
    HOperatorSet.Difference(ho_RegionUnion4, ho_RegionUnion3, out ho_RegionDifference
        );
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_RegionDifference, out ho_ConnectedRegions);
    ho_good_wafer.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_good_wafer, "area", "and", 
        1, 99999);
    ho_RegionDilation.Dispose();
    HOperatorSet.DilationCircle(ho_good_wafer, out ho_RegionDilation, 3);


    ho_RegionIntersection.Dispose();
    HOperatorSet.Intersection(ho_RegionUnion2, ho_Rectangle, out ho_RegionIntersection
        );
    ho_hengxian_region1.Dispose();
    HOperatorSet.SelectShapeProto(ho_hengxian_region, ho_RegionIntersection, out ho_hengxian_region1, 
        "overlaps_abs", 1, 99999);
    ho_shuxian_region1.Dispose();
    HOperatorSet.SelectShapeProto(ho_shuxian_region, ho_RegionIntersection, out ho_shuxian_region1, 
        "overlaps_abs", 1, 99900);

    ho_RegionMoved.Dispose();
    HOperatorSet.MoveRegion(ho_good_wafer, out ho_RegionMoved, -5, -5);

    hv_Number.Dispose();
    HOperatorSet.CountObj(ho_good_wafer, out hv_Number);
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.SortRegion(ho_RegionMoved, out ExpTmpOutVar_0, "character", "true", 
        "row");
    ho_RegionMoved.Dispose();
    ho_RegionMoved = ExpTmpOutVar_0;
    }

    HTuple end_val87 = hv_Number;
    HTuple step_val87 = 1;
    for (hv_i=1; hv_i.Continue(end_val87, step_val87); hv_i = hv_i.TupleAdd(step_val87))
    {
      ho_ObjectSelected.Dispose();
      HOperatorSet.SelectObj(ho_RegionMoved, out ho_ObjectSelected, hv_i);
      //select_shape_proto (hengxian_region1, ObjectSelected, SelectedRegion_hang, 'overlaps_abs', 1, 99999)
      //select_shape_proto (shuxian_region1, ObjectSelected, SelectedRegion_lie, 'overlaps_abs', 1, 99999)

      //找列找行
      //找第几行
      ho_choosed_hengxian.Dispose();
      HOperatorSet.SelectShapeProto(ho_hengxian_region1, ho_ObjectSelected, out ho_choosed_hengxian, 
          "overlaps_abs", 1, 100);

      //1. 获取单一区域的特征坐标（smallest_rectangle1 算出来的坐标是严丝合缝的整数）
      hv_R1_Single.Dispose();hv_C1_Single.Dispose();hv_R2_Single.Dispose();hv_C2_Single.Dispose();
      HOperatorSet.SmallestRectangle1(ho_choosed_hengxian, out hv_R1_Single, out hv_C1_Single, 
          out hv_R2_Single, out hv_C2_Single);

      //2. 获取目标集合中所有区域的特征坐标数组
      hv_R1_All.Dispose();hv_C1_All.Dispose();hv_R2_All.Dispose();hv_C2_All.Dispose();
      HOperatorSet.SmallestRectangle1(ho_hengxian_region1, out hv_R1_All, out hv_C1_All, 
          out hv_R2_All, out hv_C2_All);

      //3. 在数组中寻找相同的坐标位置
      hv_FoundTupleIndex_heng.Dispose();
      HOperatorSet.TupleFind(hv_R1_All, hv_R1_Single, out hv_FoundTupleIndex_heng);

      //【核心陷阱注意】：
      //tuple_find 返回的 Tuple 数组索引是从 0 开始的！
      //而 Halcon 里面 Region 的对象索引（用 select_obj 提取时）是从 1 开始的！
      //所以必须加 1：
      hv_TargetRegionIndex_heng.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_TargetRegionIndex_heng = hv_FoundTupleIndex_heng+1;
      }


      //找第几列
      //先把竖线排序
      {
      HObject ExpTmpOutVar_0;
      HOperatorSet.SortRegion(ho_shuxian_region1, out ExpTmpOutVar_0, "character", 
          "true", "column");
      ho_shuxian_region1.Dispose();
      ho_shuxian_region1 = ExpTmpOutVar_0;
      }

      ho_choosed_shuxian.Dispose();
      HOperatorSet.SelectShapeProto(ho_shuxian_region1, ho_ObjectSelected, out ho_choosed_shuxian, 
          "overlaps_abs", 1, 100);
      //1. 获取单一区域的特征坐标（smallest_rectangle1 算出来的坐标是严丝合缝的整数）
      hv_R1_Single.Dispose();hv_C1_Single.Dispose();hv_R2_Single.Dispose();hv_C2_Single.Dispose();
      HOperatorSet.SmallestRectangle1(ho_choosed_shuxian, out hv_R1_Single, out hv_C1_Single, 
          out hv_R2_Single, out hv_C2_Single);

      //2. 获取目标集合中所有区域的特征坐标数组
      hv_R1_All.Dispose();hv_C1_All.Dispose();hv_R2_All.Dispose();hv_C2_All.Dispose();
      HOperatorSet.SmallestRectangle1(ho_shuxian_region1, out hv_R1_All, out hv_C1_All, 
          out hv_R2_All, out hv_C2_All);

      //3. 在数组中寻找相同的坐标位置
      hv_FoundTupleIndex_shu.Dispose();
      HOperatorSet.TupleFind(hv_C1_All, hv_C1_Single, out hv_FoundTupleIndex_shu);
      hv_TargetRegionIndex_shu.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_TargetRegionIndex_shu = hv_FoundTupleIndex_shu+1;
      }

      //把数据放在数组里
      hv_list.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_list = new HTuple();
      hv_list = hv_list.TupleConcat(hv_TargetRegionIndex_heng, hv_TargetRegionIndex_shu);
      hv_list = hv_list.TupleConcat(1);
      }
      {
      HTuple ExpTmpOutVar_0;
      HOperatorSet.TupleConcat(hv_Result1, hv_list, out ExpTmpOutVar_0);
      hv_Result1.Dispose();
      hv_Result1 = ExpTmpOutVar_0;
      }

    }

    {
    HTuple ExpTmpOutVar_0;
    HOperatorSet.TupleConcat(hv_Result, hv_Result1, out ExpTmpOutVar_0);
    hv_Result.Dispose();
    hv_Result = ExpTmpOutVar_0;
    }
    // stop(...); only in hdevelop
    //*********************************************
    //1. 假设你的离散 Region 变量名为 ConnectedRegions
    //如果还没打散，请先使用 connection (SelectedRegions, ConnectedRegions)

    //--- 第一步：获取所有中心点并计算整体倾斜角度 ---
    //area_center (total_wafer, Area, Rows, Cols)

    //利用所有中心点拟合一条基准线来确定倾斜角度 Phi
    //gen_contour_polygon_xld (Contour, Rows, Cols)
    //fit_line_contour_xld (Contour, 'tukey', -1, 0, 5, 2, RowBegin, ColBegin, RowEnd, ColEnd, Nr, Nc, Dist)
    //计算这条线的角度
    //line_orientation (RowBegin, ColBegin, RowEnd, ColEnd, Phi)

    //--- 第二步：补偿旋转，将坐标“转正” ---
    //建立旋转矩阵，将原始坐标投影到水平/垂直方向
    //hom_mat2d_identity (HomMat2DIdentity)
    //hom_mat2d_rotate (HomMat2DIdentity, -Phi, 0, 0, HomMat2DRotate)
    //affine_trans_point_2d (HomMat2DRotate, Rows, Cols, RowsTrans, ColsTrans)

    //--- 第三步：基于转正后的坐标分配行列 ---
    //设定行、列间隔的容差（通常设为芯片间距的一半）
    //你可以根据实际图像微调这个 Delta 值
    //Delta := 10

    //初始化行列数组
    //RowIndices := []
    //ColIndices := []

    //获取转正后的坐标范围
    //tuple_min (RowsTrans, MinRow)
    //tuple_min (ColsTrans, MinCol)

    //计算相对索引（通过除以间距并取整，这种方法对倾斜和缺失最鲁棒）
    //如果你不知道间距，可以先计算相邻点的差值
    //--- 自动计算行间距 ---
    //tuple_sort (RowsTrans, SortedRows)
    //使用切片减法替代 tuple_diff
    //DiffRows := SortedRows[1:|SortedRows|-1] - SortedRows[0:|SortedRows|-2]
    //取中位数作为标准间距（排除掉差值几乎为 0 的同点，假设间距大于 5 像素）
    //tuple_median (DiffRows[DiffRows > 5], RowSpacing)

    //--- 自动计算列间距 ---
    //tuple_sort (ColsTrans, SortedCols)
    //DiffCols := SortedCols[1:|SortedCols|-1] - SortedCols[0:|SortedCols|-2]
    //tuple_median (DiffCols[DiffCols > 5], ColSpacing)

    //生成最终索引 (从 1 开始)
    //for i := 0 to |Rows| - 1 by 1
      //RowIndices[i] := round((RowsTrans[i] - MinRow) / RowSpacing) + 1
      //ColIndices[i] := round((ColsTrans[i] - MinCol) / ColSpacing) + 1
    //endfor

    //--- 第四步：可视化结果（可选） ---
    //dev_open_window (0, 0, 512, 512, 'black', WindowHandle)
    if (HDevWindowStack.IsOpen())
    {
      //dev_display (total_wafer)
    }
    //set_display_font (WindowHandle, 12, 'mono', 'true', 'false')

    //for i := 0 to |Rows| - 1 by 1
      //disp_message (WindowHandle, RowIndices[i] + ',' + ColIndices[i], 'image', Rows[i], Cols[i], 'white', 'false')
    //endfor





    //stop ()


    //*********************************************










    //打开文件（'output' 表示输出模式）
    hv_FileHandle.Dispose();
    HOperatorSet.OpenFile("output.txt", "output", out hv_FileHandle);

    //循环遍历数组，将每个元素写入一行
    for (hv_i=0; (int)hv_i<=(int)((new HTuple(hv_Result.TupleLength()))-1); hv_i = (int)hv_i + 1)
    {

      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      HOperatorSet.FwriteString(hv_FileHandle, (hv_Result.TupleSelect(hv_i))+" ");
      }
      if ((int)(new HTuple((((hv_i+1)%3)).TupleEqual(0))) != 0)
      {
        HOperatorSet.FwriteString(hv_FileHandle, "\n");
      }
    }

    //关闭文件
    HOperatorSet.CloseFile(hv_FileHandle);



    //stop ()
    ho_RegionUnion.Dispose();
    ho_RegionUnion1.Dispose();
    ho_RegionUnion2.Dispose();
    ho_RegionUnion3.Dispose();
    ho_RegionDilation.Dispose();
    ho_Rectangle.Dispose();
    ho_RegionIntersection.Dispose();
    ho_hengxian_region1.Dispose();
    ho_shuxian_region1.Dispose();
    ho_RegionMoved.Dispose();
    ho_ObjectSelected.Dispose();
    ho_choosed_hengxian.Dispose();
    ho_choosed_shuxian.Dispose();
    ho_RegionUnion4.Dispose();
    ho_RegionDifference.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_good_wafer.Dispose();

    hv_Result.Dispose();
    hv_Row1.Dispose();
    hv_Column1.Dispose();
    hv_Row2.Dispose();
    hv_Column2.Dispose();
    hv_Number.Dispose();
    hv_i.Dispose();
    hv_R1_Single.Dispose();
    hv_C1_Single.Dispose();
    hv_R2_Single.Dispose();
    hv_C2_Single.Dispose();
    hv_R1_All.Dispose();
    hv_C1_All.Dispose();
    hv_R2_All.Dispose();
    hv_C2_All.Dispose();
    hv_FoundTupleIndex_heng.Dispose();
    hv_TargetRegionIndex_heng.Dispose();
    hv_FoundTupleIndex_shu.Dispose();
    hv_TargetRegionIndex_shu.Dispose();
    hv_list.Dispose();
    hv_Result1.Dispose();
    hv_FileHandle.Dispose();

    return;
  }

  public void get_wafer (HObject ho_Image, out HObject ho_ImageCropped_Circle)
  {



    // Local iconic variables 

    HObject ho_Red, ho_Green, ho_Blue, ho_Hue;
    HObject ho_Saturation, ho_Intensity, ho_HighSaturation;
    HObject ho_HueHighSaturation, ho_YellowRegion, ho_YellowRegionClean;
    HObject ho_YellowRegionTemp, ho_ConnectedRegions, ho_YellowRegionFinal;
    HObject ho_Contours, ho_PerfectFilledCircle, ho_InnerCircleRaw;
    HObject ho_InnerConnectedRegions, ho_InnerCircleOnly, ho_ImageCropped_Rect;
    HObject ho_ImageReduced;

    // Local control variables 

    HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
    HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
    HTuple hv_Radius = new HTuple(), hv_StartPhi = new HTuple();
    HTuple hv_EndPhi = new HTuple(), hv_PointOrder = new HTuple();
    HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
    HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_ImageCropped_Circle);
    HOperatorSet.GenEmptyObj(out ho_Red);
    HOperatorSet.GenEmptyObj(out ho_Green);
    HOperatorSet.GenEmptyObj(out ho_Blue);
    HOperatorSet.GenEmptyObj(out ho_Hue);
    HOperatorSet.GenEmptyObj(out ho_Saturation);
    HOperatorSet.GenEmptyObj(out ho_Intensity);
    HOperatorSet.GenEmptyObj(out ho_HighSaturation);
    HOperatorSet.GenEmptyObj(out ho_HueHighSaturation);
    HOperatorSet.GenEmptyObj(out ho_YellowRegion);
    HOperatorSet.GenEmptyObj(out ho_YellowRegionClean);
    HOperatorSet.GenEmptyObj(out ho_YellowRegionTemp);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_YellowRegionFinal);
    HOperatorSet.GenEmptyObj(out ho_Contours);
    HOperatorSet.GenEmptyObj(out ho_PerfectFilledCircle);
    HOperatorSet.GenEmptyObj(out ho_InnerCircleRaw);
    HOperatorSet.GenEmptyObj(out ho_InnerConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_InnerCircleOnly);
    HOperatorSet.GenEmptyObj(out ho_ImageCropped_Rect);
    HOperatorSet.GenEmptyObj(out ho_ImageReduced);
    hv_Width.Dispose();hv_Height.Dispose();
    HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

    //===================== 3. RGB → HSV =====================
    ho_Red.Dispose();ho_Green.Dispose();ho_Blue.Dispose();
    HOperatorSet.Decompose3(ho_Image, out ho_Red, out ho_Green, out ho_Blue);
    ho_Hue.Dispose();ho_Saturation.Dispose();ho_Intensity.Dispose();
    HOperatorSet.TransFromRgb(ho_Red, ho_Green, ho_Blue, out ho_Hue, out ho_Saturation, 
        out ho_Intensity, "hsv");

    //===================== 4. 黄色区域提取 =====================
    ho_HighSaturation.Dispose();
    HOperatorSet.Threshold(ho_Saturation, out ho_HighSaturation, 60, 255);
    ho_HueHighSaturation.Dispose();
    HOperatorSet.ReduceDomain(ho_Hue, ho_HighSaturation, out ho_HueHighSaturation
        );
    ho_YellowRegion.Dispose();
    HOperatorSet.Threshold(ho_HueHighSaturation, out ho_YellowRegion, 20, 60);

    //===================== 5. 基础形态学去噪 =====================
    ho_YellowRegionClean.Dispose();
    HOperatorSet.ClosingCircle(ho_YellowRegion, out ho_YellowRegionClean, 3);
    ho_YellowRegionTemp.Dispose();
    HOperatorSet.OpeningCircle(ho_YellowRegionClean, out ho_YellowRegionTemp, 2);

    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_YellowRegionTemp, out ho_ConnectedRegions);
    ho_YellowRegionFinal.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_YellowRegionFinal, "area", 
        "and", 5000, 9999999);

    //===================== 6. 圆形拟合 + 提取内环 =====================
    ho_Contours.Dispose();
    HOperatorSet.GenContourRegionXld(ho_YellowRegionFinal, out ho_Contours, "border");
    hv_Row.Dispose();hv_Column.Dispose();hv_Radius.Dispose();hv_StartPhi.Dispose();hv_EndPhi.Dispose();hv_PointOrder.Dispose();
    HOperatorSet.FitCircleContourXld(ho_Contours, "algebraic", -1, 0, 0, 3, 2, out hv_Row, 
        out hv_Column, out hv_Radius, out hv_StartPhi, out hv_EndPhi, out hv_PointOrder);
    ho_PerfectFilledCircle.Dispose();
    HOperatorSet.GenCircle(out ho_PerfectFilledCircle, hv_Row, hv_Column, hv_Radius);
    ho_InnerCircleRaw.Dispose();
    HOperatorSet.Difference(ho_PerfectFilledCircle, ho_YellowRegionFinal, out ho_InnerCircleRaw
        );

    //===================== 7. 筛选中心最大实心圆 =====================
    ho_InnerConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_InnerCircleRaw, out ho_InnerConnectedRegions);
    ho_InnerCircleOnly.Dispose();
    HOperatorSet.SelectShapeStd(ho_InnerConnectedRegions, out ho_InnerCircleOnly, 
        "max_area", 70);

    //===================== 8. 裁剪图像 =====================
    //--- 矩形裁剪 ---
    hv_Row1.Dispose();hv_Column1.Dispose();hv_Row2.Dispose();hv_Column2.Dispose();
    HOperatorSet.SmallestRectangle1(ho_InnerCircleOnly, out hv_Row1, out hv_Column1, 
        out hv_Row2, out hv_Column2);
    ho_ImageCropped_Rect.Dispose();
    HOperatorSet.CropRectangle1(ho_Image, out ho_ImageCropped_Rect, hv_Row1, hv_Column1, 
        hv_Row2, hv_Column2);

    //--- 纯圆形裁剪 ---
    ho_ImageReduced.Dispose();
    HOperatorSet.ReduceDomain(ho_Image, ho_InnerCircleOnly, out ho_ImageReduced);
    ho_ImageCropped_Circle.Dispose();
    HOperatorSet.CropDomain(ho_ImageReduced, out ho_ImageCropped_Circle);

    //===================== 9. 自动保存结果（原图像同目录） =====================
    //保存矩形裁剪结果
    //write_image (ImageCropped_Rect, 'bmp', 0, 'D:/desktop/color/tupian/Image_cropped_rect.bmp')
    //保存圆形裁剪结果
    //write_image (ImageCropped_Circle, 'bmp', 0, 'D:/desktop/color/tupian/Image_cropped_circle.bmp')



    ho_Red.Dispose();
    ho_Green.Dispose();
    ho_Blue.Dispose();
    ho_Hue.Dispose();
    ho_Saturation.Dispose();
    ho_Intensity.Dispose();
    ho_HighSaturation.Dispose();
    ho_HueHighSaturation.Dispose();
    ho_YellowRegion.Dispose();
    ho_YellowRegionClean.Dispose();
    ho_YellowRegionTemp.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_YellowRegionFinal.Dispose();
    ho_Contours.Dispose();
    ho_PerfectFilledCircle.Dispose();
    ho_InnerCircleRaw.Dispose();
    ho_InnerConnectedRegions.Dispose();
    ho_InnerCircleOnly.Dispose();
    ho_ImageCropped_Rect.Dispose();
    ho_ImageReduced.Dispose();

    hv_Width.Dispose();
    hv_Height.Dispose();
    hv_Row.Dispose();
    hv_Column.Dispose();
    hv_Radius.Dispose();
    hv_StartPhi.Dispose();
    hv_EndPhi.Dispose();
    hv_PointOrder.Dispose();
    hv_Row1.Dispose();
    hv_Column1.Dispose();
    hv_Row2.Dispose();
    hv_Column2.Dispose();

    return;
  }

  public void get_wafer_counter (HObject ho_ImageRefRot, HObject ho_original_shuxian_region, 
      HObject ho_original_hengxian_region, out HObject ho_StairFilled, HTuple hv_Flag_dark_counter)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_AllLines=null, ho_GridUnion=null;
    HObject ho_Region_RowStep=null, ho_Rect=null, ho_Region_ColStep=null;
    HObject ho_Rect2=null, ho_RowUnion=null, ho_ColUnion=null;
    HObject ho_StairOutline=null;

    // Local control variables 

    HTuple hv_Rows = new HTuple(), hv_Cols = new HTuple();
    HTuple hv_RowsSorted = new HTuple(), hv_UniqueRows = new HTuple();
    HTuple hv_i = new HTuple(), hv_RowVal = new HTuple(), hv_Idx = new HTuple();
    HTuple hv_ColSub = new HTuple(), hv_MinC = new HTuple();
    HTuple hv_MaxC = new HTuple(), hv_ColsSorted = new HTuple();
    HTuple hv_UniqueCols = new HTuple(), hv_j = new HTuple();
    HTuple hv_ColVal = new HTuple(), hv_Idx2 = new HTuple();
    HTuple hv_RowSub = new HTuple(), hv_MinR = new HTuple();
    HTuple hv_MaxR = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_StairFilled);
    HOperatorSet.GenEmptyObj(out ho_AllLines);
    HOperatorSet.GenEmptyObj(out ho_GridUnion);
    HOperatorSet.GenEmptyObj(out ho_Region_RowStep);
    HOperatorSet.GenEmptyObj(out ho_Rect);
    HOperatorSet.GenEmptyObj(out ho_Region_ColStep);
    HOperatorSet.GenEmptyObj(out ho_Rect2);
    HOperatorSet.GenEmptyObj(out ho_RowUnion);
    HOperatorSet.GenEmptyObj(out ho_ColUnion);
    HOperatorSet.GenEmptyObj(out ho_StairOutline);
    //============================================



    if ((int)(new HTuple(hv_Flag_dark_counter.TupleEqual(0))) != 0)
    {
      //1. 合并横竖线
      //============================================
      ho_AllLines.Dispose();
      HOperatorSet.ConcatObj(ho_original_hengxian_region, ho_original_shuxian_region, 
          out ho_AllLines);
      ho_GridUnion.Dispose();
      HOperatorSet.Union1(ho_AllLines, out ho_GridUnion);

      //============================================
      //2. 获取点
      //============================================
      hv_Rows.Dispose();hv_Cols.Dispose();
      HOperatorSet.GetRegionPoints(ho_GridUnion, out hv_Rows, out hv_Cols);

      //============================================
      //3. 行方向构造（横向阶梯）
      //============================================
      hv_RowsSorted.Dispose();
      HOperatorSet.TupleSort(hv_Rows, out hv_RowsSorted);
      hv_UniqueRows.Dispose();
      HOperatorSet.TupleUniq(hv_RowsSorted, out hv_UniqueRows);

      ho_Region_RowStep.Dispose();
      HOperatorSet.GenEmptyRegion(out ho_Region_RowStep);

      for (hv_i=0; (int)hv_i<=(int)((new HTuple(hv_UniqueRows.TupleLength()))-1); hv_i = (int)hv_i + 1)
      {

        hv_RowVal.Dispose();
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        hv_RowVal = hv_UniqueRows.TupleSelect(
            hv_i);
        }

        hv_Idx.Dispose();
        HOperatorSet.TupleFind(hv_Rows, hv_RowVal, out hv_Idx);
        hv_ColSub.Dispose();
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        hv_ColSub = hv_Cols.TupleSelect(
            hv_Idx);
        }

        hv_MinC.Dispose();
        HOperatorSet.TupleMin(hv_ColSub, out hv_MinC);
        hv_MaxC.Dispose();
        HOperatorSet.TupleMax(hv_ColSub, out hv_MaxC);

        ho_Rect.Dispose();
        HOperatorSet.GenRectangle1(out ho_Rect, hv_RowVal, hv_MinC, hv_RowVal, hv_MaxC);
        {
        HObject ExpTmpOutVar_0;
        HOperatorSet.ConcatObj(ho_Region_RowStep, ho_Rect, out ExpTmpOutVar_0);
        ho_Region_RowStep.Dispose();
        ho_Region_RowStep = ExpTmpOutVar_0;
        }

      }

      //============================================
      //4. 列方向构造（纵向阶梯）
      //============================================
      hv_ColsSorted.Dispose();
      HOperatorSet.TupleSort(hv_Cols, out hv_ColsSorted);
      hv_UniqueCols.Dispose();
      HOperatorSet.TupleUniq(hv_ColsSorted, out hv_UniqueCols);

      ho_Region_ColStep.Dispose();
      HOperatorSet.GenEmptyRegion(out ho_Region_ColStep);

      for (hv_j=0; (int)hv_j<=(int)((new HTuple(hv_UniqueCols.TupleLength()))-1); hv_j = (int)hv_j + 1)
      {

        hv_ColVal.Dispose();
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        hv_ColVal = hv_UniqueCols.TupleSelect(
            hv_j);
        }

        hv_Idx2.Dispose();
        HOperatorSet.TupleFind(hv_Cols, hv_ColVal, out hv_Idx2);
        hv_RowSub.Dispose();
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        hv_RowSub = hv_Rows.TupleSelect(
            hv_Idx2);
        }

        hv_MinR.Dispose();
        HOperatorSet.TupleMin(hv_RowSub, out hv_MinR);
        hv_MaxR.Dispose();
        HOperatorSet.TupleMax(hv_RowSub, out hv_MaxR);

        ho_Rect2.Dispose();
        HOperatorSet.GenRectangle1(out ho_Rect2, hv_MinR, hv_ColVal, hv_MaxR, hv_ColVal);
        {
        HObject ExpTmpOutVar_0;
        HOperatorSet.ConcatObj(ho_Region_ColStep, ho_Rect2, out ExpTmpOutVar_0);
        ho_Region_ColStep.Dispose();
        ho_Region_ColStep = ExpTmpOutVar_0;
        }

      }

      //============================================
      //5. 合并两个方向（关键）
      //============================================
      ho_RowUnion.Dispose();
      HOperatorSet.Union1(ho_Region_RowStep, out ho_RowUnion);
      ho_ColUnion.Dispose();
      HOperatorSet.Union1(ho_Region_ColStep, out ho_ColUnion);

      ho_StairOutline.Dispose();
      HOperatorSet.Union2(ho_RowUnion, ho_ColUnion, out ho_StairOutline);

      //============================================
      //6. 填充内部
      //============================================
      ho_StairFilled.Dispose();
      HOperatorSet.FillUp(ho_StairOutline, out ho_StairFilled);
      //stop ()
    }





    ho_AllLines.Dispose();
    ho_GridUnion.Dispose();
    ho_Region_RowStep.Dispose();
    ho_Rect.Dispose();
    ho_Region_ColStep.Dispose();
    ho_Rect2.Dispose();
    ho_RowUnion.Dispose();
    ho_ColUnion.Dispose();
    ho_StairOutline.Dispose();

    hv_Rows.Dispose();
    hv_Cols.Dispose();
    hv_RowsSorted.Dispose();
    hv_UniqueRows.Dispose();
    hv_i.Dispose();
    hv_RowVal.Dispose();
    hv_Idx.Dispose();
    hv_ColSub.Dispose();
    hv_MinC.Dispose();
    hv_MaxC.Dispose();
    hv_ColsSorted.Dispose();
    hv_UniqueCols.Dispose();
    hv_j.Dispose();
    hv_ColVal.Dispose();
    hv_Idx2.Dispose();
    hv_RowSub.Dispose();
    hv_MinR.Dispose();
    hv_MaxR.Dispose();

    return;


  }

    public void hengxian_pingyi(HObject ho_Image, HObject ho_line_region_long, out HObject ho_line_region_duo,
        HTuple hv_kuan, HTuple hv_gao)
    {




        // Stack for temporary objects 
        HObject[] OTemp = new HObject[20];

        // Local iconic variables 

        HObject ho_Domain, ho_Connectedhengxian, ho_FirstLine = null;
        HObject ho_UpShiftedLine = null, ho_LastLine = null, ho_DownShiftedLine = null;

        // Local control variables 

        HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
        HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
        HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
        HTuple hv_Areas = new HTuple(), hv_Rows = new HTuple();
        HTuple hv_Columns = new HTuple(), hv_MinRow = new HTuple();
        HTuple hv_MinIndices = new HTuple(), hv_min_row_now = new HTuple();
        HTuple hv_Widths = new HTuple(), hv_IntWidths = new HTuple();
        HTuple hv_Sorted = new HTuple(), hv_Unique = new HTuple();
        HTuple hv_Occurrences = new HTuple(), hv_i = new HTuple();
        HTuple hv_Indices = new HTuple(), hv_MaxFreq = new HTuple();
        HTuple hv_MaxIndices = new HTuple(), hv_Modes = new HTuple();
        HTuple hv_MaxRow = new HTuple(), hv_max_row_now = new HTuple();
        // Initialize local and output iconic variables 
        HOperatorSet.GenEmptyObj(out ho_line_region_duo);
        HOperatorSet.GenEmptyObj(out ho_Domain);
        HOperatorSet.GenEmptyObj(out ho_Connectedhengxian);
        HOperatorSet.GenEmptyObj(out ho_FirstLine);
        HOperatorSet.GenEmptyObj(out ho_UpShiftedLine);
        HOperatorSet.GenEmptyObj(out ho_LastLine);
        HOperatorSet.GenEmptyObj(out ho_DownShiftedLine);

        //*****************************************

        hv_Width.Dispose(); hv_Height.Dispose();
        HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

        ho_Domain.Dispose();
        HOperatorSet.GetDomain(ho_Image, out ho_Domain);
        //获取区域的左上、右下坐标值
        hv_Row1.Dispose();
        HOperatorSet.RegionFeatures(ho_Domain, "row1", out hv_Row1);
        hv_Column1.Dispose();
        HOperatorSet.RegionFeatures(ho_Domain, "column1", out hv_Column1);
        hv_Row2.Dispose();
        HOperatorSet.RegionFeatures(ho_Domain, "row2", out hv_Row2);
        hv_Column2.Dispose();
        HOperatorSet.RegionFeatures(ho_Domain, "column2", out hv_Column2);

        ho_line_region_duo.Dispose();
        HOperatorSet.GenEmptyObj(out ho_line_region_duo);
        ho_Connectedhengxian.Dispose();
        HOperatorSet.Connection(ho_line_region_long, out ho_Connectedhengxian);
      

        {
            HObject ExpTmpOutVar_0;
            HOperatorSet.ConcatObj(ho_line_region_duo, ho_Connectedhengxian, out ExpTmpOutVar_0
                );
            ho_line_region_duo.Dispose();
            ho_line_region_duo = ExpTmpOutVar_0;
        }


        //获取每个竖线的中心
        hv_Areas.Dispose(); hv_Rows.Dispose(); hv_Columns.Dispose();
        HOperatorSet.AreaCenter(ho_Connectedhengxian, out hv_Areas, out hv_Rows, out hv_Columns);

        //找到最下边的横线（第一根）
        hv_MinRow.Dispose();
        HOperatorSet.TupleMin(hv_Rows, out hv_MinRow);
        hv_MinIndices.Dispose();
        HOperatorSet.TupleFind(hv_Rows, hv_MinRow, out hv_MinIndices);
        hv_min_row_now.Dispose();
        hv_min_row_now = new HTuple(hv_MinRow);
        while ((int)(new HTuple((((hv_min_row_now - hv_Row1) + (3 * hv_gao))).TupleGreater(
            0))) != 0)
        {
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                ho_FirstLine.Dispose();
                HOperatorSet.SelectObj(ho_line_region_duo, out ho_FirstLine, (hv_MinIndices.TupleSelect(
                    0)) + 1);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                ho_UpShiftedLine.Dispose();
                HOperatorSet.MoveRegion(ho_FirstLine, out ho_UpShiftedLine, -((hv_Rows.TupleSelect(
                    (hv_MinIndices.TupleSelect(0)) + 1)) - (hv_Rows.TupleSelect(hv_MinIndices.TupleSelect(
                    0)))), 0);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                {
                    HTuple
                      ExpTmpLocalVar_min_row_now = hv_min_row_now - ((hv_Rows.TupleSelect(
                        1)) - (hv_Rows.TupleSelect(0)));
                    hv_min_row_now.Dispose();
                    hv_min_row_now = ExpTmpLocalVar_min_row_now;
                }
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConcatObj(ho_line_region_duo, ho_UpShiftedLine, out ExpTmpOutVar_0
                    );
                ho_line_region_duo.Dispose();
                ho_line_region_duo = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.SortRegion(ho_line_region_duo, out ExpTmpOutVar_0, "first_point",
                    "true", "row");
                ho_line_region_duo.Dispose();
                ho_line_region_duo = ExpTmpOutVar_0;
            }
        }
        //********
        //1. 获取宽度
        hv_Widths.Dispose();
        HOperatorSet.RegionFeatures(ho_line_region_duo, "width", out hv_Widths);
        hv_IntWidths.Dispose();
        HOperatorSet.TupleInt(hv_Widths, out hv_IntWidths);

        //2. 找众数
        hv_Sorted.Dispose();
        HOperatorSet.TupleSort(hv_IntWidths, out hv_Sorted);
        hv_Unique.Dispose();
        HOperatorSet.TupleUniq(hv_Sorted, out hv_Unique);

        //2. 对数组进行排序 (必须要排序才能用 uniq)


        //3. 获取数组中的唯一值（去重）


        //4. 循环统计每个唯一值出现的次数
        hv_Occurrences.Dispose();
        hv_Occurrences = new HTuple();
        for (hv_i = 0; (int)hv_i <= (int)((new HTuple(hv_Unique.TupleLength())) - 1); hv_i = (int)hv_i + 1)
        {
            //寻找当前值在排序后数组中的所有索引
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                hv_Indices.Dispose();
                HOperatorSet.TupleFind(hv_Sorted, hv_Unique.TupleSelect(hv_i), out hv_Indices);
            }
            //索引数组的长度即为出现的频次
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                {
                    HTuple
                      ExpTmpLocalVar_Occurrences = hv_Occurrences.TupleConcat(
                        new HTuple(hv_Indices.TupleLength()));
                    hv_Occurrences.Dispose();
                    hv_Occurrences = ExpTmpLocalVar_Occurrences;
                }
            }
        }


        //1. 找到频次数组中的最大值 (即最高频次)
        hv_MaxFreq.Dispose();
        HOperatorSet.TupleMax(hv_Occurrences, out hv_MaxFreq);

        //2. 找到所有达到这个最高频次的索引位置
        //(防止有多个数值出现的次数并列第一)
        hv_MaxIndices.Dispose();
        HOperatorSet.TupleFind(hv_Occurrences, hv_MaxFreq, out hv_MaxIndices);

        //3. 根据索引从唯一值数组中提取出众数
        hv_Modes.Dispose();
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
            hv_Modes = hv_Unique.TupleSelect(
                hv_MaxIndices);
        }


        //********
        {
            HObject ExpTmpOutVar_0;
            HOperatorSet.SelectShape(ho_line_region_duo, out ExpTmpOutVar_0, "width", "and",
                hv_Modes, hv_Modes);
            ho_line_region_duo.Dispose();
            ho_line_region_duo = ExpTmpOutVar_0;
        }
        {
            HObject ExpTmpOutVar_0;
            HOperatorSet.SortRegion(ho_line_region_duo, out ExpTmpOutVar_0, "first_point",
                "true", "row");
            ho_line_region_duo.Dispose();
            ho_line_region_duo = ExpTmpOutVar_0;
        }

        //stop ()
        hv_Areas.Dispose(); hv_Rows.Dispose(); hv_Columns.Dispose();
        HOperatorSet.AreaCenter(ho_line_region_duo, out hv_Areas, out hv_Rows, out hv_Columns);

        //找到最右边的竖线（最后一根）
        hv_MaxRow.Dispose();
        HOperatorSet.TupleMax(hv_Rows, out hv_MaxRow);
        hv_MaxIndices.Dispose();
        HOperatorSet.TupleFind(hv_Rows, hv_MaxRow, out hv_MaxIndices);
        hv_max_row_now.Dispose();
        hv_max_row_now = new HTuple(hv_MaxRow);
        hv_i.Dispose();
        hv_i = 1;
        while ((int)(new HTuple((((hv_Row2 - hv_max_row_now) + (3 * hv_gao))).TupleGreater(
            0))) != 0)
        {
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                ho_LastLine.Dispose();
                HOperatorSet.SelectObj(ho_line_region_duo, out ho_LastLine, (hv_MaxIndices.TupleSelect(
                    0)) + hv_i);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                ho_DownShiftedLine.Dispose();
                HOperatorSet.MoveRegion(ho_LastLine, out ho_DownShiftedLine, (hv_Rows.TupleSelect(
                    hv_MaxIndices.TupleSelect(0))) - (hv_Rows.TupleSelect((hv_MaxIndices.TupleSelect(
                    0)) - 1)), 0);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                {
                    HTuple
                      ExpTmpLocalVar_max_row_now = hv_max_row_now + ((hv_Rows.TupleSelect(
                        hv_MaxIndices.TupleSelect(0))) - (hv_Rows.TupleSelect((hv_MaxIndices.TupleSelect(
                        0)) - 1)));
                    hv_max_row_now.Dispose();
                    hv_max_row_now = ExpTmpLocalVar_max_row_now;
                }
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConcatObj(ho_line_region_duo, ho_DownShiftedLine, out ExpTmpOutVar_0
                    );
                ho_line_region_duo.Dispose();
                ho_line_region_duo = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.SortRegion(ho_line_region_duo, out ExpTmpOutVar_0, "first_point",
                    "true", "row");
                ho_line_region_duo.Dispose();
                ho_line_region_duo = ExpTmpOutVar_0;
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                {
                    HTuple
                      ExpTmpLocalVar_i = hv_i + 1;
                    hv_i.Dispose();
                    hv_i = ExpTmpLocalVar_i;
                }
            }

        }
        hv_i.Dispose();
        hv_i = 1;

        //stop ()
        ho_Domain.Dispose();
        ho_Connectedhengxian.Dispose();
        ho_FirstLine.Dispose();
        ho_UpShiftedLine.Dispose();
        ho_LastLine.Dispose();
        ho_DownShiftedLine.Dispose();

        hv_Width.Dispose();
        hv_Height.Dispose();
        hv_Row1.Dispose();
        hv_Column1.Dispose();
        hv_Row2.Dispose();
        hv_Column2.Dispose();
        hv_Areas.Dispose();
        hv_Rows.Dispose();
        hv_Columns.Dispose();
        hv_MinRow.Dispose();
        hv_MinIndices.Dispose();
        hv_min_row_now.Dispose();
        hv_Widths.Dispose();
        hv_IntWidths.Dispose();
        hv_Sorted.Dispose();
        hv_Unique.Dispose();
        hv_Occurrences.Dispose();
        hv_i.Dispose();
        hv_Indices.Dispose();
        hv_MaxFreq.Dispose();
        hv_MaxIndices.Dispose();
        hv_Modes.Dispose();
        hv_MaxRow.Dispose();
        hv_max_row_now.Dispose();

        return;
    }

    //public void hengxian_pingyi(HObject ho_Image, HObject ho_line_region_long, out HObject ho_line_region_duo, HTuple hv_kuan, HTuple hv_gao)
    //{
    //    HObject ho_Domain = null, ho_ConnectedHengxian = null, ho_FirstLine = null, ho_LastLine = null, ho_ShiftedLine = null;
    //    HTuple hv_Width = new HTuple(), hv_Height = new HTuple(), hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
    //    HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple(), hv_Areas = new HTuple(), hv_Rows = new HTuple();
    //    HTuple hv_Cols = new HTuple(), hv_min_row_now = new HTuple(), hv_max_row_now = new HTuple(), hv_Num = new HTuple();

    //    HOperatorSet.GenEmptyObj(out ho_line_region_duo); HOperatorSet.GenEmptyObj(out ho_Domain);
    //    HOperatorSet.GenEmptyObj(out ho_ConnectedHengxian); HOperatorSet.GenEmptyObj(out ho_FirstLine);
    //    HOperatorSet.GenEmptyObj(out ho_LastLine); HOperatorSet.GenEmptyObj(out ho_ShiftedLine);

    //    try
    //    {
    //        HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
    //        HOperatorSet.GetDomain(ho_Image, out ho_Domain);
    //        HOperatorSet.RegionFeatures(ho_Domain, "row1", out hv_Row1);
    //        HOperatorSet.RegionFeatures(ho_Domain, "row2", out hv_Row2);

    //        HOperatorSet.Connection(ho_line_region_long, out ho_ConnectedHengxian);
    //        HOperatorSet.SortRegion(ho_ConnectedHengxian, out ho_line_region_duo, "first_point", "true", "row");

    //        HOperatorSet.AreaCenter(ho_line_region_duo, out hv_Areas, out hv_Rows, out hv_Cols);
    //        HOperatorSet.CountObj(ho_line_region_duo, out hv_Num);

    //        HTuple hv_Step = new HTuple(hv_gao);
    //        if (hv_Num.I >= 2)
    //        {
    //            HTuple dist = hv_Rows.TupleSelect(hv_Num.I / 2) - hv_Rows.TupleSelect((hv_Num.I / 2) - 1);
    //            if (dist.D > 20) hv_Step = dist;
    //        }
    //        if (hv_Step.D < 20) hv_Step = 150;

    //        HOperatorSet.SelectObj(ho_line_region_duo, out ho_FirstLine, 1);
    //        hv_min_row_now = hv_Rows.TupleSelect(0);

    //        while ((int)(new HTuple(((hv_min_row_now - hv_Row1) + (3 * hv_Step)).TupleGreater(0))) != 0)
    //        {
    //            ho_ShiftedLine.Dispose();
    //            HOperatorSet.MoveRegion(ho_FirstLine, out ho_ShiftedLine, -hv_Step, 0); // 彻底弃用-hv_gao
    //            HObject tempConcat; HOperatorSet.ConcatObj(ho_ShiftedLine, ho_line_region_duo, out tempConcat);
    //            ho_line_region_duo.Dispose(); ho_line_region_duo = tempConcat;
    //            ho_FirstLine.Dispose(); ho_FirstLine = new HObject(ho_ShiftedLine);
    //            hv_min_row_now = hv_min_row_now - hv_Step;
    //        }

    //        HObject tempSorted;
    //        HOperatorSet.SortRegion(ho_line_region_duo, out tempSorted, "first_point", "true", "row");
    //        ho_line_region_duo.Dispose(); ho_line_region_duo = tempSorted;

    //        HOperatorSet.CountObj(ho_line_region_duo, out hv_Num);
    //        HOperatorSet.SelectObj(ho_line_region_duo, out ho_LastLine, hv_Num);
    //        HOperatorSet.AreaCenter(ho_LastLine, out hv_Areas, out hv_max_row_now, out hv_Cols);

    //        while ((int)(new HTuple(((hv_Row2 - hv_max_row_now) + (3 * hv_Step)).TupleGreater(0))) != 0)
    //        {
    //            ho_ShiftedLine.Dispose();
    //            HOperatorSet.MoveRegion(ho_LastLine, out ho_ShiftedLine, hv_Step, 0);
    //            HObject tempConcat; HOperatorSet.ConcatObj(ho_line_region_duo, ho_ShiftedLine, out tempConcat);
    //            ho_line_region_duo.Dispose(); ho_line_region_duo = tempConcat;
    //            ho_LastLine.Dispose(); ho_LastLine = new HObject(ho_ShiftedLine);
    //            hv_max_row_now = hv_max_row_now + hv_Step;
    //        }
    //    }
    //    finally
    //    {
    //        if (ho_Domain != null) ho_Domain.Dispose();
    //        if (ho_ConnectedHengxian != null) ho_ConnectedHengxian.Dispose();
    //        if (ho_FirstLine != null) ho_FirstLine.Dispose();
    //        if (ho_LastLine != null) ho_LastLine.Dispose();
    //        if (ho_ShiftedLine != null) ho_ShiftedLine.Dispose();
    //    }
    //}
    public void Image_rectify (HObject ho_ImageOriginal, out HObject ho_ImageRectified)
  {



    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_Map, ho_RegionBright, ho_RegionFillUp;
    HObject ho_RegionOpening, ho_ConnectedRegions, ho_ROI_Calib;
    HObject ho_Image_CalibROI, ho_ImageRectified_CalibROI, ho_EdgesOrig;
    HObject ho_ContoursSplitOrig, ho_SelectedContoursOrig, ho_UnionContoursOrig;
    HObject ho_LongestContourOrig=null, ho_EdgesRect, ho_ContoursSplitRect;
    HObject ho_SelectedContoursRect, ho_UnionContoursRect, ho_LongestContourRect=null;

    // Local control variables 

    HTuple hv_CameraParameters = new HTuple();
    HTuple hv_CameraParameters_Rectified = new HTuple(), hv_Width = new HTuple();
    HTuple hv_Height = new HTuple(), hv_NumUnionOrig = new HTuple();
    HTuple hv_LengthsOrig = new HTuple(), hv_MaxLengthOrig = new HTuple();
    HTuple hv_IndicesOrig = new HTuple(), hv_RowBegin = new HTuple();
    HTuple hv_ColBegin = new HTuple(), hv_RowEnd = new HTuple();
    HTuple hv_ColEnd = new HTuple(), hv_Nr = new HTuple();
    HTuple hv_Nc = new HTuple(), hv_Dist = new HTuple(), hv_RowsOrig = new HTuple();
    HTuple hv_ColsOrig = new HTuple(), hv_DistancesOrig = new HTuple();
    HTuple hv_maxDistOrig = new HTuple(), hv_meanDistOrig = new HTuple();
    HTuple hv_NumUnionRect = new HTuple(), hv_LengthsRect = new HTuple();
    HTuple hv_MaxLengthRect = new HTuple(), hv_IndicesRect = new HTuple();
    HTuple hv_RowBeginR = new HTuple(), hv_ColBeginR = new HTuple();
    HTuple hv_RowEndR = new HTuple(), hv_ColEndR = new HTuple();
    HTuple hv_NrR = new HTuple(), hv_NcR = new HTuple(), hv_DistR = new HTuple();
    HTuple hv_RowsRect = new HTuple(), hv_ColsRect = new HTuple();
    HTuple hv_DistancesRect = new HTuple(), hv_maxDistRectified = new HTuple();
    HTuple hv_meanDistRect = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_ImageRectified);
    HOperatorSet.GenEmptyObj(out ho_Map);
    HOperatorSet.GenEmptyObj(out ho_RegionBright);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_ROI_Calib);
    HOperatorSet.GenEmptyObj(out ho_Image_CalibROI);
    HOperatorSet.GenEmptyObj(out ho_ImageRectified_CalibROI);
    HOperatorSet.GenEmptyObj(out ho_EdgesOrig);
    HOperatorSet.GenEmptyObj(out ho_ContoursSplitOrig);
    HOperatorSet.GenEmptyObj(out ho_SelectedContoursOrig);
    HOperatorSet.GenEmptyObj(out ho_UnionContoursOrig);
    HOperatorSet.GenEmptyObj(out ho_LongestContourOrig);
    HOperatorSet.GenEmptyObj(out ho_EdgesRect);
    HOperatorSet.GenEmptyObj(out ho_ContoursSplitRect);
    HOperatorSet.GenEmptyObj(out ho_SelectedContoursRect);
    HOperatorSet.GenEmptyObj(out ho_UnionContoursRect);
    HOperatorSet.GenEmptyObj(out ho_LongestContourRect);


    //-------------------------- 初始化：生成畸变校正映射表（仅需1次） --------------------------
    //相机内参（与原始标定保持完全一致）
    hv_CameraParameters.Dispose();
    hv_CameraParameters = new HTuple();
    hv_CameraParameters[0] = "area_scan_division";
    hv_CameraParameters[1] = 0.05815476;
    hv_CameraParameters[2] = -2070.7502;
    hv_CameraParameters[3] = 1.8490227e-6;
    hv_CameraParameters[4] = 1.85e-6;
    hv_CameraParameters[5] = 1952.4394;
    hv_CameraParameters[6] = 1502.0757;
    hv_CameraParameters[7] = 4024;
    hv_CameraParameters[8] = 3036;
    //生成无畸变理想内参（Kappa 置 0）
    hv_CameraParameters_Rectified.Dispose();
    HOperatorSet.ChangeRadialDistortionCamPar("adaptive", hv_CameraParameters, 0, 
        out hv_CameraParameters_Rectified);

    //预生成畸变校正映射表（双线性插值，边缘平滑）
    ho_Map.Dispose();
    HOperatorSet.GenRadialDistortionMap(out ho_Map, hv_CameraParameters, hv_CameraParameters_Rectified, 
        "bilinear");

    //-------------------------- 在线检测循环（此处只处理一帧，可改为 while 循环） --------------------------

    hv_Width.Dispose();hv_Height.Dispose();
    HOperatorSet.GetImageSize(ho_ImageOriginal, out hv_Width, out hv_Height);

    //显示原图
    //dev_open_window_fit_image (ImageOriginal, 0, 0, -1, -1, WindowHandle)
    if (HDevWindowStack.IsOpen())
    {
      //dev_display (ImageOriginal)
    }

    //畸变校正（仅此一步，执行查表映射，极快）
    ho_ImageRectified.Dispose();
    HOperatorSet.MapImage(ho_ImageOriginal, ho_Map, out ho_ImageRectified);

    //-------------------------- 提取标定板 ROI（与原代码逻辑一致） --------------------------
    ho_RegionBright.Dispose();
    HOperatorSet.Threshold(ho_ImageOriginal, out ho_RegionBright, 100, 255);
    ho_RegionFillUp.Dispose();
    HOperatorSet.FillUp(ho_RegionBright, out ho_RegionFillUp);
    ho_RegionOpening.Dispose();
    HOperatorSet.OpeningCircle(ho_RegionFillUp, out ho_RegionOpening, 3.5);
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions);
    ho_ROI_Calib.Dispose();
    HOperatorSet.SelectShapeStd(ho_ConnectedRegions, out ho_ROI_Calib, "max_area", 
        70);
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.ShapeTrans(ho_ROI_Calib, out ExpTmpOutVar_0, "rectangle1");
    ho_ROI_Calib.Dispose();
    ho_ROI_Calib = ExpTmpOutVar_0;
    }

    //分别抠取 ROI 区域下的原图和校正图
    ho_Image_CalibROI.Dispose();
    HOperatorSet.ReduceDomain(ho_ImageOriginal, ho_ROI_Calib, out ho_Image_CalibROI
        );
    ho_ImageRectified_CalibROI.Dispose();
    HOperatorSet.ReduceDomain(ho_ImageRectified, ho_ROI_Calib, out ho_ImageRectified_CalibROI
        );

    //-------------------------- 原始图像畸变评估 --------------------------
    ho_EdgesOrig.Dispose();
    HOperatorSet.EdgesSubPix(ho_Image_CalibROI, out ho_EdgesOrig, "canny", 1.5, 15, 
        40);
    ho_ContoursSplitOrig.Dispose();
    HOperatorSet.SegmentContoursXld(ho_EdgesOrig, out ho_ContoursSplitOrig, "lines", 
        5, 4, 2);
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_SelectedContoursOrig.Dispose();
    HOperatorSet.SelectContoursXld(ho_ContoursSplitOrig, out ho_SelectedContoursOrig, 
        "contour_length", hv_Width/8, 99999, 0, 0);
    }
    ho_UnionContoursOrig.Dispose();
    HOperatorSet.UnionCollinearContoursXld(ho_SelectedContoursOrig, out ho_UnionContoursOrig, 
        30, 10, 5, 0.15, "attr_keep");
    hv_NumUnionOrig.Dispose();
    HOperatorSet.CountObj(ho_UnionContoursOrig, out hv_NumUnionOrig);

    if ((int)(new HTuple(hv_NumUnionOrig.TupleGreater(0))) != 0)
    {
      hv_LengthsOrig.Dispose();
      HOperatorSet.LengthXld(ho_UnionContoursOrig, out hv_LengthsOrig);
      hv_MaxLengthOrig.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_MaxLengthOrig = hv_LengthsOrig.TupleMax()
          ;
      }
      hv_IndicesOrig.Dispose();
      HOperatorSet.TupleFind(hv_LengthsOrig, hv_MaxLengthOrig, out hv_IndicesOrig);
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_LongestContourOrig.Dispose();
      HOperatorSet.SelectObj(ho_UnionContoursOrig, out ho_LongestContourOrig, (hv_IndicesOrig.TupleSelect(
          0))+1);
      }

      hv_RowBegin.Dispose();hv_ColBegin.Dispose();hv_RowEnd.Dispose();hv_ColEnd.Dispose();hv_Nr.Dispose();hv_Nc.Dispose();hv_Dist.Dispose();
      HOperatorSet.FitLineContourXld(ho_LongestContourOrig, "tukey", -1, 0, 5, 2, 
          out hv_RowBegin, out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr, 
          out hv_Nc, out hv_Dist);
      hv_RowsOrig.Dispose();hv_ColsOrig.Dispose();
      HOperatorSet.GetContourXld(ho_LongestContourOrig, out hv_RowsOrig, out hv_ColsOrig);
      hv_DistancesOrig.Dispose();
      HOperatorSet.DistancePl(hv_RowsOrig, hv_ColsOrig, hv_RowBegin, hv_ColBegin, 
          hv_RowEnd, hv_ColEnd, out hv_DistancesOrig);

      hv_maxDistOrig.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_maxDistOrig = ((hv_DistancesOrig.TupleAbs()
          )).TupleMax();
      }
      hv_meanDistOrig.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_meanDistOrig = ((hv_DistancesOrig.TupleAbs()
          )).TupleMean();
      }
    }
    else
    {
      hv_maxDistOrig.Dispose();
      hv_maxDistOrig = -1;
      hv_meanDistOrig.Dispose();
      hv_meanDistOrig = -1;
    }

    //-------------------------- 校正后图像畸变评估 --------------------------
    ho_EdgesRect.Dispose();
    HOperatorSet.EdgesSubPix(ho_ImageRectified_CalibROI, out ho_EdgesRect, "canny", 
        1.5, 15, 40);
    ho_ContoursSplitRect.Dispose();
    HOperatorSet.SegmentContoursXld(ho_EdgesRect, out ho_ContoursSplitRect, "lines", 
        5, 4, 2);
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_SelectedContoursRect.Dispose();
    HOperatorSet.SelectContoursXld(ho_ContoursSplitRect, out ho_SelectedContoursRect, 
        "contour_length", hv_Width/8, 99999, 0, 0);
    }
    ho_UnionContoursRect.Dispose();
    HOperatorSet.UnionCollinearContoursXld(ho_SelectedContoursRect, out ho_UnionContoursRect, 
        30, 10, 5, 0.15, "attr_keep");
    hv_NumUnionRect.Dispose();
    HOperatorSet.CountObj(ho_UnionContoursRect, out hv_NumUnionRect);

    if ((int)(new HTuple(hv_NumUnionRect.TupleGreater(0))) != 0)
    {
      hv_LengthsRect.Dispose();
      HOperatorSet.LengthXld(ho_UnionContoursRect, out hv_LengthsRect);
      hv_MaxLengthRect.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_MaxLengthRect = hv_LengthsRect.TupleMax()
          ;
      }
      hv_IndicesRect.Dispose();
      HOperatorSet.TupleFind(hv_LengthsRect, hv_MaxLengthRect, out hv_IndicesRect);
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_LongestContourRect.Dispose();
      HOperatorSet.SelectObj(ho_UnionContoursRect, out ho_LongestContourRect, (hv_IndicesRect.TupleSelect(
          0))+1);
      }

      hv_RowBeginR.Dispose();hv_ColBeginR.Dispose();hv_RowEndR.Dispose();hv_ColEndR.Dispose();hv_NrR.Dispose();hv_NcR.Dispose();hv_DistR.Dispose();
      HOperatorSet.FitLineContourXld(ho_LongestContourRect, "tukey", -1, 0, 5, 2, 
          out hv_RowBeginR, out hv_ColBeginR, out hv_RowEndR, out hv_ColEndR, out hv_NrR, 
          out hv_NcR, out hv_DistR);
      hv_RowsRect.Dispose();hv_ColsRect.Dispose();
      HOperatorSet.GetContourXld(ho_LongestContourRect, out hv_RowsRect, out hv_ColsRect);
      hv_DistancesRect.Dispose();
      HOperatorSet.DistancePl(hv_RowsRect, hv_ColsRect, hv_RowBeginR, hv_ColBeginR, 
          hv_RowEndR, hv_ColEndR, out hv_DistancesRect);

      hv_maxDistRectified.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_maxDistRectified = ((hv_DistancesRect.TupleAbs()
          )).TupleMax();
      }
      hv_meanDistRect.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_meanDistRect = ((hv_DistancesRect.TupleAbs()
          )).TupleMean();
      }
    }
    else
    {
      hv_maxDistRectified.Dispose();
      hv_maxDistRectified = -1;
      hv_meanDistRect.Dispose();
      hv_meanDistRect = -1;
    }

    // stop(...); only in hdevelop




    ho_Map.Dispose();
    ho_RegionBright.Dispose();
    ho_RegionFillUp.Dispose();
    ho_RegionOpening.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_ROI_Calib.Dispose();
    ho_Image_CalibROI.Dispose();
    ho_ImageRectified_CalibROI.Dispose();
    ho_EdgesOrig.Dispose();
    ho_ContoursSplitOrig.Dispose();
    ho_SelectedContoursOrig.Dispose();
    ho_UnionContoursOrig.Dispose();
    ho_LongestContourOrig.Dispose();
    ho_EdgesRect.Dispose();
    ho_ContoursSplitRect.Dispose();
    ho_SelectedContoursRect.Dispose();
    ho_UnionContoursRect.Dispose();
    ho_LongestContourRect.Dispose();

    hv_CameraParameters.Dispose();
    hv_CameraParameters_Rectified.Dispose();
    hv_Width.Dispose();
    hv_Height.Dispose();
    hv_NumUnionOrig.Dispose();
    hv_LengthsOrig.Dispose();
    hv_MaxLengthOrig.Dispose();
    hv_IndicesOrig.Dispose();
    hv_RowBegin.Dispose();
    hv_ColBegin.Dispose();
    hv_RowEnd.Dispose();
    hv_ColEnd.Dispose();
    hv_Nr.Dispose();
    hv_Nc.Dispose();
    hv_Dist.Dispose();
    hv_RowsOrig.Dispose();
    hv_ColsOrig.Dispose();
    hv_DistancesOrig.Dispose();
    hv_maxDistOrig.Dispose();
    hv_meanDistOrig.Dispose();
    hv_NumUnionRect.Dispose();
    hv_LengthsRect.Dispose();
    hv_MaxLengthRect.Dispose();
    hv_IndicesRect.Dispose();
    hv_RowBeginR.Dispose();
    hv_ColBeginR.Dispose();
    hv_RowEndR.Dispose();
    hv_ColEndR.Dispose();
    hv_NrR.Dispose();
    hv_NcR.Dispose();
    hv_DistR.Dispose();
    hv_RowsRect.Dispose();
    hv_ColsRect.Dispose();
    hv_DistancesRect.Dispose();
    hv_maxDistRectified.Dispose();
    hv_meanDistRect.Dispose();

    return;
  }

  public void line_clean (HObject ho_Wafer_image2, HObject ho_hengxian_region, out HObject ho_hengxian_region_short, 
      HTuple hv_gao, HTuple hv_kuan)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_ConnectedRegions4, ho_AllExtendedLines;
    HObject ho_Creat_Lines, ho_ObjectSelected=null, ho_Region1=null;

    // Local control variables 

    HTuple hv_hengxian_num = new HTuple(), hv_Index = new HTuple();
    HTuple hv_Rows = new HTuple(), hv_Columns = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_hengxian_region_short);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions4);
    HOperatorSet.GenEmptyObj(out ho_AllExtendedLines);
    HOperatorSet.GenEmptyObj(out ho_Creat_Lines);
    HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
    HOperatorSet.GenEmptyObj(out ho_Region1);

    ho_ConnectedRegions4.Dispose();
    HOperatorSet.Connection(ho_hengxian_region, out ho_ConnectedRegions4);
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.SelectShape(ho_ConnectedRegions4, out ExpTmpOutVar_0, "area", "and", 
        8, 99999999);
    ho_ConnectedRegions4.Dispose();
    ho_ConnectedRegions4 = ExpTmpOutVar_0;
    }
    hv_hengxian_num.Dispose();
    HOperatorSet.CountObj(ho_ConnectedRegions4, out hv_hengxian_num);
    ho_hengxian_region_short.Dispose();
    HOperatorSet.GenEmptyObj(out ho_hengxian_region_short);
    ho_AllExtendedLines.Dispose();
    HOperatorSet.GenEmptyObj(out ho_AllExtendedLines);
    ho_Creat_Lines.Dispose();
    HOperatorSet.GenEmptyObj(out ho_Creat_Lines);
    HTuple end_val7 = hv_hengxian_num;
    HTuple step_val7 = 1;
    for (hv_Index=1; hv_Index.Continue(end_val7, step_val7); hv_Index = hv_Index.TupleAdd(step_val7))
    {
      ho_ObjectSelected.Dispose();
      HOperatorSet.SelectObj(ho_ConnectedRegions4, out ho_ObjectSelected, hv_Index);
      hv_Rows.Dispose();hv_Columns.Dispose();
      HOperatorSet.GetRegionPoints(ho_ObjectSelected, out hv_Rows, out hv_Columns);
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_Rows = hv_Rows.TupleSelectRange(
          hv_kuan,(new HTuple(hv_Rows.TupleLength()))-hv_kuan);
      hv_Rows.Dispose();
      hv_Rows = ExpTmpLocalVar_Rows;
      }
      }
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_Columns = hv_Columns.TupleSelectRange(
          hv_kuan,(new HTuple(hv_Columns.TupleLength()))-hv_kuan);
      hv_Columns.Dispose();
      hv_Columns = ExpTmpLocalVar_Columns;
      }
      }
      ho_Region1.Dispose();
      HOperatorSet.GenRegionPolygon(out ho_Region1, hv_Rows, hv_Columns);
      {
      HObject ExpTmpOutVar_0;
      HOperatorSet.ConcatObj(ho_hengxian_region_short, ho_Region1, out ExpTmpOutVar_0
          );
      ho_hengxian_region_short.Dispose();
      ho_hengxian_region_short = ExpTmpOutVar_0;
      }
    }












    ho_ConnectedRegions4.Dispose();
    ho_AllExtendedLines.Dispose();
    ho_Creat_Lines.Dispose();
    ho_ObjectSelected.Dispose();
    ho_Region1.Dispose();

    hv_hengxian_num.Dispose();
    hv_Index.Dispose();
    hv_Rows.Dispose();
    hv_Columns.Dispose();

    return;
  }

  public void line_enable_long (HObject ho_line_region, out HObject ho_line_region_long, 
      HTuple hv_kuan, HTuple hv_gao)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_ConnectedRegions, ho_LargestRegion;
    HObject ho_Region1, ho_Region2, ho_RegionUnion, ho_RegionUnion_most;
    HObject ho_RegionUnion1, ho_ObjectSelected=null;

    // Local control variables 

    HTuple hv_width = new HTuple(), hv_Indices = new HTuple();
    HTuple hv_Num = new HTuple(), hv_Rows = new HTuple(), hv_Columns = new HTuple();
    HTuple hv_Min = new HTuple(), hv_Min_index = new HTuple();
    HTuple hv_Max = new HTuple(), hv_Max_index = new HTuple();
    HTuple hv_Row1 = new HTuple(), hv_Col1 = new HTuple();
    HTuple hv_Row2 = new HTuple(), hv_Col2 = new HTuple();
    HTuple hv_Rows1 = new HTuple(), hv_Columns1 = new HTuple();
    HTuple hv_most_Min_col = new HTuple(), hv_most_Max_col = new HTuple();
    HTuple hv_Number = new HTuple(), hv_index = new HTuple();
    HTuple hv_Row_i = new HTuple(), hv_Column_i = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_line_region_long);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_LargestRegion);
    HOperatorSet.GenEmptyObj(out ho_Region1);
    HOperatorSet.GenEmptyObj(out ho_Region2);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion_most);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
    ho_line_region_long.Dispose();
    HOperatorSet.GenEmptyObj(out ho_line_region_long);
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_line_region, out ho_ConnectedRegions);
    hv_width.Dispose();
    HOperatorSet.RegionFeatures(ho_ConnectedRegions, "height", out hv_width);
    hv_Indices.Dispose();
    HOperatorSet.TupleSortIndex(hv_width, out hv_Indices);
    hv_Num.Dispose();
    HOperatorSet.TupleLength(hv_Indices, out hv_Num);
    //3. 通过索引选中最大面积的区域
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_LargestRegion.Dispose();
    HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_LargestRegion, (hv_Indices.TupleSelect(
        hv_Num-1))+1);
    }

    hv_Rows.Dispose();hv_Columns.Dispose();
    HOperatorSet.GetRegionPoints(ho_LargestRegion, out hv_Rows, out hv_Columns);
    hv_Min.Dispose();
    HOperatorSet.TupleMin(hv_Columns, out hv_Min);
    hv_Min_index.Dispose();
    HOperatorSet.TupleFind(hv_Columns, hv_Min, out hv_Min_index);

    hv_Max.Dispose();
    HOperatorSet.TupleMax(hv_Columns, out hv_Max);
    hv_Max_index.Dispose();
    HOperatorSet.TupleFind(hv_Columns, hv_Max, out hv_Max_index);

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    {
    HTuple 
      ExpTmpLocalVar_Min_index = hv_Min_index.TupleSelect(
        0);
    hv_Min_index.Dispose();
    hv_Min_index = ExpTmpLocalVar_Min_index;
    }
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    {
    HTuple 
      ExpTmpLocalVar_Max_index = hv_Max_index.TupleSelect(
        0);
    hv_Max_index.Dispose();
    hv_Max_index = ExpTmpLocalVar_Max_index;
    }
    }
    hv_Row1.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Row1 = hv_Rows.TupleSelect(
        hv_Min_index);
    }
    hv_Col1.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Col1 = (hv_Columns.TupleSelect(
        hv_Min_index))-(5*hv_kuan);
    }
    hv_Row2.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Row2 = hv_Rows.TupleSelect(
        hv_Max_index);
    }
    hv_Col2.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Col2 = (hv_Columns.TupleSelect(
        hv_Max_index))+(5*hv_kuan);
    }

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Region1.Dispose();
    HOperatorSet.GenRegionPolygon(out ho_Region1, hv_Row1.TupleConcat(hv_Rows.TupleSelect(
        hv_Min_index)), hv_Col1.TupleConcat(hv_Columns.TupleSelect(hv_Min_index)));
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Region2.Dispose();
    HOperatorSet.GenRegionPolygon(out ho_Region2, ((hv_Rows.TupleSelect(hv_Max_index))).TupleConcat(
        hv_Row2), ((hv_Columns.TupleSelect(hv_Max_index))).TupleConcat(hv_Col2));
    }

    ho_RegionUnion.Dispose();
    HOperatorSet.Union2(ho_Region1, ho_Region2, out ho_RegionUnion);
    ho_RegionUnion_most.Dispose();
    HOperatorSet.Union2(ho_RegionUnion, ho_LargestRegion, out ho_RegionUnion_most
        );

    hv_Rows1.Dispose();hv_Columns1.Dispose();
    HOperatorSet.GetRegionPoints(ho_RegionUnion_most, out hv_Rows1, out hv_Columns1);
    hv_most_Min_col.Dispose();
    HOperatorSet.TupleMin(hv_Columns1, out hv_most_Min_col);
    hv_Min_index.Dispose();
    HOperatorSet.TupleFind(hv_Columns1, hv_most_Min_col, out hv_Min_index);

    hv_most_Max_col.Dispose();
    HOperatorSet.TupleMax(hv_Columns1, out hv_most_Max_col);
    hv_Max_index.Dispose();
    HOperatorSet.TupleFind(hv_Columns1, hv_most_Max_col, out hv_Max_index);

    hv_Number.Dispose();
    HOperatorSet.CountObj(ho_ConnectedRegions, out hv_Number);
    ho_RegionUnion1.Dispose();
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HTuple end_val37 = hv_Number;
    HTuple step_val37 = 1;
    for (hv_index=1; hv_index.Continue(end_val37, step_val37); hv_index = hv_index.TupleAdd(step_val37))
    {
      ho_ObjectSelected.Dispose();
      HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_ObjectSelected, hv_index);
      hv_Row_i.Dispose();hv_Column_i.Dispose();
      HOperatorSet.GetRegionPoints(ho_ObjectSelected, out hv_Row_i, out hv_Column_i);

      hv_Min.Dispose();
      HOperatorSet.TupleMin(hv_Column_i, out hv_Min);
      hv_Min_index.Dispose();
      HOperatorSet.TupleFind(hv_Column_i, hv_Min, out hv_Min_index);

      hv_Max.Dispose();
      HOperatorSet.TupleMax(hv_Column_i, out hv_Max);
      hv_Max_index.Dispose();
      HOperatorSet.TupleFind(hv_Column_i, hv_Max, out hv_Max_index);


      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_Min_index = hv_Min_index.TupleSelect(
          0);
      hv_Min_index.Dispose();
      hv_Min_index = ExpTmpLocalVar_Min_index;
      }
      }
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_Max_index = hv_Max_index.TupleSelect(
          0);
      hv_Max_index.Dispose();
      hv_Max_index = ExpTmpLocalVar_Max_index;
      }
      }
      hv_Row1.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_Row1 = hv_Row_i.TupleSelect(
          hv_Min_index);
      }
      hv_Col1.Dispose();
      hv_Col1 = new HTuple(hv_most_Min_col);
      hv_Row2.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_Row2 = hv_Row_i.TupleSelect(
          hv_Max_index);
      }
      hv_Col2.Dispose();
      hv_Col2 = new HTuple(hv_most_Max_col);

      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_Region1.Dispose();
      HOperatorSet.GenRegionPolygon(out ho_Region1, hv_Row1.TupleConcat(hv_Row1+1), 
          hv_Col1.TupleConcat(hv_Column_i.TupleSelect(hv_Min_index)));
      }
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_Region2.Dispose();
      HOperatorSet.GenRegionPolygon(out ho_Region2, ((hv_Row2-1)).TupleConcat(hv_Row2), 
          ((hv_Column_i.TupleSelect(hv_Max_index))).TupleConcat(hv_Col2));
      }

      ho_RegionUnion.Dispose();
      HOperatorSet.Union2(ho_Region1, ho_Region2, out ho_RegionUnion);
      ho_RegionUnion1.Dispose();
      HOperatorSet.Union2(ho_RegionUnion, ho_ObjectSelected, out ho_RegionUnion1);
      {
      HObject ExpTmpOutVar_0;
      HOperatorSet.ConcatObj(ho_line_region_long, ho_RegionUnion1, out ExpTmpOutVar_0
          );
      ho_line_region_long.Dispose();
      ho_line_region_long = ExpTmpOutVar_0;
      }


    }











    // stop(...); only in hdevelop
    ho_ConnectedRegions.Dispose();
    ho_LargestRegion.Dispose();
    ho_Region1.Dispose();
    ho_Region2.Dispose();
    ho_RegionUnion.Dispose();
    ho_RegionUnion_most.Dispose();
    ho_RegionUnion1.Dispose();
    ho_ObjectSelected.Dispose();

    hv_width.Dispose();
    hv_Indices.Dispose();
    hv_Num.Dispose();
    hv_Rows.Dispose();
    hv_Columns.Dispose();
    hv_Min.Dispose();
    hv_Min_index.Dispose();
    hv_Max.Dispose();
    hv_Max_index.Dispose();
    hv_Row1.Dispose();
    hv_Col1.Dispose();
    hv_Row2.Dispose();
    hv_Col2.Dispose();
    hv_Rows1.Dispose();
    hv_Columns1.Dispose();
    hv_most_Min_col.Dispose();
    hv_most_Max_col.Dispose();
    hv_Number.Dispose();
    hv_index.Dispose();
    hv_Row_i.Dispose();
    hv_Column_i.Dispose();

    return;
  }

  public void line_enable_long_heng (HObject ho_line_region, out HObject ho_line_region_long, 
      HTuple hv_kuan, HTuple hv_gao)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_ConnectedRegions, ho_LargestRegion;
    HObject ho_Region1, ho_Region2, ho_RegionUnion, ho_RegionUnion_most;
    HObject ho_RegionUnion1, ho_ObjectSelected=null;

    // Local control variables 

    HTuple hv_width = new HTuple(), hv_Indices = new HTuple();
    HTuple hv_Num = new HTuple(), hv_Rows = new HTuple(), hv_Columns = new HTuple();
    HTuple hv_Min = new HTuple(), hv_Min_index = new HTuple();
    HTuple hv_Max = new HTuple(), hv_Max_index = new HTuple();
    HTuple hv_Row1 = new HTuple(), hv_Col1 = new HTuple();
    HTuple hv_Row2 = new HTuple(), hv_Col2 = new HTuple();
    HTuple hv_Rows1 = new HTuple(), hv_Columns1 = new HTuple();
    HTuple hv_most_Min_col = new HTuple(), hv_most_Max_col = new HTuple();
    HTuple hv_Number = new HTuple(), hv_index = new HTuple();
    HTuple hv_Row_i = new HTuple(), hv_Column_i = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_line_region_long);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_LargestRegion);
    HOperatorSet.GenEmptyObj(out ho_Region1);
    HOperatorSet.GenEmptyObj(out ho_Region2);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion_most);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
    ho_line_region_long.Dispose();
    HOperatorSet.GenEmptyObj(out ho_line_region_long);
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_line_region, out ho_ConnectedRegions);
    hv_width.Dispose();
    HOperatorSet.RegionFeatures(ho_ConnectedRegions, "width", out hv_width);
    hv_Indices.Dispose();
    HOperatorSet.TupleSortIndex(hv_width, out hv_Indices);
    hv_Num.Dispose();
    HOperatorSet.TupleLength(hv_Indices, out hv_Num);
    //3. 通过索引选中最大面积的区域
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_LargestRegion.Dispose();
    HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_LargestRegion, (hv_Indices.TupleSelect(
        hv_Num-1))+1);
    }

    hv_Rows.Dispose();hv_Columns.Dispose();
    HOperatorSet.GetRegionPoints(ho_LargestRegion, out hv_Rows, out hv_Columns);
    hv_Min.Dispose();
    HOperatorSet.TupleMin(hv_Columns, out hv_Min);
    hv_Min_index.Dispose();
    HOperatorSet.TupleFind(hv_Columns, hv_Min, out hv_Min_index);

    hv_Max.Dispose();
    HOperatorSet.TupleMax(hv_Columns, out hv_Max);
    hv_Max_index.Dispose();
    HOperatorSet.TupleFind(hv_Columns, hv_Max, out hv_Max_index);

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    {
    HTuple 
      ExpTmpLocalVar_Min_index = hv_Min_index.TupleSelect(
        0);
    hv_Min_index.Dispose();
    hv_Min_index = ExpTmpLocalVar_Min_index;
    }
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    {
    HTuple 
      ExpTmpLocalVar_Max_index = hv_Max_index.TupleSelect(
        0);
    hv_Max_index.Dispose();
    hv_Max_index = ExpTmpLocalVar_Max_index;
    }
    }
    hv_Row1.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Row1 = hv_Rows.TupleSelect(
        hv_Min_index);
    }
    hv_Col1.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Col1 = (hv_Columns.TupleSelect(
        hv_Min_index))-(5*hv_kuan);
    }
    hv_Row2.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Row2 = hv_Rows.TupleSelect(
        hv_Max_index);
    }
    hv_Col2.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Col2 = (hv_Columns.TupleSelect(
        hv_Max_index))+(5*hv_kuan);
    }

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Region1.Dispose();
    HOperatorSet.GenRegionPolygon(out ho_Region1, hv_Row1.TupleConcat(hv_Rows.TupleSelect(
        hv_Min_index)), hv_Col1.TupleConcat(hv_Columns.TupleSelect(hv_Min_index)));
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Region2.Dispose();
    HOperatorSet.GenRegionPolygon(out ho_Region2, ((hv_Rows.TupleSelect(hv_Max_index))).TupleConcat(
        hv_Row2), ((hv_Columns.TupleSelect(hv_Max_index))).TupleConcat(hv_Col2));
    }

    ho_RegionUnion.Dispose();
    HOperatorSet.Union2(ho_Region1, ho_Region2, out ho_RegionUnion);
    ho_RegionUnion_most.Dispose();
    HOperatorSet.Union2(ho_RegionUnion, ho_LargestRegion, out ho_RegionUnion_most
        );

    hv_Rows1.Dispose();hv_Columns1.Dispose();
    HOperatorSet.GetRegionPoints(ho_RegionUnion_most, out hv_Rows1, out hv_Columns1);
    hv_most_Min_col.Dispose();
    HOperatorSet.TupleMin(hv_Columns1, out hv_most_Min_col);
    hv_Min_index.Dispose();
    HOperatorSet.TupleFind(hv_Columns1, hv_most_Min_col, out hv_Min_index);

    hv_most_Max_col.Dispose();
    HOperatorSet.TupleMax(hv_Columns1, out hv_most_Max_col);
    hv_Max_index.Dispose();
    HOperatorSet.TupleFind(hv_Columns1, hv_most_Max_col, out hv_Max_index);

    hv_Number.Dispose();
    HOperatorSet.CountObj(ho_ConnectedRegions, out hv_Number);
    ho_RegionUnion1.Dispose();
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HTuple end_val37 = hv_Number;
    HTuple step_val37 = 1;
    for (hv_index=1; hv_index.Continue(end_val37, step_val37); hv_index = hv_index.TupleAdd(step_val37))
    {
      ho_ObjectSelected.Dispose();
      HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_ObjectSelected, hv_index);
      hv_Row_i.Dispose();hv_Column_i.Dispose();
      HOperatorSet.GetRegionPoints(ho_ObjectSelected, out hv_Row_i, out hv_Column_i);

      hv_Min.Dispose();
      HOperatorSet.TupleMin(hv_Column_i, out hv_Min);
      hv_Min_index.Dispose();
      HOperatorSet.TupleFind(hv_Column_i, hv_Min, out hv_Min_index);

      hv_Max.Dispose();
      HOperatorSet.TupleMax(hv_Column_i, out hv_Max);
      hv_Max_index.Dispose();
      HOperatorSet.TupleFind(hv_Column_i, hv_Max, out hv_Max_index);


      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_Min_index = hv_Min_index.TupleSelect(
          0);
      hv_Min_index.Dispose();
      hv_Min_index = ExpTmpLocalVar_Min_index;
      }
      }
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_Max_index = hv_Max_index.TupleSelect(
          0);
      hv_Max_index.Dispose();
      hv_Max_index = ExpTmpLocalVar_Max_index;
      }
      }
      hv_Row1.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_Row1 = hv_Row_i.TupleSelect(
          hv_Min_index);
      }
      hv_Col1.Dispose();
      hv_Col1 = new HTuple(hv_most_Min_col);
      hv_Row2.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_Row2 = hv_Row_i.TupleSelect(
          hv_Max_index);
      }
      hv_Col2.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_Col2 = hv_most_Max_col+(5*hv_kuan);
      }

      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_Region1.Dispose();
      HOperatorSet.GenRegionPolygon(out ho_Region1, hv_Row1.TupleConcat(hv_Row1+1), 
          hv_Col1.TupleConcat(hv_Column_i.TupleSelect(hv_Min_index)));
      }
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_Region2.Dispose();
      HOperatorSet.GenRegionPolygon(out ho_Region2, ((hv_Row2-1)).TupleConcat(hv_Row2), 
          ((hv_Column_i.TupleSelect(hv_Max_index))).TupleConcat(hv_Col2));
      }

      ho_RegionUnion.Dispose();
      HOperatorSet.Union2(ho_Region1, ho_Region2, out ho_RegionUnion);
      ho_RegionUnion1.Dispose();
      HOperatorSet.Union2(ho_RegionUnion, ho_ObjectSelected, out ho_RegionUnion1);
      {
      HObject ExpTmpOutVar_0;
      HOperatorSet.ConcatObj(ho_line_region_long, ho_RegionUnion1, out ExpTmpOutVar_0
          );
      ho_line_region_long.Dispose();
      ho_line_region_long = ExpTmpOutVar_0;
      }


    }








    //stop ()


    ho_ConnectedRegions.Dispose();
    ho_LargestRegion.Dispose();
    ho_Region1.Dispose();
    ho_Region2.Dispose();
    ho_RegionUnion.Dispose();
    ho_RegionUnion_most.Dispose();
    ho_RegionUnion1.Dispose();
    ho_ObjectSelected.Dispose();

    hv_width.Dispose();
    hv_Indices.Dispose();
    hv_Num.Dispose();
    hv_Rows.Dispose();
    hv_Columns.Dispose();
    hv_Min.Dispose();
    hv_Min_index.Dispose();
    hv_Max.Dispose();
    hv_Max_index.Dispose();
    hv_Row1.Dispose();
    hv_Col1.Dispose();
    hv_Row2.Dispose();
    hv_Col2.Dispose();
    hv_Rows1.Dispose();
    hv_Columns1.Dispose();
    hv_most_Min_col.Dispose();
    hv_most_Max_col.Dispose();
    hv_Number.Dispose();
    hv_index.Dispose();
    hv_Row_i.Dispose();
    hv_Column_i.Dispose();

    return;
  }

  public void line_enable_long_shu (HObject ho_line_region, out HObject ho_line_region_long, 
      HTuple hv_kuan, HTuple hv_gao)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_ConnectedRegions, ho_LargestRegion;
    HObject ho_Region1, ho_Region2, ho_RegionUnion, ho_RegionUnion_most;
    HObject ho_RegionUnion1, ho_ObjectSelected=null;

    // Local control variables 

    HTuple hv_height = new HTuple(), hv_Indices = new HTuple();
    HTuple hv_Num = new HTuple(), hv_Rows = new HTuple(), hv_Columns = new HTuple();
    HTuple hv_Min = new HTuple(), hv_Min_index = new HTuple();
    HTuple hv_Max = new HTuple(), hv_Max_index = new HTuple();
    HTuple hv_Col1 = new HTuple(), hv_Row1 = new HTuple();
    HTuple hv_Col2 = new HTuple(), hv_Row2 = new HTuple();
    HTuple hv_Rows1 = new HTuple(), hv_Columns1 = new HTuple();
    HTuple hv_most_Min_row = new HTuple(), hv_most_Max_row = new HTuple();
    HTuple hv_Number = new HTuple(), hv_index = new HTuple();
    HTuple hv_Row_i = new HTuple(), hv_Column_i = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_line_region_long);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_LargestRegion);
    HOperatorSet.GenEmptyObj(out ho_Region1);
    HOperatorSet.GenEmptyObj(out ho_Region2);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion_most);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
    ho_line_region_long.Dispose();
    HOperatorSet.GenEmptyObj(out ho_line_region_long);
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_line_region, out ho_ConnectedRegions);
    hv_height.Dispose();
    HOperatorSet.RegionFeatures(ho_ConnectedRegions, "height", out hv_height);
    hv_Indices.Dispose();
    HOperatorSet.TupleSortIndex(hv_height, out hv_Indices);
    hv_Num.Dispose();
    HOperatorSet.TupleLength(hv_Indices, out hv_Num);
    //3. 通过索引选中最大面积的区域
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_LargestRegion.Dispose();
    HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_LargestRegion, (hv_Indices.TupleSelect(
        hv_Num-1))+1);
    }

    hv_Rows.Dispose();hv_Columns.Dispose();
    HOperatorSet.GetRegionPoints(ho_LargestRegion, out hv_Rows, out hv_Columns);
    hv_Min.Dispose();
    HOperatorSet.TupleMin(hv_Rows, out hv_Min);
    hv_Min_index.Dispose();
    HOperatorSet.TupleFind(hv_Rows, hv_Min, out hv_Min_index);

    hv_Max.Dispose();
    HOperatorSet.TupleMax(hv_Rows, out hv_Max);
    hv_Max_index.Dispose();
    HOperatorSet.TupleFind(hv_Rows, hv_Max, out hv_Max_index);

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    {
    HTuple 
      ExpTmpLocalVar_Min_index = hv_Min_index.TupleSelect(
        0);
    hv_Min_index.Dispose();
    hv_Min_index = ExpTmpLocalVar_Min_index;
    }
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    {
    HTuple 
      ExpTmpLocalVar_Max_index = hv_Max_index.TupleSelect(
        0);
    hv_Max_index.Dispose();
    hv_Max_index = ExpTmpLocalVar_Max_index;
    }
    }
    hv_Col1.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Col1 = hv_Columns.TupleSelect(
        hv_Min_index);
    }
    hv_Row1.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Row1 = (hv_Rows.TupleSelect(
        hv_Min_index))-(5*hv_gao);
    }
    hv_Col2.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Col2 = hv_Columns.TupleSelect(
        hv_Max_index);
    }
    hv_Row2.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Row2 = (hv_Rows.TupleSelect(
        hv_Max_index))+(5*hv_gao);
    }

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Region1.Dispose();
    HOperatorSet.GenRegionPolygon(out ho_Region1, hv_Row1.TupleConcat(hv_Rows.TupleSelect(
        hv_Min_index)), hv_Col1.TupleConcat(hv_Columns.TupleSelect(hv_Min_index)));
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Region2.Dispose();
    HOperatorSet.GenRegionPolygon(out ho_Region2, ((hv_Rows.TupleSelect(hv_Max_index))).TupleConcat(
        hv_Row2), ((hv_Columns.TupleSelect(hv_Max_index))).TupleConcat(hv_Col2));
    }

    ho_RegionUnion.Dispose();
    HOperatorSet.Union2(ho_Region1, ho_Region2, out ho_RegionUnion);
    ho_RegionUnion_most.Dispose();
    HOperatorSet.Union2(ho_RegionUnion, ho_LargestRegion, out ho_RegionUnion_most
        );

    hv_Rows1.Dispose();hv_Columns1.Dispose();
    HOperatorSet.GetRegionPoints(ho_RegionUnion_most, out hv_Rows1, out hv_Columns1);
    hv_most_Min_row.Dispose();
    HOperatorSet.TupleMin(hv_Rows1, out hv_most_Min_row);
    hv_Min_index.Dispose();
    HOperatorSet.TupleFind(hv_Rows1, hv_most_Min_row, out hv_Min_index);

    hv_most_Max_row.Dispose();
    HOperatorSet.TupleMax(hv_Rows1, out hv_most_Max_row);
    hv_Max_index.Dispose();
    HOperatorSet.TupleFind(hv_Rows1, hv_most_Max_row, out hv_Max_index);

    hv_Number.Dispose();
    HOperatorSet.CountObj(ho_ConnectedRegions, out hv_Number);
    ho_RegionUnion1.Dispose();
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HTuple end_val37 = hv_Number;
    HTuple step_val37 = 1;
    for (hv_index=1; hv_index.Continue(end_val37, step_val37); hv_index = hv_index.TupleAdd(step_val37))
    {
      ho_ObjectSelected.Dispose();
      HOperatorSet.SelectObj(ho_ConnectedRegions, out ho_ObjectSelected, hv_index);
      hv_Row_i.Dispose();hv_Column_i.Dispose();
      HOperatorSet.GetRegionPoints(ho_ObjectSelected, out hv_Row_i, out hv_Column_i);

      hv_Min.Dispose();
      HOperatorSet.TupleMin(hv_Row_i, out hv_Min);
      hv_Min_index.Dispose();
      HOperatorSet.TupleFind(hv_Row_i, hv_Min, out hv_Min_index);

      hv_Max.Dispose();
      HOperatorSet.TupleMax(hv_Row_i, out hv_Max);
      hv_Max_index.Dispose();
      HOperatorSet.TupleFind(hv_Row_i, hv_Max, out hv_Max_index);


      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_Min_index = hv_Min_index.TupleSelect(
          0);
      hv_Min_index.Dispose();
      hv_Min_index = ExpTmpLocalVar_Min_index;
      }
      }
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_Max_index = hv_Max_index.TupleSelect(
          0);
      hv_Max_index.Dispose();
      hv_Max_index = ExpTmpLocalVar_Max_index;
      }
      }
      hv_Col1.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_Col1 = hv_Column_i.TupleSelect(
          hv_Min_index);
      }
      hv_Row1.Dispose();
      hv_Row1 = new HTuple(hv_most_Min_row);
      hv_Col2.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_Col2 = hv_Column_i.TupleSelect(
          hv_Max_index);
      }
      hv_Row2.Dispose();
      hv_Row2 = new HTuple(hv_most_Max_row);

      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_Region1.Dispose();
      HOperatorSet.GenRegionPolygon(out ho_Region1, hv_Row1.TupleConcat(hv_Row_i.TupleSelect(
          hv_Min_index)), hv_Col1.TupleConcat(hv_Col1));
      }
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_Region2.Dispose();
      HOperatorSet.GenRegionPolygon(out ho_Region2, ((hv_Row_i.TupleSelect(hv_Max_index))).TupleConcat(
          hv_Row2), hv_Col2.TupleConcat(hv_Col2));
      }

      ho_RegionUnion.Dispose();
      HOperatorSet.Union2(ho_Region1, ho_Region2, out ho_RegionUnion);
      ho_RegionUnion1.Dispose();
      HOperatorSet.Union2(ho_RegionUnion, ho_ObjectSelected, out ho_RegionUnion1);
      {
      HObject ExpTmpOutVar_0;
      HOperatorSet.ConcatObj(ho_line_region_long, ho_RegionUnion1, out ExpTmpOutVar_0
          );
      ho_line_region_long.Dispose();
      ho_line_region_long = ExpTmpOutVar_0;
      }


    }



    ho_ConnectedRegions.Dispose();
    ho_LargestRegion.Dispose();
    ho_Region1.Dispose();
    ho_Region2.Dispose();
    ho_RegionUnion.Dispose();
    ho_RegionUnion_most.Dispose();
    ho_RegionUnion1.Dispose();
    ho_ObjectSelected.Dispose();

    hv_height.Dispose();
    hv_Indices.Dispose();
    hv_Num.Dispose();
    hv_Rows.Dispose();
    hv_Columns.Dispose();
    hv_Min.Dispose();
    hv_Min_index.Dispose();
    hv_Max.Dispose();
    hv_Max_index.Dispose();
    hv_Col1.Dispose();
    hv_Row1.Dispose();
    hv_Col2.Dispose();
    hv_Row2.Dispose();
    hv_Rows1.Dispose();
    hv_Columns1.Dispose();
    hv_most_Min_row.Dispose();
    hv_most_Max_row.Dispose();
    hv_Number.Dispose();
    hv_index.Dispose();
    hv_Row_i.Dispose();
    hv_Column_i.Dispose();

    return;
  }

  public void Mean_normalization_processing_Image (HObject ho_Image, out HObject ho_ImageResult)
  {



    // Local iconic variables 

    HObject ho_GrayImage, ho_ImageEmphasize, ho_ImageMean;
    HObject ho_ImageSub;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_ImageResult);
    HOperatorSet.GenEmptyObj(out ho_GrayImage);
    HOperatorSet.GenEmptyObj(out ho_ImageEmphasize);
    HOperatorSet.GenEmptyObj(out ho_ImageMean);
    HOperatorSet.GenEmptyObj(out ho_ImageSub);

    //1. 读取图像


    ho_GrayImage.Dispose();
    HOperatorSet.Rgb1ToGray(ho_Image, out ho_GrayImage);


    //步骤 1: 提取晶圆 ROI
    //简单阈值分割，提取亮色的晶圆区域
    //threshold (GrayImage, RegionRaw, 20, 255)
    //填充晶圆内部存在的墨点
    //fill_up (RegionRaw, RegionFilled)
    //筛选出晶圆本体，去除噪点
    //connection (RegionFilled, ConnectedRegions)
    //select_shape_std (ConnectedRegions, WaferRegion, 'max_area', 70)
    //将处理区域限制在晶圆内部
    //reduce_domain (GrayImage, WaferRegion, ImageWafer)

    //步骤 2: 细节锐化
    //在光照校正前先锐化，增强沟槽边缘的高频信号
    //MaskWidth/Height: 7x7 (控制锐化范围)
    //Factor: 1.5 (控制锐化强度，值越大越锐利，但也容易引入噪点)
    ho_ImageEmphasize.Dispose();
    HOperatorSet.Emphasize(ho_GrayImage, out ho_ImageEmphasize, 7, 7, 1.5);

    //步骤 3: 光照均匀化 (高斯/均值减影)
    //估计背景光照 (使用大尺寸均值滤波)
    ho_ImageMean.Dispose();
    HOperatorSet.MeanImage(ho_ImageEmphasize, out ho_ImageMean, 101, 101);
    //差分去除背景 (原图 - 背景 + 128)
    ho_ImageSub.Dispose();
    HOperatorSet.SubImage(ho_ImageEmphasize, ho_ImageMean, out ho_ImageSub, 1, 128);

    //步骤 4: 最终对比度拉伸
    //将 ROI 区域内的灰度拉伸到 0-255，使沟槽更黑，背景更白
    ho_ImageResult.Dispose();
    HOperatorSet.ScaleImageMax(ho_ImageSub, out ho_ImageResult);


    ho_GrayImage.Dispose();
    ho_ImageEmphasize.Dispose();
    ho_ImageMean.Dispose();
    ho_ImageSub.Dispose();


    return;
  }

  public void original_biankuang_connect (HObject ho_Image, HObject ho_shuxian_region, 
      HObject ho_hengxian_region, out HObject ho_shuxian_region_connect, out HObject ho_hengxian_region_connect, 
      HTuple hv_kuan, HTuple hv_gao)
  {




    // Local iconic variables 

    HObject ho_RegionDilation, ho_RegionDilation1;
    HObject ho_ConnectedRegions, ho_SelectedRegions, ho_ConnectedRegions1;
    HObject ho_SelectedRegions1;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_shuxian_region_connect);
    HOperatorSet.GenEmptyObj(out ho_hengxian_region_connect);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation1);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_RegionDilation.Dispose();
    HOperatorSet.DilationRectangle1(ho_shuxian_region, out ho_RegionDilation, 1, 
        3*hv_gao);
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_RegionDilation1.Dispose();
    HOperatorSet.DilationRectangle1(ho_hengxian_region, out ho_RegionDilation1, 3*hv_kuan, 
        1);
    }

    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_RegionDilation, out ho_ConnectedRegions);
    ho_SelectedRegions.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "height", 
        "and", 250, 99999);

    ho_ConnectedRegions1.Dispose();
    HOperatorSet.Connection(ho_RegionDilation1, out ho_ConnectedRegions1);
    ho_SelectedRegions1.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions1, "width", 
        "and", 250, 99999);

    ho_shuxian_region_connect.Dispose();
    HOperatorSet.Union1(ho_SelectedRegions, out ho_shuxian_region_connect);
    ho_hengxian_region_connect.Dispose();
    HOperatorSet.Union1(ho_SelectedRegions1, out ho_hengxian_region_connect);







    ho_RegionDilation.Dispose();
    ho_RegionDilation1.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_SelectedRegions.Dispose();
    ho_ConnectedRegions1.Dispose();
    ho_SelectedRegions1.Dispose();


    return;
  }

  public void region_rotate (HObject ho_region, out HObject ho_region_rotate, out HTuple hv_rotate_row, 
      out HTuple hv_rotate_col)
  {



    // Local iconic variables 

    HObject ho_RegionUnion;

    // Local control variables 

    HTuple hv_Area = new HTuple(), hv_HomMat2D = new HTuple();
    HTuple hv_HomMat2DRotate = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_region_rotate);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    hv_rotate_row = new HTuple();
    hv_rotate_col = new HTuple();
    ho_RegionUnion.Dispose();
    HOperatorSet.Union1(ho_region, out ho_RegionUnion);

    hv_Area.Dispose();hv_rotate_row.Dispose();hv_rotate_col.Dispose();
    HOperatorSet.AreaCenter(ho_RegionUnion, out hv_Area, out hv_rotate_row, out hv_rotate_col);

    hv_HomMat2D.Dispose();
    HOperatorSet.HomMat2dIdentity(out hv_HomMat2D);
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_HomMat2DRotate.Dispose();
    HOperatorSet.HomMat2dRotate(hv_HomMat2D, (new HTuple(90)).TupleRad(), hv_rotate_row, 
        hv_rotate_col, out hv_HomMat2DRotate);
    }

    ho_region_rotate.Dispose();
    HOperatorSet.AffineTransRegion(ho_region, out ho_region_rotate, hv_HomMat2DRotate, 
        "constant");


    ho_RegionUnion.Dispose();

    hv_Area.Dispose();
    hv_HomMat2D.Dispose();
    hv_HomMat2DRotate.Dispose();

    return;
  }

  public void remove_dark_biankuang (HObject ho_Image, HObject ho_RegionDynThresh, 
      out HObject ho_RegionIntersection, out HObject ho_RegionIntersection2, HTuple hv_gao, 
      HTuple hv_kuan, HTuple hv_Flag_counter, out HTuple hv_Min)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_Region1=null, ho_RegionDilation3=null;
    HObject ho_RegionFillUp3=null, ho_RegionErosion2=null, ho_RegionOpening=null;
    HObject ho_ConnectedRegions6=null, ho_max_region1=null;
    HObject ho_RegionClosing1=null, ho_RegionDilation4=null;
    HObject ho_dark_biankuang=null, ho_ImageMean1=null, ho_RegionDynThresh2=null;
    HObject ho_RegionDifference1=null, ho_ConnectedRegions7=null;
    HObject ho_max_region2=null, ho_RegionOpening3=null, ho_RegionOpening4=null;
    HObject ho_max_region3=null, ho_RegionDilation5=null, ho_ImageMean;
    HObject ho_RegionDynThresh1, ho_Region, ho_RegionDilation1;
    HObject ho_RegionFillUp1, ho_RegionClosing, ho_RegionFillUp2;
    HObject ho_RegionErosion, ho_ConnectedRegions2, ho_ObjectSelected;
    HObject ho_RegionIntersection1, ho_ConnectedRegions, ho_max_region;
    HObject ho_original_region_heng, ho_original_region_shu;
    HObject ho_RegionOpening1, ho_RegionOpening2, ho_VerticalBar;
    HObject ho_Eroded, ho_RegionDilation, ho_RegionDifference;
    HObject ho_Erode2, ho_RegionDilation2, ho_RegionDifference2;
    HObject ho_ConnectedRegions1, ho_ConnectedRegions3, ho_SelectedRegions;
    HObject ho_SelectedRegions2, ho_RegionUnion1, ho_RegionUnion2;
    HObject ho_RegionUnion3, ho_ConnectedRegions4, ho_SelectedRegions1;
    HObject ho_ConnectedRegions5;

    // Local control variables 

    HTuple hv_Row1 = new HTuple(), hv_ColumnBegin = new HTuple();
    HTuple hv_ColumnEnd = new HTuple(), hv_Row2 = new HTuple();
    HTuple hv_ColumnBegin1 = new HTuple(), hv_ColumnEnd1 = new HTuple();
    HTuple hv_Min1 = new HTuple(), hv_Value = new HTuple();
    HTuple hv_Max = new HTuple(), hv_Indices = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
    HOperatorSet.GenEmptyObj(out ho_RegionIntersection2);
    HOperatorSet.GenEmptyObj(out ho_Region1);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation3);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp3);
    HOperatorSet.GenEmptyObj(out ho_RegionErosion2);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions6);
    HOperatorSet.GenEmptyObj(out ho_max_region1);
    HOperatorSet.GenEmptyObj(out ho_RegionClosing1);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation4);
    HOperatorSet.GenEmptyObj(out ho_dark_biankuang);
    HOperatorSet.GenEmptyObj(out ho_ImageMean1);
    HOperatorSet.GenEmptyObj(out ho_RegionDynThresh2);
    HOperatorSet.GenEmptyObj(out ho_RegionDifference1);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions7);
    HOperatorSet.GenEmptyObj(out ho_max_region2);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening3);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening4);
    HOperatorSet.GenEmptyObj(out ho_max_region3);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation5);
    HOperatorSet.GenEmptyObj(out ho_ImageMean);
    HOperatorSet.GenEmptyObj(out ho_RegionDynThresh1);
    HOperatorSet.GenEmptyObj(out ho_Region);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation1);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp1);
    HOperatorSet.GenEmptyObj(out ho_RegionClosing);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp2);
    HOperatorSet.GenEmptyObj(out ho_RegionErosion);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions2);
    HOperatorSet.GenEmptyObj(out ho_ObjectSelected);
    HOperatorSet.GenEmptyObj(out ho_RegionIntersection1);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_max_region);
    HOperatorSet.GenEmptyObj(out ho_original_region_heng);
    HOperatorSet.GenEmptyObj(out ho_original_region_shu);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening2);
    HOperatorSet.GenEmptyObj(out ho_VerticalBar);
    HOperatorSet.GenEmptyObj(out ho_Eroded);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation);
    HOperatorSet.GenEmptyObj(out ho_RegionDifference);
    HOperatorSet.GenEmptyObj(out ho_Erode2);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation2);
    HOperatorSet.GenEmptyObj(out ho_RegionDifference2);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions1);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions3);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions2);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion2);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion3);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions4);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions1);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions5);
    hv_Min = new HTuple();
    //*本代码要把晶圆的黑色外边框去掉，来实现只存在很细的沟槽线
    if ((int)(new HTuple(hv_Flag_counter.TupleEqual(1))) != 0)
    {


      ho_Region1.Dispose();
      HOperatorSet.Threshold(ho_Image, out ho_Region1, 1, 120);
      ho_RegionDilation3.Dispose();
      HOperatorSet.DilationCircle(ho_Region1, out ho_RegionDilation3, 1);
      ho_RegionFillUp3.Dispose();
      HOperatorSet.FillUpShape(ho_RegionDilation3, out ho_RegionFillUp3, "area", 
          1, 100);
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_RegionErosion2.Dispose();
      HOperatorSet.ErosionRectangle1(ho_RegionFillUp3, out ho_RegionErosion2, hv_kuan/3, 
          hv_gao/3);
      }
      ho_RegionOpening.Dispose();
      HOperatorSet.OpeningCircle(ho_RegionErosion2, out ho_RegionOpening, 3.5);
      ho_ConnectedRegions6.Dispose();
      HOperatorSet.Connection(ho_RegionOpening, out ho_ConnectedRegions6);
      ho_max_region1.Dispose();
      get_max_region(ho_ConnectedRegions6, out ho_max_region1);
      ho_RegionClosing1.Dispose();
      HOperatorSet.ClosingCircle(ho_max_region1, out ho_RegionClosing1, 3.5);
      ho_RegionDilation4.Dispose();
      HOperatorSet.DilationCircle(ho_RegionClosing1, out ho_RegionDilation4, 3.5);

      ho_dark_biankuang.Dispose();
      ho_dark_biankuang = new HObject(ho_RegionDilation4);

      ho_ImageMean1.Dispose();
      HOperatorSet.MeanImage(ho_Image, out ho_ImageMean1, 41, 41);
      ho_RegionDynThresh2.Dispose();
      HOperatorSet.DynThreshold(ho_Image, ho_ImageMean1, out ho_RegionDynThresh2, 
          5, "dark");


      ho_RegionDifference1.Dispose();
      HOperatorSet.Difference(ho_RegionDynThresh2, ho_RegionDilation4, out ho_RegionDifference1
          );

      ho_ConnectedRegions7.Dispose();
      HOperatorSet.Connection(ho_RegionDifference1, out ho_ConnectedRegions7);
      ho_max_region2.Dispose();
      get_max_region(ho_ConnectedRegions7, out ho_max_region2);


      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_RegionOpening3.Dispose();
      HOperatorSet.OpeningRectangle1(ho_max_region2, out ho_RegionOpening3, 3*hv_kuan, 
          1);
      }
      //把行连接一下
      ho_RegionIntersection2.Dispose();
      ho_RegionIntersection2 = new HObject(ho_RegionOpening3);

      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_RegionOpening4.Dispose();
      HOperatorSet.OpeningRectangle1(ho_max_region2, out ho_RegionOpening4, 1, 3*hv_gao);
      }

      ho_RegionIntersection.Dispose();
      ho_RegionIntersection = new HObject(ho_RegionOpening4);
    }


    if ((int)(new HTuple(hv_Flag_counter.TupleEqual(0))) != 0)
    {

      ho_max_region3.Dispose();
      get_max_region(ho_RegionDynThresh, out ho_max_region3);
      ho_RegionDilation5.Dispose();
      HOperatorSet.DilationCircle(ho_max_region3, out ho_RegionDilation5, 1);
      //fill_up_shape (RegionDilation5, RegionFillUp, 'area', 1, 100)
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_RegionIntersection2.Dispose();
      HOperatorSet.OpeningRectangle1(ho_RegionDilation5, out ho_RegionIntersection2, 
          5*hv_kuan, 1);
      }
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_RegionIntersection.Dispose();
      HOperatorSet.OpeningRectangle1(ho_RegionDilation5, out ho_RegionIntersection, 
          1, 5*hv_gao);
      }
      //stop ()
    }


    hv_Row1.Dispose();hv_ColumnBegin.Dispose();hv_ColumnEnd.Dispose();
    HOperatorSet.GetRegionRuns(ho_RegionIntersection, out hv_Row1, out hv_ColumnBegin, 
        out hv_ColumnEnd);
    hv_Row2.Dispose();hv_ColumnBegin1.Dispose();hv_ColumnEnd1.Dispose();
    HOperatorSet.GetRegionRuns(ho_RegionIntersection2, out hv_Row2, out hv_ColumnBegin1, 
        out hv_ColumnEnd1);
    hv_Min.Dispose();
    HOperatorSet.TupleMin(hv_ColumnBegin, out hv_Min);
    hv_Min1.Dispose();
    HOperatorSet.TupleMin(hv_ColumnBegin1, out hv_Min1);
    ho_Region1.Dispose();
    ho_RegionDilation3.Dispose();
    ho_RegionFillUp3.Dispose();
    ho_RegionErosion2.Dispose();
    ho_RegionOpening.Dispose();
    ho_ConnectedRegions6.Dispose();
    ho_max_region1.Dispose();
    ho_RegionClosing1.Dispose();
    ho_RegionDilation4.Dispose();
    ho_dark_biankuang.Dispose();
    ho_ImageMean1.Dispose();
    ho_RegionDynThresh2.Dispose();
    ho_RegionDifference1.Dispose();
    ho_ConnectedRegions7.Dispose();
    ho_max_region2.Dispose();
    ho_RegionOpening3.Dispose();
    ho_RegionOpening4.Dispose();
    ho_max_region3.Dispose();
    ho_RegionDilation5.Dispose();
    ho_ImageMean.Dispose();
    ho_RegionDynThresh1.Dispose();
    ho_Region.Dispose();
    ho_RegionDilation1.Dispose();
    ho_RegionFillUp1.Dispose();
    ho_RegionClosing.Dispose();
    ho_RegionFillUp2.Dispose();
    ho_RegionErosion.Dispose();
    ho_ConnectedRegions2.Dispose();
    ho_ObjectSelected.Dispose();
    ho_RegionIntersection1.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_max_region.Dispose();
    ho_original_region_heng.Dispose();
    ho_original_region_shu.Dispose();
    ho_RegionOpening1.Dispose();
    ho_RegionOpening2.Dispose();
    ho_VerticalBar.Dispose();
    ho_Eroded.Dispose();
    ho_RegionDilation.Dispose();
    ho_RegionDifference.Dispose();
    ho_Erode2.Dispose();
    ho_RegionDilation2.Dispose();
    ho_RegionDifference2.Dispose();
    ho_ConnectedRegions1.Dispose();
    ho_ConnectedRegions3.Dispose();
    ho_SelectedRegions.Dispose();
    ho_SelectedRegions2.Dispose();
    ho_RegionUnion1.Dispose();
    ho_RegionUnion2.Dispose();
    ho_RegionUnion3.Dispose();
    ho_ConnectedRegions4.Dispose();
    ho_SelectedRegions1.Dispose();
    ho_ConnectedRegions5.Dispose();

    hv_Row1.Dispose();
    hv_ColumnBegin.Dispose();
    hv_ColumnEnd.Dispose();
    hv_Row2.Dispose();
    hv_ColumnBegin1.Dispose();
    hv_ColumnEnd1.Dispose();
    hv_Min1.Dispose();
    hv_Value.Dispose();
    hv_Max.Dispose();
    hv_Indices.Dispose();


    //fill_up_shape (Region1, RegionFillUp, 'area', 1, 50)
    //erosion_rectangle1 (Region1, RegionErosion1, kuan/3, gao/3)


    //*************************************
    ho_ImageMean.Dispose();
    HOperatorSet.MeanImage(ho_Image, out ho_ImageMean, 21, 21);
    ho_RegionDynThresh1.Dispose();
    HOperatorSet.DynThreshold(ho_Image, ho_ImageMean, out ho_RegionDynThresh1, 5, 
        "dark");

    ho_Region.Dispose();
    HOperatorSet.Threshold(ho_Image, out ho_Region, 100, 255);
    ho_RegionDilation1.Dispose();
    HOperatorSet.DilationCircle(ho_Region, out ho_RegionDilation1, 2);
    ho_RegionFillUp1.Dispose();
    HOperatorSet.FillUp(ho_RegionDilation1, out ho_RegionFillUp1);
    ho_RegionClosing.Dispose();
    HOperatorSet.ClosingCircle(ho_RegionFillUp1, out ho_RegionClosing, 2);
    ho_RegionFillUp2.Dispose();
    HOperatorSet.FillUp(ho_RegionClosing, out ho_RegionFillUp2);
    ho_RegionErosion.Dispose();
    HOperatorSet.ErosionCircle(ho_RegionClosing, out ho_RegionErosion, 3.5);
    ho_ConnectedRegions2.Dispose();
    HOperatorSet.Connection(ho_RegionErosion, out ho_ConnectedRegions2);




    hv_Value.Dispose();
    HOperatorSet.RegionFeatures(ho_ConnectedRegions2, "area", out hv_Value);
    hv_Max.Dispose();
    HOperatorSet.TupleMax(hv_Value, out hv_Max);
    hv_Indices.Dispose();
    HOperatorSet.TupleFind(hv_Value, hv_Max, out hv_Indices);
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_ObjectSelected.Dispose();
    HOperatorSet.SelectObj(ho_ConnectedRegions2, out ho_ObjectSelected, hv_Indices+1);
    }

    ho_RegionIntersection1.Dispose();
    HOperatorSet.Intersection(ho_RegionDynThresh, ho_ObjectSelected, out ho_RegionIntersection1
        );

    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_RegionIntersection1, out ho_ConnectedRegions);

    ho_max_region.Dispose();
    get_max_region(ho_ConnectedRegions, out ho_max_region);

    ho_original_region_heng.Dispose();ho_original_region_shu.Dispose();
    get_original_line(ho_max_region, out ho_original_region_heng, out ho_original_region_shu, 
        hv_kuan, hv_gao);


    //****

    ho_RegionOpening1.Dispose();
    HOperatorSet.OpeningRectangle1(ho_RegionDynThresh, out ho_RegionOpening1, 1, 
        hv_gao);

    ho_RegionOpening2.Dispose();
    HOperatorSet.OpeningRectangle1(ho_RegionDynThresh, out ho_RegionOpening2, hv_kuan, 
        1);
    //去除一个打黑边框
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_VerticalBar.Dispose();
    HOperatorSet.GenRectangle1(out ho_VerticalBar, 0, 0, hv_kuan/3, hv_gao/3);
    }
    ho_Eroded.Dispose();
    HOperatorSet.Erosion1(ho_RegionOpening1, ho_VerticalBar, out ho_Eroded, 1);
    ho_RegionDilation.Dispose();
    HOperatorSet.Dilation1(ho_Eroded, ho_VerticalBar, out ho_RegionDilation, 1.5);
    ho_RegionDifference.Dispose();
    HOperatorSet.Difference(ho_RegionOpening1, ho_RegionDilation, out ho_RegionDifference
        );


    //**************************************************************
    //去除另一个打黑边框



    ho_Erode2.Dispose();
    HOperatorSet.Erosion1(ho_RegionOpening2, ho_VerticalBar, out ho_Erode2, 1);
    ho_RegionDilation2.Dispose();
    HOperatorSet.Dilation1(ho_Erode2, ho_VerticalBar, out ho_RegionDilation2, 1.5);
    ho_RegionDifference2.Dispose();
    HOperatorSet.Difference(ho_RegionOpening2, ho_RegionDilation2, out ho_RegionDifference2
        );

    ho_ConnectedRegions1.Dispose();
    HOperatorSet.Connection(ho_RegionDifference, out ho_ConnectedRegions1);
    ho_ConnectedRegions3.Dispose();
    HOperatorSet.Connection(ho_RegionDifference2, out ho_ConnectedRegions3);

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_SelectedRegions.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions1, out ho_SelectedRegions, "height", 
        "and", 3*hv_gao, 99999);
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_SelectedRegions2.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions3, out ho_SelectedRegions2, "width", 
        "and", 3*hv_kuan, 99999);
    }




    ho_RegionUnion1.Dispose();
    HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion1);
    ho_RegionUnion2.Dispose();
    HOperatorSet.Union1(ho_SelectedRegions2, out ho_RegionUnion2);
    ho_RegionUnion3.Dispose();
    HOperatorSet.Union2(ho_RegionUnion1, ho_RegionUnion2, out ho_RegionUnion3);
    ho_ConnectedRegions4.Dispose();
    HOperatorSet.Connection(ho_RegionUnion3, out ho_ConnectedRegions4);
    ho_SelectedRegions1.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions4, out ho_SelectedRegions1, "area", 
        "and", 15000, 9999999);

    ho_RegionIntersection.Dispose();
    HOperatorSet.Intersection(ho_RegionUnion1, ho_SelectedRegions1, out ho_RegionIntersection
        );
    ho_RegionIntersection2.Dispose();
    HOperatorSet.Intersection(ho_RegionUnion2, ho_SelectedRegions1, out ho_RegionIntersection2
        );
    ho_ConnectedRegions5.Dispose();
    HOperatorSet.Connection(ho_RegionIntersection, out ho_ConnectedRegions5);
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_RegionIntersection.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions5, out ho_RegionIntersection, "height", 
        "and", 5*hv_gao, 999999);
    }
    ho_ConnectedRegions5.Dispose();
    HOperatorSet.Connection(ho_RegionIntersection2, out ho_ConnectedRegions5);
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_RegionIntersection2.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions5, out ho_RegionIntersection2, "width", 
        "and", 5*hv_kuan, 999999);
    }
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.Union1(ho_RegionIntersection, out ExpTmpOutVar_0);
    ho_RegionIntersection.Dispose();
    ho_RegionIntersection = ExpTmpOutVar_0;
    }
    {
    HObject ExpTmpOutVar_0;
    HOperatorSet.Union1(ho_RegionIntersection2, out ExpTmpOutVar_0);
    ho_RegionIntersection2.Dispose();
    ho_RegionIntersection2 = ExpTmpOutVar_0;
    }

    hv_Row1.Dispose();hv_ColumnBegin.Dispose();hv_ColumnEnd.Dispose();
    HOperatorSet.GetRegionRuns(ho_RegionIntersection, out hv_Row1, out hv_ColumnBegin, 
        out hv_ColumnEnd);
    hv_Row2.Dispose();hv_ColumnBegin1.Dispose();hv_ColumnEnd1.Dispose();
    HOperatorSet.GetRegionRuns(ho_RegionIntersection2, out hv_Row2, out hv_ColumnBegin1, 
        out hv_ColumnEnd1);
    hv_Min.Dispose();
    HOperatorSet.TupleMin(hv_ColumnBegin, out hv_Min);
    hv_Min1.Dispose();
    HOperatorSet.TupleMin(hv_ColumnBegin1, out hv_Min1);

    // stop(...); only in hdevelop




    // stop(...); only in hdevelop

    ho_Region1.Dispose();
    ho_RegionDilation3.Dispose();
    ho_RegionFillUp3.Dispose();
    ho_RegionErosion2.Dispose();
    ho_RegionOpening.Dispose();
    ho_ConnectedRegions6.Dispose();
    ho_max_region1.Dispose();
    ho_RegionClosing1.Dispose();
    ho_RegionDilation4.Dispose();
    ho_dark_biankuang.Dispose();
    ho_ImageMean1.Dispose();
    ho_RegionDynThresh2.Dispose();
    ho_RegionDifference1.Dispose();
    ho_ConnectedRegions7.Dispose();
    ho_max_region2.Dispose();
    ho_RegionOpening3.Dispose();
    ho_RegionOpening4.Dispose();
    ho_max_region3.Dispose();
    ho_RegionDilation5.Dispose();
    ho_ImageMean.Dispose();
    ho_RegionDynThresh1.Dispose();
    ho_Region.Dispose();
    ho_RegionDilation1.Dispose();
    ho_RegionFillUp1.Dispose();
    ho_RegionClosing.Dispose();
    ho_RegionFillUp2.Dispose();
    ho_RegionErosion.Dispose();
    ho_ConnectedRegions2.Dispose();
    ho_ObjectSelected.Dispose();
    ho_RegionIntersection1.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_max_region.Dispose();
    ho_original_region_heng.Dispose();
    ho_original_region_shu.Dispose();
    ho_RegionOpening1.Dispose();
    ho_RegionOpening2.Dispose();
    ho_VerticalBar.Dispose();
    ho_Eroded.Dispose();
    ho_RegionDilation.Dispose();
    ho_RegionDifference.Dispose();
    ho_Erode2.Dispose();
    ho_RegionDilation2.Dispose();
    ho_RegionDifference2.Dispose();
    ho_ConnectedRegions1.Dispose();
    ho_ConnectedRegions3.Dispose();
    ho_SelectedRegions.Dispose();
    ho_SelectedRegions2.Dispose();
    ho_RegionUnion1.Dispose();
    ho_RegionUnion2.Dispose();
    ho_RegionUnion3.Dispose();
    ho_ConnectedRegions4.Dispose();
    ho_SelectedRegions1.Dispose();
    ho_ConnectedRegions5.Dispose();

    hv_Row1.Dispose();
    hv_ColumnBegin.Dispose();
    hv_ColumnEnd.Dispose();
    hv_Row2.Dispose();
    hv_ColumnBegin1.Dispose();
    hv_ColumnEnd1.Dispose();
    hv_Min1.Dispose();
    hv_Value.Dispose();
    hv_Max.Dispose();
    hv_Indices.Dispose();

    return;
  }

  public void Rotate_image (HObject ho_Image, out HObject ho_Image_rotate, HTuple hv_Height, 
      HTuple hv_Width)
  {



    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_Image_rotate);
    //CenterRow := Height / 2
    //CenterCol := Width / 2

    //hom_mat2d_identity (HomMat2D)
    //hom_mat2d_rotate (HomMat2D, rad(-0.1), CenterRow, CenterCol, HomMat2DRotate)
    //gen_rectangle1 (ROI_0, 211.884, 385.324, 346.514, 974.973)
    //affine_trans_image (Image, ImageRotated, HomMat2DRotate, 'constant', 'true')
    //stop ()


    return;
  }

  public void Rotate_image_new (HObject ho_Image, out HObject ho_ImageRotated, out HObject ho_SelectedContours, 
      out HTuple hv_RotateAngle)
  {



    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_ImageGauss, ho_ImageGray, ho_ImageMean;
    HObject ho_RegionDyn, ho_ConnectedRegions, ho_SelectedRegions;
    HObject ho_RegionClosing, ho_RegionFillUp, ho_RegionOpening;
    HObject ho_RegionErosion, ho_RegionIntersection, ho_Skeleton;
    HObject ho_Contours, ho_ContoursSplit, ho_SelectedContours1;
    HObject ho_UnionContours, ho_FittedLines, ho_Line=null;

    // Local control variables 

    HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
    HTuple hv_RowBegin = new HTuple(), hv_ColBegin = new HTuple();
    HTuple hv_RowEnd = new HTuple(), hv_ColEnd = new HTuple();
    HTuple hv_Nr = new HTuple(), hv_Nc = new HTuple(), hv_Dist = new HTuple();
    HTuple hv_Index = new HTuple(), hv_NumLines = new HTuple();
    HTuple hv_HomMat2D = new HTuple(), hv_HomMat2D_Rotate = new HTuple();
    HTuple hv_AnglesDeg = new HTuple(), hv_i = new HTuple();
    HTuple hv_AngleRad = new HTuple(), hv_Deg = new HTuple();
    HTuple hv_BinSize = new HTuple(), hv_AnglesBinned = new HTuple();
    HTuple hv_Sorted = new HTuple(), hv_UniqValues = new HTuple();
    HTuple hv_MaxCount = new HTuple(), hv_ModeIndices = new HTuple();
    HTuple hv_I = new HTuple(), hv_CurrentIndices = new HTuple();
    HTuple hv_Count = new HTuple(), hv_SelectedOriginalValues = new HTuple();
    HTuple hv_MedianAngle = new HTuple(), hv_Diff0 = new HTuple();
    HTuple hv_Diff90 = new HTuple(), hv_TargetAngle = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_ImageRotated);
    HOperatorSet.GenEmptyObj(out ho_SelectedContours);
    HOperatorSet.GenEmptyObj(out ho_ImageGauss);
    HOperatorSet.GenEmptyObj(out ho_ImageGray);
    HOperatorSet.GenEmptyObj(out ho_ImageMean);
    HOperatorSet.GenEmptyObj(out ho_RegionDyn);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
    HOperatorSet.GenEmptyObj(out ho_RegionClosing);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening);
    HOperatorSet.GenEmptyObj(out ho_RegionErosion);
    HOperatorSet.GenEmptyObj(out ho_RegionIntersection);
    HOperatorSet.GenEmptyObj(out ho_Skeleton);
    HOperatorSet.GenEmptyObj(out ho_Contours);
    HOperatorSet.GenEmptyObj(out ho_ContoursSplit);
    HOperatorSet.GenEmptyObj(out ho_SelectedContours1);
    HOperatorSet.GenEmptyObj(out ho_UnionContours);
    HOperatorSet.GenEmptyObj(out ho_FittedLines);
    HOperatorSet.GenEmptyObj(out ho_Line);
    hv_RotateAngle = new HTuple();
    //================== 获取图像尺寸 ==================
    hv_Width.Dispose();hv_Height.Dispose();
    HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

    //================== 预处理 ==================
    ho_ImageGauss.Dispose();
    HOperatorSet.GaussFilter(ho_Image, out ho_ImageGauss, 5);
    ho_ImageGray.Dispose();
    HOperatorSet.Rgb1ToGray(ho_ImageGauss, out ho_ImageGray);

    //================== 自适应二值化 ==================
    ho_ImageMean.Dispose();
    HOperatorSet.MeanImage(ho_ImageGray, out ho_ImageMean, 15, 15);
    ho_RegionDyn.Dispose();
    HOperatorSet.DynThreshold(ho_ImageGray, ho_ImageMean, out ho_RegionDyn, 10, "dark");

    //================== 形态学 ==================
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_RegionDyn, out ho_ConnectedRegions);
    ho_SelectedRegions.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area", 
        "and", 10000, 9999990);

    ho_RegionClosing.Dispose();
    HOperatorSet.ClosingCircle(ho_SelectedRegions, out ho_RegionClosing, 10);
    ho_RegionFillUp.Dispose();
    HOperatorSet.FillUp(ho_RegionClosing, out ho_RegionFillUp);
    ho_RegionOpening.Dispose();
    HOperatorSet.OpeningCircle(ho_RegionFillUp, out ho_RegionOpening, 10);
    ho_RegionErosion.Dispose();
    HOperatorSet.ErosionCircle(ho_RegionOpening, out ho_RegionErosion, 100);

    ho_RegionIntersection.Dispose();
    HOperatorSet.Intersection(ho_RegionDyn, ho_RegionErosion, out ho_RegionIntersection
        );

    //================== 骨架 ==================
    ho_Skeleton.Dispose();
    HOperatorSet.Skeleton(ho_RegionIntersection, out ho_Skeleton);

    ho_Contours.Dispose();
    HOperatorSet.GenContoursSkeletonXld(ho_Skeleton, out ho_Contours, 1, "filter");

    ho_ContoursSplit.Dispose();
    HOperatorSet.SegmentContoursXld(ho_Contours, out ho_ContoursSplit, "lines", 5, 
        4, 2);

    //================== 轮廓筛选 ==================
    ho_SelectedContours1.Dispose();
    HOperatorSet.SelectContoursXld(ho_ContoursSplit, out ho_SelectedContours1, "contour_length", 
        15, 20000, -0.5, 0.5);

    ho_UnionContours.Dispose();
    HOperatorSet.UnionCollinearContoursXld(ho_SelectedContours1, out ho_UnionContours, 
        20, 2, 8, 0.2, "attr_keep");

    hv_RowBegin.Dispose();hv_ColBegin.Dispose();hv_RowEnd.Dispose();hv_ColEnd.Dispose();hv_Nr.Dispose();hv_Nc.Dispose();hv_Dist.Dispose();
    HOperatorSet.FitLineContourXld(ho_UnionContours, "tukey", -1, 0, 5, 2, out hv_RowBegin, 
        out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr, out hv_Nc, out hv_Dist);

    //================== 再筛长线 ==================
    ho_FittedLines.Dispose();
    HOperatorSet.GenEmptyObj(out ho_FittedLines);

    for (hv_Index=0; (int)hv_Index<=(int)((new HTuple(hv_RowBegin.TupleLength()))-1); hv_Index = (int)hv_Index + 1)
    {
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_Line.Dispose();
      HOperatorSet.GenContourPolygonXld(out ho_Line, ((hv_RowBegin.TupleSelect(hv_Index))).TupleConcat(
          hv_RowEnd.TupleSelect(hv_Index)), ((hv_ColBegin.TupleSelect(hv_Index))).TupleConcat(
          hv_ColEnd.TupleSelect(hv_Index)));
      }
      {
      HObject ExpTmpOutVar_0;
      HOperatorSet.ConcatObj(ho_FittedLines, ho_Line, out ExpTmpOutVar_0);
      ho_FittedLines.Dispose();
      ho_FittedLines = ExpTmpOutVar_0;
      }
    }

    ho_SelectedContours.Dispose();
    HOperatorSet.SelectContoursXld(ho_FittedLines, out ho_SelectedContours, "contour_length", 
        50, 99999, -0.5, 0.5);

    hv_RowBegin.Dispose();hv_ColBegin.Dispose();hv_RowEnd.Dispose();hv_ColEnd.Dispose();hv_Nr.Dispose();hv_Nc.Dispose();hv_Dist.Dispose();
    HOperatorSet.FitLineContourXld(ho_SelectedContours, "regression", -1, 0, 5, 2, 
        out hv_RowBegin, out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr, 
        out hv_Nc, out hv_Dist);

    hv_NumLines.Dispose();
    HOperatorSet.TupleLength(hv_RowBegin, out hv_NumLines);

    //================== 防空保护 ==================
    if ((int)(new HTuple(hv_NumLines.TupleEqual(0))) != 0)
    {
      hv_RotateAngle.Dispose();
      hv_RotateAngle = 0;
      hv_HomMat2D.Dispose();
      HOperatorSet.HomMat2dIdentity(out hv_HomMat2D);
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_HomMat2D_Rotate.Dispose();
      HOperatorSet.HomMat2dRotate(hv_HomMat2D, hv_RotateAngle.TupleRad(), hv_Width/2, 
          hv_Height/2, out hv_HomMat2D_Rotate);
      }
      ho_ImageRotated.Dispose();
      HOperatorSet.AffineTransImage(ho_Image, out ho_ImageRotated, hv_HomMat2D_Rotate, 
          "constant", "false");
      ho_ImageGauss.Dispose();
      ho_ImageGray.Dispose();
      ho_ImageMean.Dispose();
      ho_RegionDyn.Dispose();
      ho_ConnectedRegions.Dispose();
      ho_SelectedRegions.Dispose();
      ho_RegionClosing.Dispose();
      ho_RegionFillUp.Dispose();
      ho_RegionOpening.Dispose();
      ho_RegionErosion.Dispose();
      ho_RegionIntersection.Dispose();
      ho_Skeleton.Dispose();
      ho_Contours.Dispose();
      ho_ContoursSplit.Dispose();
      ho_SelectedContours1.Dispose();
      ho_UnionContours.Dispose();
      ho_FittedLines.Dispose();
      ho_Line.Dispose();

      hv_Width.Dispose();
      hv_Height.Dispose();
      hv_RowBegin.Dispose();
      hv_ColBegin.Dispose();
      hv_RowEnd.Dispose();
      hv_ColEnd.Dispose();
      hv_Nr.Dispose();
      hv_Nc.Dispose();
      hv_Dist.Dispose();
      hv_Index.Dispose();
      hv_NumLines.Dispose();
      hv_HomMat2D.Dispose();
      hv_HomMat2D_Rotate.Dispose();
      hv_AnglesDeg.Dispose();
      hv_i.Dispose();
      hv_AngleRad.Dispose();
      hv_Deg.Dispose();
      hv_BinSize.Dispose();
      hv_AnglesBinned.Dispose();
      hv_Sorted.Dispose();
      hv_UniqValues.Dispose();
      hv_MaxCount.Dispose();
      hv_ModeIndices.Dispose();
      hv_I.Dispose();
      hv_CurrentIndices.Dispose();
      hv_Count.Dispose();
      hv_SelectedOriginalValues.Dispose();
      hv_MedianAngle.Dispose();
      hv_Diff0.Dispose();
      hv_Diff90.Dispose();
      hv_TargetAngle.Dispose();

      return;
    }

    //================== 角度计算 ==================
    hv_AnglesDeg.Dispose();
    hv_AnglesDeg = new HTuple();

    HTuple end_val62 = hv_NumLines-1;
    HTuple step_val62 = 1;
    for (hv_i=0; hv_i.Continue(end_val62, step_val62); hv_i = hv_i.TupleAdd(step_val62))
    {
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_AngleRad.Dispose();
      HOperatorSet.AngleLx(hv_RowBegin.TupleSelect(hv_i), hv_ColBegin.TupleSelect(
          hv_i), hv_RowEnd.TupleSelect(hv_i), hv_ColEnd.TupleSelect(hv_i), out hv_AngleRad);
      }
      hv_Deg.Dispose();
      HOperatorSet.TupleDeg(hv_AngleRad, out hv_Deg);

      //无向直线归一化
      if ((int)(new HTuple(hv_Deg.TupleLess(0))) != 0)
      {
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_Deg = hv_Deg+180;
        hv_Deg.Dispose();
        hv_Deg = ExpTmpLocalVar_Deg;
        }
        }
      }

      if ((int)(new HTuple(hv_Deg.TupleGreater(90))) != 0)
      {
        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        {
        {
        HTuple 
          ExpTmpLocalVar_Deg = hv_Deg-180;
        hv_Deg.Dispose();
        hv_Deg = ExpTmpLocalVar_Deg;
        }
        }
      }

      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_AnglesDeg = hv_AnglesDeg.TupleConcat(
          hv_Deg);
      hv_AnglesDeg.Dispose();
      hv_AnglesDeg = ExpTmpLocalVar_AnglesDeg;
      }
      }
    }

    //================== 分箱众数 ==================
    hv_BinSize.Dispose();
    hv_BinSize = 1.0;
    hv_AnglesBinned.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_AnglesBinned = ((((hv_AnglesDeg/hv_BinSize)+0.5)).TupleFloor()
        )*hv_BinSize;
    }

    hv_Sorted.Dispose();
    HOperatorSet.TupleSort(hv_AnglesBinned, out hv_Sorted);
    hv_UniqValues.Dispose();
    HOperatorSet.TupleUniq(hv_Sorted, out hv_UniqValues);

    hv_MaxCount.Dispose();
    hv_MaxCount = 0;
    hv_ModeIndices.Dispose();
    hv_ModeIndices = new HTuple();

    for (hv_I=0; (int)hv_I<=(int)((new HTuple(hv_UniqValues.TupleLength()))-1); hv_I = (int)hv_I + 1)
    {
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_CurrentIndices.Dispose();
      HOperatorSet.TupleFind(hv_AnglesBinned, hv_UniqValues.TupleSelect(hv_I), out hv_CurrentIndices);
      }
      hv_Count.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_Count = new HTuple(hv_CurrentIndices.TupleLength()
          );
      }

      if ((int)(new HTuple(hv_Count.TupleGreater(hv_MaxCount))) != 0)
      {
        hv_MaxCount.Dispose();
        hv_MaxCount = new HTuple(hv_Count);
        hv_ModeIndices.Dispose();
        hv_ModeIndices = new HTuple(hv_CurrentIndices);
      }
    }

    //================== 提取稳定角 ==================
    hv_SelectedOriginalValues.Dispose();
    HOperatorSet.TupleSelect(hv_AnglesDeg, hv_ModeIndices, out hv_SelectedOriginalValues);
    hv_MedianAngle.Dispose();
    HOperatorSet.TupleMedian(hv_SelectedOriginalValues, out hv_MedianAngle);

    //================== 主方向匹配 ==================
    //================== 一步最小旋转（替换全部Rotate逻辑） ==================

    //1. 先把角度归一到 [-90, 90]
    if ((int)(new HTuple(hv_MedianAngle.TupleGreater(90))) != 0)
    {
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_MedianAngle = hv_MedianAngle-180;
      hv_MedianAngle.Dispose();
      hv_MedianAngle = ExpTmpLocalVar_MedianAngle;
      }
      }
    }
    else if ((int)(new HTuple(hv_MedianAngle.TupleLess(-90))) != 0)
    {
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_MedianAngle = hv_MedianAngle+180;
      hv_MedianAngle.Dispose();
      hv_MedianAngle = ExpTmpLocalVar_MedianAngle;
      }
      }
    }

    //2. 计算到两个标准方向的距离（0° / 90°）
    hv_Diff0.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Diff0 = ((hv_MedianAngle-0)).TupleAbs()
        ;
    }
    hv_Diff90.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Diff90 = ((hv_MedianAngle-90)).TupleAbs()
        ;
    }

    //3. 选最近目标方向
    if ((int)(new HTuple(hv_Diff0.TupleLess(hv_Diff90))) != 0)
    {
      hv_TargetAngle.Dispose();
      hv_TargetAngle = 0;
    }
    else
    {
      hv_TargetAngle.Dispose();
      hv_TargetAngle = 90;
    }

    //4. 一步得到旋转角
    hv_RotateAngle.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_RotateAngle = hv_TargetAngle-hv_MedianAngle;
    }

    //5. ? 工业45°约束（只保留这一层）
    if ((int)(new HTuple(hv_RotateAngle.TupleGreater(45))) != 0)
    {
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_RotateAngle = hv_RotateAngle-90;
      hv_RotateAngle.Dispose();
      hv_RotateAngle = ExpTmpLocalVar_RotateAngle;
      }
      }
    }
    else if ((int)(new HTuple(hv_RotateAngle.TupleLess(-45))) != 0)
    {
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_RotateAngle = hv_RotateAngle+90;
      hv_RotateAngle.Dispose();
      hv_RotateAngle = ExpTmpLocalVar_RotateAngle;
      }
      }
    }
    hv_HomMat2D.Dispose();
    HOperatorSet.HomMat2dIdentity(out hv_HomMat2D);

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_HomMat2D_Rotate.Dispose();
    HOperatorSet.HomMat2dRotate(hv_HomMat2D, hv_RotateAngle.TupleRad(), hv_Width/2, 
        hv_Height/2, out hv_HomMat2D_Rotate);
    }

    ho_ImageRotated.Dispose();
    HOperatorSet.AffineTransImage(ho_Image, out ho_ImageRotated, hv_HomMat2D_Rotate, 
        "constant", "false");


    ho_ImageGauss.Dispose();
    ho_ImageGray.Dispose();
    ho_ImageMean.Dispose();
    ho_RegionDyn.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_SelectedRegions.Dispose();
    ho_RegionClosing.Dispose();
    ho_RegionFillUp.Dispose();
    ho_RegionOpening.Dispose();
    ho_RegionErosion.Dispose();
    ho_RegionIntersection.Dispose();
    ho_Skeleton.Dispose();
    ho_Contours.Dispose();
    ho_ContoursSplit.Dispose();
    ho_SelectedContours1.Dispose();
    ho_UnionContours.Dispose();
    ho_FittedLines.Dispose();
    ho_Line.Dispose();

    hv_Width.Dispose();
    hv_Height.Dispose();
    hv_RowBegin.Dispose();
    hv_ColBegin.Dispose();
    hv_RowEnd.Dispose();
    hv_ColEnd.Dispose();
    hv_Nr.Dispose();
    hv_Nc.Dispose();
    hv_Dist.Dispose();
    hv_Index.Dispose();
    hv_NumLines.Dispose();
    hv_HomMat2D.Dispose();
    hv_HomMat2D_Rotate.Dispose();
    hv_AnglesDeg.Dispose();
    hv_i.Dispose();
    hv_AngleRad.Dispose();
    hv_Deg.Dispose();
    hv_BinSize.Dispose();
    hv_AnglesBinned.Dispose();
    hv_Sorted.Dispose();
    hv_UniqValues.Dispose();
    hv_MaxCount.Dispose();
    hv_ModeIndices.Dispose();
    hv_I.Dispose();
    hv_CurrentIndices.Dispose();
    hv_Count.Dispose();
    hv_SelectedOriginalValues.Dispose();
    hv_MedianAngle.Dispose();
    hv_Diff0.Dispose();
    hv_Diff90.Dispose();
    hv_TargetAngle.Dispose();

    return;
  }

  public void Separation_wafer_image (HObject ho_wafer_image, HObject ho_maoci_wangge, 
      HObject ho_chuli_wangge, HObject ho_biankuang, HObject ho_biankuang_hengxian, 
      HObject ho_biankuang_shuxian, out HObject ho_neibu_image, out HObject ho_waibu_image)
  {



    // Local iconic variables 

    HObject ho_suoxiao_biankuang, ho_jiacu_biankuang;
    HObject ho_StructElement, ho_RegionExpanded, ho_neibu_region;
    HObject ho_waibu_region;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_neibu_image);
    HOperatorSet.GenEmptyObj(out ho_waibu_image);
    HOperatorSet.GenEmptyObj(out ho_suoxiao_biankuang);
    HOperatorSet.GenEmptyObj(out ho_jiacu_biankuang);
    HOperatorSet.GenEmptyObj(out ho_StructElement);
    HOperatorSet.GenEmptyObj(out ho_RegionExpanded);
    HOperatorSet.GenEmptyObj(out ho_neibu_region);
    HOperatorSet.GenEmptyObj(out ho_waibu_region);




    ho_suoxiao_biankuang.Dispose();
    HOperatorSet.ErosionCircle(ho_biankuang, out ho_suoxiao_biankuang, 2.5);
    ho_neibu_image.Dispose();
    HOperatorSet.ReduceDomain(ho_wafer_image, ho_suoxiao_biankuang, out ho_neibu_image
        );
    ho_jiacu_biankuang.Dispose();
    HOperatorSet.DilationCircle(ho_biankuang, out ho_jiacu_biankuang, 1.5);
    //进行一次单方向的膨胀
    ho_StructElement.Dispose();
    HOperatorSet.GenRectangle1(out ho_StructElement, 0, 0, 1, 1);
    ho_RegionExpanded.Dispose();
    HOperatorSet.Dilation2(ho_jiacu_biankuang, ho_StructElement, out ho_RegionExpanded, 
        1, 1, 1);


    ho_neibu_region.Dispose();
    HOperatorSet.Union2(ho_RegionExpanded, ho_maoci_wangge, out ho_neibu_region);
    ho_waibu_region.Dispose();
    HOperatorSet.Difference(ho_wafer_image, ho_neibu_region, out ho_waibu_region);
    ho_waibu_image.Dispose();
    HOperatorSet.ReduceDomain(ho_wafer_image, ho_waibu_region, out ho_waibu_image
        );


    ho_suoxiao_biankuang.Dispose();
    ho_jiacu_biankuang.Dispose();
    ho_StructElement.Dispose();
    ho_RegionExpanded.Dispose();
    ho_neibu_region.Dispose();
    ho_waibu_region.Dispose();


    return;
  }

  public void show_line (HObject ho_Image, HObject ho_SelectedContours, out HObject ho_XLD_line, 
      HTuple hv_RowBegin, HTuple hv_ColBegin, HTuple hv_RowEnd, HTuple hv_ColEnd)
  {




    // Stack for temporary objects 
    HObject[] OTemp = new HObject[20];

    // Local iconic variables 

    HObject ho_LineXLD=null, ho_GenLinesXLD=null;

    // Local control variables 

    HTuple hv_NumLines = new HTuple(), hv_line_array = new HTuple();
    HTuple hv_i = new HTuple(), hv_r1 = new HTuple(), hv_c1 = new HTuple();
    HTuple hv_r2 = new HTuple(), hv_c2 = new HTuple(), hv_Length = new HTuple();
    HTuple hv_Angle = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_XLD_line);
    HOperatorSet.GenEmptyObj(out ho_LineXLD);
    HOperatorSet.GenEmptyObj(out ho_GenLinesXLD);
    //统计直线数量
    hv_NumLines.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_NumLines = new HTuple(hv_RowBegin.TupleLength()
        );
    }

    //创建一个空窗口或使用现有窗口
    //关闭窗口更新，以提高代码执行速度
    //dev_update_off ()
    //关闭当前打开的所有窗口
    if (HDevWindowStack.IsOpen())
    {
      //dev_close_window ()
    }

    //打开一个新的图形窗口，背景颜色为黑色，窗口句柄为 WindowHandle
    //dev_open_window (0, 0, 1280 / 2, 1024 / 2, 'black', WindowHandle)
    //设置显示的字体，字号为 16，字体为 mono，粗体，非斜体
    //set_display_font (WindowHandle, 16, 'mono', 'true', 'false')
    //在窗口中显示原始图像
    if (HDevWindowStack.IsOpen())
    {
      //dev_display (SelectedContours)
    }
    hv_line_array.Dispose();
    hv_line_array = new HTuple();
    //循环处理每条直线
    HTuple end_val17 = hv_NumLines-1;
    HTuple step_val17 = 1;
    for (hv_i=0; hv_i.Continue(end_val17, step_val17); hv_i = hv_i.TupleAdd(step_val17))
    {
      //获取当前直线的起点和终点
      hv_r1.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_r1 = hv_RowBegin.TupleSelect(
          hv_i);
      }
      hv_c1.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_c1 = hv_ColBegin.TupleSelect(
          hv_i);
      }
      hv_r2.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_r2 = hv_RowEnd.TupleSelect(
          hv_i);
      }
      hv_c2.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_c2 = hv_ColEnd.TupleSelect(
          hv_i);
      }

      //计算直线长度（可选）
      hv_Length.Dispose();
      HOperatorSet.DistancePp(hv_r1, hv_c1, hv_r2, hv_c2, out hv_Length);

      //计算直线角度（相对于水平轴，-pi/2 到 pi/2）
      hv_Angle.Dispose();
      HOperatorSet.AngleLx(hv_r1, hv_c1, hv_r2, hv_c2, out hv_Angle);

      //在图像上绘制直线（使用红色）
      if (HDevWindowStack.IsOpen())
      {
        HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
      }


      //也可以生成XLD轮廓并显示（可选）
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      ho_LineXLD.Dispose();
      HOperatorSet.GenContourPolygonXld(out ho_LineXLD, hv_r1.TupleConcat(hv_r2), 
          hv_c1.TupleConcat(hv_c2));
      }
      //disp_xld (LineXLD, WindowHandle)  * 如果不想用disp_line，可以用这个
      //可将所有直线轮廓收集到一个对象数组，例如使用 concat_obj
      if ((int)(new HTuple(hv_i.TupleEqual(0))) != 0)
      {
        ho_GenLinesXLD.Dispose();
        ho_GenLinesXLD = new HObject(ho_LineXLD);
      }
      else
      {
        {
        HObject ExpTmpOutVar_0;
        HOperatorSet.ConcatObj(ho_GenLinesXLD, ho_LineXLD, out ExpTmpOutVar_0);
        ho_GenLinesXLD.Dispose();
        ho_GenLinesXLD = ExpTmpOutVar_0;
        }
      }

    }

    //显示统计信息
    //disp_message (WindowHandle, 'Detected lines: ' + NumLines, 'window', 12, 12, 'black', 'true')

    ho_XLD_line.Dispose();
    ho_XLD_line = new HObject(ho_GenLinesXLD);



    ho_LineXLD.Dispose();
    ho_GenLinesXLD.Dispose();

    hv_NumLines.Dispose();
    hv_line_array.Dispose();
    hv_i.Dispose();
    hv_r1.Dispose();
    hv_c1.Dispose();
    hv_r2.Dispose();
    hv_c2.Dispose();
    hv_Length.Dispose();
    hv_Angle.Dispose();

    return;
  }

    public void shuxian_pingyi(HObject ho_Image, HObject ho_line_region, out HObject ho_line_region_duo,
        HTuple hv_kuan, HTuple hv_gao)
    {




        // Stack for temporary objects 
        HObject[] OTemp = new HObject[20];

        // Local iconic variables 

        HObject ho_Domain, ho_ConnectedShuxian, ho_FirstLine = null;
        HObject ho_LeftShiftedLine = null, ho_LastLine = null, ho_RightShiftedLine = null;

        // Local control variables 

        HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
        HTuple hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
        HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple();
        HTuple hv_Areas = new HTuple(), hv_Rows = new HTuple();
        HTuple hv_Columns = new HTuple(), hv_MinColumn = new HTuple();
        HTuple hv_MinIndices = new HTuple(), hv_min_col_now = new HTuple();
        HTuple hv_MaxColumn = new HTuple(), hv_MaxIndices = new HTuple();
        HTuple hv_max_col_now = new HTuple();
        // Initialize local and output iconic variables 
        HOperatorSet.GenEmptyObj(out ho_line_region_duo);
        HOperatorSet.GenEmptyObj(out ho_Domain);
        HOperatorSet.GenEmptyObj(out ho_ConnectedShuxian);
        HOperatorSet.GenEmptyObj(out ho_FirstLine);
        HOperatorSet.GenEmptyObj(out ho_LeftShiftedLine);
        HOperatorSet.GenEmptyObj(out ho_LastLine);
        HOperatorSet.GenEmptyObj(out ho_RightShiftedLine);
        hv_Width.Dispose(); hv_Height.Dispose();
        HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

        ho_Domain.Dispose();
        HOperatorSet.GetDomain(ho_Image, out ho_Domain);
        //获取区域的左上、右下坐标值
        hv_Row1.Dispose();
        HOperatorSet.RegionFeatures(ho_Domain, "row1", out hv_Row1);
        hv_Column1.Dispose();
        HOperatorSet.RegionFeatures(ho_Domain, "column1", out hv_Column1);
        hv_Row2.Dispose();
        HOperatorSet.RegionFeatures(ho_Domain, "row2", out hv_Row2);
        hv_Column2.Dispose();
        HOperatorSet.RegionFeatures(ho_Domain, "column2", out hv_Column2);

        ho_line_region_duo.Dispose();
        HOperatorSet.GenEmptyObj(out ho_line_region_duo);
        ho_ConnectedShuxian.Dispose();
        HOperatorSet.Connection(ho_line_region, out ho_ConnectedShuxian);
      

        {
            HObject ExpTmpOutVar_0;
            HOperatorSet.ConcatObj(ho_line_region_duo, ho_ConnectedShuxian, out ExpTmpOutVar_0
                );
            ho_line_region_duo.Dispose();
            ho_line_region_duo = ExpTmpOutVar_0;
        }

        //获取每个竖线的中心
        hv_Areas.Dispose(); hv_Rows.Dispose(); hv_Columns.Dispose();
        HOperatorSet.AreaCenter(ho_ConnectedShuxian, out hv_Areas, out hv_Rows, out hv_Columns);

        //找到最左边的竖线（第一根）
        hv_MinColumn.Dispose();
        HOperatorSet.TupleMin(hv_Columns, out hv_MinColumn);
        hv_MinIndices.Dispose();
        HOperatorSet.TupleFind(hv_Columns, hv_MinColumn, out hv_MinIndices);
        hv_min_col_now.Dispose();
        hv_min_col_now = new HTuple(hv_MinColumn);
        while ((int)(new HTuple((((hv_min_col_now - hv_Column1) + (3 * hv_kuan))).TupleGreater(
            0))) != 0)
        {
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                ho_FirstLine.Dispose();
                HOperatorSet.SelectObj(ho_line_region_duo, out ho_FirstLine, (hv_MinIndices.TupleSelect(
                    0)) + 1);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                ho_LeftShiftedLine.Dispose();
                HOperatorSet.MoveRegion(ho_FirstLine, out ho_LeftShiftedLine, 0, -((hv_Columns.TupleSelect(
                    (hv_MinIndices.TupleSelect(0)) + 1)) - (hv_Columns.TupleSelect(hv_MinIndices.TupleSelect(
                    0)))));
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                {
                    HTuple
                      ExpTmpLocalVar_min_col_now = hv_min_col_now - ((hv_Columns.TupleSelect(
                        1)) - (hv_Columns.TupleSelect(0)));
                    hv_min_col_now.Dispose();
                    hv_min_col_now = ExpTmpLocalVar_min_col_now;
                }
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConcatObj(ho_line_region_duo, ho_LeftShiftedLine, out ExpTmpOutVar_0
                    );
                ho_line_region_duo.Dispose();
                ho_line_region_duo = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.SortRegion(ho_line_region_duo, out ExpTmpOutVar_0, "first_point",
                    "true", "column");
                ho_line_region_duo.Dispose();
                ho_line_region_duo = ExpTmpOutVar_0;
            }
        }

        hv_Areas.Dispose(); hv_Rows.Dispose(); hv_Columns.Dispose();
        HOperatorSet.AreaCenter(ho_line_region_duo, out hv_Areas, out hv_Rows, out hv_Columns);

        //找到最右边的竖线（最后一根）
        hv_MaxColumn.Dispose();
        HOperatorSet.TupleMax(hv_Columns, out hv_MaxColumn);
        hv_MaxIndices.Dispose();
        HOperatorSet.TupleFind(hv_Columns, hv_MaxColumn, out hv_MaxIndices);
        hv_max_col_now.Dispose();
        hv_max_col_now = new HTuple(hv_MaxColumn);
        while ((int)(new HTuple((((hv_Column2 - hv_max_col_now) + (3 * hv_kuan))).TupleGreater(
            0))) != 0)
        {
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                ho_LastLine.Dispose();
                HOperatorSet.SelectObj(ho_line_region_duo, out ho_LastLine, (hv_MaxIndices.TupleSelect(
                    0)) + 1);
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                ho_RightShiftedLine.Dispose();
                HOperatorSet.MoveRegion(ho_LastLine, out ho_RightShiftedLine, 0, (hv_Columns.TupleSelect(
                    hv_MaxIndices.TupleSelect(0))) - (hv_Columns.TupleSelect((hv_MaxIndices.TupleSelect(
                    0)) - 1)));
            }
            using (HDevDisposeHelper dh = new HDevDisposeHelper())
            {
                {
                    HTuple
                      ExpTmpLocalVar_max_col_now = hv_max_col_now + ((hv_Columns.TupleSelect(
                        hv_MaxIndices.TupleSelect(0))) - (hv_Columns.TupleSelect((hv_MaxIndices.TupleSelect(
                        0)) - 1)));
                    hv_max_col_now.Dispose();
                    hv_max_col_now = ExpTmpLocalVar_max_col_now;
                }
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ConcatObj(ho_line_region_duo, ho_RightShiftedLine, out ExpTmpOutVar_0
                    );
                ho_line_region_duo.Dispose();
                ho_line_region_duo = ExpTmpOutVar_0;
            }
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.SortRegion(ho_line_region_duo, out ExpTmpOutVar_0, "first_point",
                    "true", "column");
                ho_line_region_duo.Dispose();
                ho_line_region_duo = ExpTmpOutVar_0;
            }

        }


        ho_Domain.Dispose();
        ho_ConnectedShuxian.Dispose();
        ho_FirstLine.Dispose();
        ho_LeftShiftedLine.Dispose();
        ho_LastLine.Dispose();
        ho_RightShiftedLine.Dispose();

        hv_Width.Dispose();
        hv_Height.Dispose();
        hv_Row1.Dispose();
        hv_Column1.Dispose();
        hv_Row2.Dispose();
        hv_Column2.Dispose();
        hv_Areas.Dispose();
        hv_Rows.Dispose();
        hv_Columns.Dispose();
        hv_MinColumn.Dispose();
        hv_MinIndices.Dispose();
        hv_min_col_now.Dispose();
        hv_MaxColumn.Dispose();
        hv_MaxIndices.Dispose();
        hv_max_col_now.Dispose();

        return;
    }

    //public void shuxian_pingyi(HObject ho_Image, HObject ho_line_region, out HObject ho_line_region_duo, HTuple hv_kuan, HTuple hv_gao)
    //{
    //    HObject ho_Domain = null, ho_ConnectedShuxian = null, ho_FirstLine = null, ho_LastLine = null, ho_ShiftedLine = null;
    //    HTuple hv_Width = new HTuple(), hv_Height = new HTuple(), hv_Row1 = new HTuple(), hv_Column1 = new HTuple();
    //    HTuple hv_Row2 = new HTuple(), hv_Column2 = new HTuple(), hv_Areas = new HTuple(), hv_Rows = new HTuple();
    //    HTuple hv_Cols = new HTuple(), hv_min_col_now = new HTuple(), hv_max_col_now = new HTuple(), hv_Num = new HTuple();

    //    HOperatorSet.GenEmptyObj(out ho_line_region_duo); HOperatorSet.GenEmptyObj(out ho_Domain);
    //    HOperatorSet.GenEmptyObj(out ho_ConnectedShuxian); HOperatorSet.GenEmptyObj(out ho_FirstLine);
    //    HOperatorSet.GenEmptyObj(out ho_LastLine); HOperatorSet.GenEmptyObj(out ho_ShiftedLine);

    //    try
    //    {
    //        HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
    //        HOperatorSet.GetDomain(ho_Image, out ho_Domain);
    //        HOperatorSet.RegionFeatures(ho_Domain, "column1", out hv_Column1);
    //        HOperatorSet.RegionFeatures(ho_Domain, "column2", out hv_Column2);

    //        HOperatorSet.Connection(ho_line_region, out ho_ConnectedShuxian);
    //        HOperatorSet.SortRegion(ho_ConnectedShuxian, out ho_line_region_duo, "first_point", "true", "column");

    //        HOperatorSet.AreaCenter(ho_line_region_duo, out hv_Areas, out hv_Rows, out hv_Cols);
    //        HOperatorSet.CountObj(ho_line_region_duo, out hv_Num);

    //        HTuple hv_Step = new HTuple(hv_kuan);
    //        if (hv_Num.I >= 2)
    //        {
    //            HTuple dist = hv_Cols.TupleSelect(hv_Num.I / 2) - hv_Cols.TupleSelect((hv_Num.I / 2) - 1);
    //            if (dist.D > 20) hv_Step = dist;
    //        }
    //        if (hv_Step.D < 20) hv_Step = 150;

    //        HOperatorSet.SelectObj(ho_line_region_duo, out ho_FirstLine, 1);
    //        hv_min_col_now = hv_Cols.TupleSelect(0);

    //        while ((int)(new HTuple(((hv_min_col_now - hv_Column1) + (3 * hv_Step)).TupleGreater(0))) != 0)
    //        {
    //            ho_ShiftedLine.Dispose();
    //            HOperatorSet.MoveRegion(ho_FirstLine, out ho_ShiftedLine, 0, -hv_Step); // 这里绝对不能再是-hv_kuan了！
    //            HObject tempConcat; HOperatorSet.ConcatObj(ho_ShiftedLine, ho_line_region_duo, out tempConcat);
    //            ho_line_region_duo.Dispose(); ho_line_region_duo = tempConcat;
    //            ho_FirstLine.Dispose(); ho_FirstLine = new HObject(ho_ShiftedLine);
    //            hv_min_col_now = hv_min_col_now - hv_Step;
    //        }

    //        HObject tempSorted;
    //        HOperatorSet.SortRegion(ho_line_region_duo, out tempSorted, "first_point", "true", "column");
    //        ho_line_region_duo.Dispose(); ho_line_region_duo = tempSorted;

    //        HOperatorSet.CountObj(ho_line_region_duo, out hv_Num);
    //        HOperatorSet.SelectObj(ho_line_region_duo, out ho_LastLine, hv_Num);
    //        HOperatorSet.AreaCenter(ho_LastLine, out hv_Areas, out hv_Rows, out hv_max_col_now);

    //        while ((int)(new HTuple(((hv_Column2 - hv_max_col_now) + (3 * hv_Step)).TupleGreater(0))) != 0)
    //        {
    //            ho_ShiftedLine.Dispose();
    //            HOperatorSet.MoveRegion(ho_LastLine, out ho_ShiftedLine, 0, hv_Step);
    //            HObject tempConcat; HOperatorSet.ConcatObj(ho_line_region_duo, ho_ShiftedLine, out tempConcat);
    //            ho_line_region_duo.Dispose(); ho_line_region_duo = tempConcat;
    //            ho_LastLine.Dispose(); ho_LastLine = new HObject(ho_ShiftedLine);
    //            hv_max_col_now = hv_max_col_now + hv_Step;
    //        }
    //    }
    //    finally
    //    {
    //        if (ho_Domain != null) ho_Domain.Dispose(); if (ho_ConnectedShuxian != null) ho_ConnectedShuxian.Dispose();
    //        if (ho_FirstLine != null) ho_FirstLine.Dispose(); if (ho_LastLine != null) ho_LastLine.Dispose();
    //        if (ho_ShiftedLine != null) ho_ShiftedLine.Dispose();
    //    }
    //}
    public void wafer_cut (HObject ho_image, HObject ho_shuxian_region, HObject ho_hengxian_region, 
      HObject ho_wafer_counter, out HObject ho_image_cut, HTuple hv_Flag_dark_counter)
  {




    // Local iconic variables 

    HObject ho_RegionUnion1=null, ho_RegionUnion2=null;
    HObject ho_RegionUnion=null, ho_ImageReduced=null, ho_Domain=null;
    HObject ho_RegionDilation=null, ho_RegionDifference=null;
    HObject ho_ImageReduced1=null;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_image_cut);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion1);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion2);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_ImageReduced);
    HOperatorSet.GenEmptyObj(out ho_Domain);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation);
    HOperatorSet.GenEmptyObj(out ho_RegionDifference);
    HOperatorSet.GenEmptyObj(out ho_ImageReduced1);


    if ((int)(new HTuple(hv_Flag_dark_counter.TupleEqual(1))) != 0)
    {


      ho_RegionUnion1.Dispose();
      HOperatorSet.Union1(ho_shuxian_region, out ho_RegionUnion1);
      ho_RegionUnion2.Dispose();
      HOperatorSet.Union1(ho_hengxian_region, out ho_RegionUnion2);
      ho_RegionUnion.Dispose();
      HOperatorSet.Union2(ho_RegionUnion1, ho_RegionUnion2, out ho_RegionUnion);
      ho_ImageReduced.Dispose();
      HOperatorSet.ReduceDomain(ho_image, ho_RegionUnion, out ho_ImageReduced);

      ho_Domain.Dispose();
      HOperatorSet.GetDomain(ho_ImageReduced, out ho_Domain);
      //dilation_rectangle1 (Domain, RegionDilation1, 1.5, 1.5)
      ho_RegionDilation.Dispose();
      HOperatorSet.DilationCircle(ho_Domain, out ho_RegionDilation, 2.5);

      ho_RegionDifference.Dispose();
      HOperatorSet.Difference(ho_image, ho_RegionDilation, out ho_RegionDifference
          );
      ho_image_cut.Dispose();
      HOperatorSet.ReduceDomain(ho_image, ho_RegionDifference, out ho_image_cut);
    }


    if ((int)(new HTuple(hv_Flag_dark_counter.TupleEqual(0))) != 0)
    {
      ho_RegionUnion1.Dispose();
      HOperatorSet.Union1(ho_shuxian_region, out ho_RegionUnion1);
      ho_RegionUnion2.Dispose();
      HOperatorSet.Union1(ho_hengxian_region, out ho_RegionUnion2);
      ho_RegionUnion.Dispose();
      HOperatorSet.Union2(ho_RegionUnion1, ho_RegionUnion2, out ho_RegionUnion);
      ho_ImageReduced.Dispose();
      HOperatorSet.ReduceDomain(ho_image, ho_RegionUnion, out ho_ImageReduced);

      ho_Domain.Dispose();
      HOperatorSet.GetDomain(ho_ImageReduced, out ho_Domain);
      //dilation_rectangle1 (Domain, RegionDilation1, 1.5, 1.5)
      ho_RegionDilation.Dispose();
      HOperatorSet.DilationCircle(ho_Domain, out ho_RegionDilation, 2.5);

      ho_RegionDifference.Dispose();
      HOperatorSet.Difference(ho_image, ho_RegionDilation, out ho_RegionDifference
          );

      ho_ImageReduced1.Dispose();
      HOperatorSet.ReduceDomain(ho_image, ho_wafer_counter, out ho_ImageReduced1);
      ho_image_cut.Dispose();
      HOperatorSet.ReduceDomain(ho_ImageReduced1, ho_RegionDifference, out ho_image_cut
          );



    }






    ho_RegionUnion1.Dispose();
    ho_RegionUnion2.Dispose();
    ho_RegionUnion.Dispose();
    ho_ImageReduced.Dispose();
    ho_Domain.Dispose();
    ho_RegionDilation.Dispose();
    ho_RegionDifference.Dispose();
    ho_ImageReduced1.Dispose();


    return;
  }

  public void Wafer_get (HObject ho_neibu_image, HObject ho_waibu_image, HObject ho_chuli_wangge, 
      HObject ho_biankuang, out HObject ho_neibu_wafer, out HObject ho_waibu_wafer, 
      out HObject ho_neibu_weichuli_wafer)
  {



    // Local iconic variables 

    HObject ho_RegionClosing, ho_ExpandedRegion;
    HObject ho_ExpandedRegion2, ho_goucao, ho_wafer_region;
    HObject ho_ConnectedRegions, ho_RegionUnion, ho_wafer_image;
    HObject ho_RegionDifference;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_neibu_wafer);
    HOperatorSet.GenEmptyObj(out ho_waibu_wafer);
    HOperatorSet.GenEmptyObj(out ho_neibu_weichuli_wafer);
    HOperatorSet.GenEmptyObj(out ho_RegionClosing);
    HOperatorSet.GenEmptyObj(out ho_ExpandedRegion);
    HOperatorSet.GenEmptyObj(out ho_ExpandedRegion2);
    HOperatorSet.GenEmptyObj(out ho_goucao);
    HOperatorSet.GenEmptyObj(out ho_wafer_region);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_wafer_image);
    HOperatorSet.GenEmptyObj(out ho_RegionDifference);
    ho_RegionClosing.Dispose();
    HOperatorSet.ClosingRectangle1(ho_biankuang, out ho_RegionClosing, 1, 4);
    ho_ExpandedRegion.Dispose();
    HOperatorSet.DilationRectangle1(ho_RegionClosing, out ho_ExpandedRegion, 2.5, 
        1);
    ho_ExpandedRegion2.Dispose();
    HOperatorSet.DilationRectangle1(ho_ExpandedRegion, out ho_ExpandedRegion2, 1, 
        2.5);
    ho_goucao.Dispose();
    HOperatorSet.ReduceDomain(ho_neibu_image, ho_ExpandedRegion2, out ho_goucao);
    ho_wafer_region.Dispose();
    HOperatorSet.Difference(ho_neibu_image, ho_ExpandedRegion2, out ho_wafer_region
        );
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_wafer_region, out ho_ConnectedRegions);
    //erosion_circle (ConnectedRegions, suoxiao_wafer_region, 1.25)
    ho_RegionUnion.Dispose();
    HOperatorSet.Union1(ho_ConnectedRegions, out ho_RegionUnion);
    ho_wafer_image.Dispose();
    HOperatorSet.ReduceDomain(ho_neibu_image, ho_RegionUnion, out ho_wafer_image);

    ho_neibu_wafer.Dispose();
    ho_neibu_wafer = new HObject(ho_wafer_image);
    ho_waibu_wafer.Dispose();
    ho_waibu_wafer = new HObject(ho_waibu_image);

    //获得neibu_weichuli_wafer
    ho_RegionDifference.Dispose();
    HOperatorSet.Difference(ho_neibu_image, ho_RegionClosing, out ho_RegionDifference
        );
    ho_neibu_weichuli_wafer.Dispose();
    HOperatorSet.ReduceDomain(ho_neibu_image, ho_RegionDifference, out ho_neibu_weichuli_wafer
        );

    //stop ()
    ho_RegionClosing.Dispose();
    ho_ExpandedRegion.Dispose();
    ho_ExpandedRegion2.Dispose();
    ho_goucao.Dispose();
    ho_wafer_region.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_RegionUnion.Dispose();
    ho_wafer_image.Dispose();
    ho_RegionDifference.Dispose();


    return;
  }

  public void Wafer_get_origin (HObject ho_Image, out HObject ho_Wafer_image)
  {



    // Local iconic variables 

    HObject ho_ConnectedRegions, ho_SelectedRegions;
    HObject ho_ImageReduced, ho_GrayImage, ho_ImageMean3, ho_RegionDynThresh2;
    HObject ho_ConnectedRegions8, ho_SelectedRegions3, ho_RegionFillUp1;
    HObject ho_RegionDilation1, ho_RegionOpening1, ho_MaxAreaRegion;
    HObject ho_ImageReduced2, ho_Edges, ho_SelectedEdges, ho_UnionEdges;
    HObject ho_Circle, ho_Circle_best, ho_RegionEdges, ho_RegionDynThresh;

    // Local control variables 

    HTuple hv_Area1 = new HTuple(), hv_Row4 = new HTuple();
    HTuple hv_Column2 = new HTuple(), hv_Indices = new HTuple();
    HTuple hv_Num = new HTuple(), hv_Row = new HTuple(), hv_Column = new HTuple();
    HTuple hv_Radius = new HTuple(), hv_StartPhi = new HTuple();
    HTuple hv_EndPhi = new HTuple(), hv_PointOrder = new HTuple();
    HTuple hv_N = new HTuple(), hv_DistSq = new HTuple(), hv_i = new HTuple();
    HTuple hv_dRow = new HTuple(), hv_dCol = new HTuple();
    HTuple hv_MinDistSq = new HTuple(), hv_MinIndexTuple = new HTuple();
    HTuple hv_MinIndex = new HTuple(), hv_bestRow = new HTuple();
    HTuple hv_bestCol = new HTuple(), hv_bestRadius = new HTuple();
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_Wafer_image);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
    HOperatorSet.GenEmptyObj(out ho_ImageReduced);
    HOperatorSet.GenEmptyObj(out ho_GrayImage);
    HOperatorSet.GenEmptyObj(out ho_ImageMean3);
    HOperatorSet.GenEmptyObj(out ho_RegionDynThresh2);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions8);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions3);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp1);
    HOperatorSet.GenEmptyObj(out ho_RegionDilation1);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening1);
    HOperatorSet.GenEmptyObj(out ho_MaxAreaRegion);
    HOperatorSet.GenEmptyObj(out ho_ImageReduced2);
    HOperatorSet.GenEmptyObj(out ho_Edges);
    HOperatorSet.GenEmptyObj(out ho_SelectedEdges);
    HOperatorSet.GenEmptyObj(out ho_UnionEdges);
    HOperatorSet.GenEmptyObj(out ho_Circle);
    HOperatorSet.GenEmptyObj(out ho_Circle_best);
    HOperatorSet.GenEmptyObj(out ho_RegionEdges);
    HOperatorSet.GenEmptyObj(out ho_RegionDynThresh);
    //*****************************************************************************
    //------------------- 图像预处理 -------------------
    //对图像进行高斯平滑处理，减少噪声，滤波器尺寸为 5
    //gauss_filter (Image, ImageGauss, 5)
    //将彩色图像转换为灰度图像，如果原图已经是灰度图，此步骤也不会报错
    //rgb1_to_gray (ImageGauss, ImageGray)
    //------------------- 自适应二值化 -------------------
    //对应 OpenCV 的 adaptiveThreshold
    //计算局部均值图像，掩膜尺寸为 15x15，对应 C++ 中的 BlockSize=15
    //mean_image (ImageGray, ImageMean, 15, 15)
    //动态阈值分割，提取比局部均值暗的区域（假设前景较暗），阈值偏移为 10
    //对应 C++ 中的 C=10 和 THRESH_BINARY_INV
    //dyn_threshold (ImageGray, ImageMean, RegionDyn, 5, 'dark')



    //处理一步
    //connection (RegionDyn, ConnectedRegions)
    //select_shape (ConnectedRegions, CircularRegions, 'circularity', 'and', 0.7, 1.0)
    //select_shape (ConnectedRegions, SelectedRegions, 'area', 'and', 100000, 9999990)
    //closing_circle (SelectedRegions, RegionClosing, 20)
    //fill_up (RegionClosing, RegionFillUp)
    //opening_circle (RegionFillUp, RegionOpening, 20)

    //reduce_domain (Image, RegionOpening, ImageReduced)
    //Wafer_image := ImageReduced
    //***************************************************************************
    ho_GrayImage.Dispose();
    HOperatorSet.Rgb1ToGray(ho_Image, out ho_GrayImage);
    ho_ImageMean3.Dispose();
    HOperatorSet.MeanImage(ho_GrayImage, out ho_ImageMean3, 9, 9);
    ho_RegionDynThresh2.Dispose();
    HOperatorSet.DynThreshold(ho_GrayImage, ho_ImageMean3, out ho_RegionDynThresh2, 
        5, "dark");
    //closing_circle (RegionDynThresh2, RegionClosing, 1)
    ho_ConnectedRegions8.Dispose();
    HOperatorSet.Connection(ho_RegionDynThresh2, out ho_ConnectedRegions8);
    ho_SelectedRegions3.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions8, out ho_SelectedRegions3, "area", 
        "and", 100000, 9999999);

    ho_RegionFillUp1.Dispose();
    HOperatorSet.FillUp(ho_SelectedRegions3, out ho_RegionFillUp1);
    ho_RegionDilation1.Dispose();
    HOperatorSet.DilationCircle(ho_RegionFillUp1, out ho_RegionDilation1, 10);
    ho_RegionOpening1.Dispose();
    HOperatorSet.OpeningCircle(ho_RegionDilation1, out ho_RegionOpening1, 50);

    hv_Area1.Dispose();hv_Row4.Dispose();hv_Column2.Dispose();
    HOperatorSet.AreaCenter(ho_RegionOpening1, out hv_Area1, out hv_Row4, out hv_Column2);

    hv_Indices.Dispose();
    HOperatorSet.TupleSortIndex(hv_Area1, out hv_Indices);
    hv_Num.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_Num = new HTuple(hv_Indices.TupleLength()
        );
    }
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_MaxAreaRegion.Dispose();
    HOperatorSet.SelectObj(ho_SelectedRegions3, out ho_MaxAreaRegion, (hv_Indices.TupleSelect(
        hv_Num-1))+1);
    }
    ho_ImageReduced2.Dispose();
    HOperatorSet.ReduceDomain(ho_GrayImage, ho_RegionDilation1, out ho_ImageReduced2
        );
    hv_Area1.Dispose();hv_Row4.Dispose();hv_Column2.Dispose();
    HOperatorSet.AreaCenter(ho_MaxAreaRegion, out hv_Area1, out hv_Row4, out hv_Column2);
    //***********************************************
    //2. 提取边缘（得到二值区域）
    ho_Edges.Dispose();
    HOperatorSet.EdgesSubPix(ho_ImageReduced2, out ho_Edges, "canny", 1.5, 20, 40);
    //*明确就是要一个圆
    ho_SelectedEdges.Dispose();
    HOperatorSet.SelectShapeXld(ho_Edges, out ho_SelectedEdges, "contlength", "and", 
        100, 20000);
    ho_UnionEdges.Dispose();
    HOperatorSet.UnionAdjacentContoursXld(ho_SelectedEdges, out ho_UnionEdges, 20, 
        20, "attr_keep");

    hv_Row.Dispose();hv_Column.Dispose();hv_Radius.Dispose();hv_StartPhi.Dispose();hv_EndPhi.Dispose();hv_PointOrder.Dispose();
    HOperatorSet.FitCircleContourXld(ho_UnionEdges, "atukey", -1, 0, 0, 5, 2.0, out hv_Row, 
        out hv_Column, out hv_Radius, out hv_StartPhi, out hv_EndPhi, out hv_PointOrder);

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Circle.Dispose();
    HOperatorSet.GenCircleContourXld(out ho_Circle, hv_Row, hv_Column, hv_Radius, 
        0, (new HTuple(360)).TupleRad(), "positive", 1);
    }

    //接下来的正常逻辑
    //我需要找到所有圆的圆心
    //找一个离之前的region最接近的一个
    //步骤 1.先得到所有圆的圆心和中心坐标  2.得到region的中心坐标  3.找一个最接近的

    //Row, Column,
    //计算每个圆心到已知点的距离平方（避免开方，提高效率）
    hv_N.Dispose();
    HOperatorSet.TupleLength(hv_Row, out hv_N);
    hv_DistSq.Dispose();
    hv_DistSq = new HTuple();
    HTuple end_val65 = hv_N-1;
    HTuple step_val65 = 1;
    for (hv_i=0; hv_i.Continue(end_val65, step_val65); hv_i = hv_i.TupleAdd(step_val65))
    {
      hv_dRow.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_dRow = (hv_Row.TupleSelect(
          hv_i))-hv_Row4;
      }
      hv_dCol.Dispose();
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      hv_dCol = (hv_Column.TupleSelect(
          hv_i))-hv_Column2;
      }
      using (HDevDisposeHelper dh = new HDevDisposeHelper())
      {
      {
      HTuple 
        ExpTmpLocalVar_DistSq = hv_DistSq.TupleConcat(
          (hv_dRow*hv_dRow)+(hv_dCol*hv_dCol));
      hv_DistSq.Dispose();
      hv_DistSq = ExpTmpLocalVar_DistSq;
      }
      }
    }

    //方法：先找最小值，再找最小值的索引
    hv_MinDistSq.Dispose();
    HOperatorSet.TupleMin(hv_DistSq, out hv_MinDistSq);
    hv_MinIndexTuple.Dispose();
    HOperatorSet.TupleFind(hv_DistSq, hv_MinDistSq, out hv_MinIndexTuple);
    //取第一个匹配的索引（如果有多个最小值，取第一个）
    hv_MinIndex.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_MinIndex = hv_MinIndexTuple.TupleSelect(
        0);
    }

    //取出最近圆的参数
    hv_bestRow.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_bestRow = hv_Row.TupleSelect(
        hv_MinIndex);
    }
    hv_bestCol.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_bestCol = hv_Column.TupleSelect(
        hv_MinIndex);
    }
    hv_bestRadius.Dispose();
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    hv_bestRadius = hv_Radius.TupleSelect(
        hv_MinIndex);
    }

    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_Circle_best.Dispose();
    HOperatorSet.GenCircleContourXld(out ho_Circle_best, hv_bestRow, hv_bestCol, 
        hv_bestRadius, 0, (new HTuple(360)).TupleRad(), "positive", 1);
    }

    ho_RegionEdges.Dispose();
    HOperatorSet.GenRegionContourXld(ho_Circle_best, out ho_RegionEdges, "filled");
    ho_ImageReduced.Dispose();
    HOperatorSet.ReduceDomain(ho_Image, ho_RegionEdges, out ho_ImageReduced);
    ho_RegionDynThresh.Dispose();
    HOperatorSet.DynThreshold(ho_ImageReduced, ho_ImageMean3, out ho_RegionDynThresh, 
        5, "dark");
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_RegionDynThresh, out ho_ConnectedRegions);
    ho_SelectedRegions.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area", 
        "and", 150000, 9999999);




    ho_Wafer_image.Dispose();
    ho_Wafer_image = new HObject(ho_ImageReduced);
    //对于有切边的还需要另外有一些步骤
    //gen_rectangle2 (ROI_0, 1491.08, 461.276, rad(-90.2728), 616.806, 179.754)

    //difference (RegionEdges, ROI_0, model)

    //reduce_domain (Image, model, ImageReduced1)
    //使用inspect_shape_model辅助检查参数 (4为金字塔层级，30为对比度)
    //inspect_shape_model (ImageReduced1, ShapeModelImages, ShapeModelRegions, 4, 30)
    if (HDevWindowStack.IsOpen())
    {
      //dev_display (ShapeModelRegions)
    }

    //创建形状模型
    //create_shape_model (ImageReduced1, 'auto', 0, rad(360), 'auto', 'auto', 'use_polarity', 'auto', 'auto', ModelID)

    //获取模板轮廓用于可视化
    //get_shape_model_contours (ModelContours, ModelID, 1)

    //find_shape_model (Image, ModelID, 0, rad(360), 0.7, 1, 0.5, 'least_squares', 0, 0.9, Row, Column, Angle, Score)

    //创建仿射变换矩阵，将未旋转的ROI变换到匹配到的位置
    //hom_mat2d_identity (HomMat2DIdentity)
    //hom_mat2d_translate (HomMat2DIdentity, Row, Column, HomMat2DTranslate)
    //hom_mat2d_rotate (HomMat2DTranslate, Angle, Row, Column, HomMat2D)

    //应用仿射变换，得到在新的晶圆图上的对应区域
    //affine_trans_region (model, RegionAffineTrans, HomMat2D, 'nearest_neighbor')

    // stop(...); only in hdevelop

    //模板匹配步骤


    ho_ConnectedRegions.Dispose();
    ho_SelectedRegions.Dispose();
    ho_ImageReduced.Dispose();
    ho_GrayImage.Dispose();
    ho_ImageMean3.Dispose();
    ho_RegionDynThresh2.Dispose();
    ho_ConnectedRegions8.Dispose();
    ho_SelectedRegions3.Dispose();
    ho_RegionFillUp1.Dispose();
    ho_RegionDilation1.Dispose();
    ho_RegionOpening1.Dispose();
    ho_MaxAreaRegion.Dispose();
    ho_ImageReduced2.Dispose();
    ho_Edges.Dispose();
    ho_SelectedEdges.Dispose();
    ho_UnionEdges.Dispose();
    ho_Circle.Dispose();
    ho_Circle_best.Dispose();
    ho_RegionEdges.Dispose();
    ho_RegionDynThresh.Dispose();

    hv_Area1.Dispose();
    hv_Row4.Dispose();
    hv_Column2.Dispose();
    hv_Indices.Dispose();
    hv_Num.Dispose();
    hv_Row.Dispose();
    hv_Column.Dispose();
    hv_Radius.Dispose();
    hv_StartPhi.Dispose();
    hv_EndPhi.Dispose();
    hv_PointOrder.Dispose();
    hv_N.Dispose();
    hv_DistSq.Dispose();
    hv_i.Dispose();
    hv_dRow.Dispose();
    hv_dCol.Dispose();
    hv_MinDistSq.Dispose();
    hv_MinIndexTuple.Dispose();
    hv_MinIndex.Dispose();
    hv_bestRow.Dispose();
    hv_bestCol.Dispose();
    hv_bestRadius.Dispose();

    return;
  }

  public void Wafer_get_simple (HObject ho_goucao, HObject ho_image, out HObject ho_wafer, 
      HTuple hv_kuan, HTuple hv_gao)
  {

    // Local iconic variables 

    HObject ho_RegionFillUp, ho_ImageReduced, ho_wafer_region;
    HObject ho_ConnectedRegions, ho_SelectedRegions, ho_RegionUnion;
    HObject ho_RegionErosion, ho_ImageReduced1, ho_ImageMean;
    HObject ho_RegionDynThresh, ho_RegionOpening;
    // Initialize local and output iconic variables 
    HOperatorSet.GenEmptyObj(out ho_wafer);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
    HOperatorSet.GenEmptyObj(out ho_ImageReduced);
    HOperatorSet.GenEmptyObj(out ho_wafer_region);
    HOperatorSet.GenEmptyObj(out ho_ConnectedRegions);
    HOperatorSet.GenEmptyObj(out ho_SelectedRegions);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_RegionErosion);
    HOperatorSet.GenEmptyObj(out ho_ImageReduced1);
    HOperatorSet.GenEmptyObj(out ho_ImageMean);
    HOperatorSet.GenEmptyObj(out ho_RegionDynThresh);
    HOperatorSet.GenEmptyObj(out ho_RegionOpening);
    ho_RegionFillUp.Dispose();
    HOperatorSet.FillUp(ho_goucao, out ho_RegionFillUp);
    ho_ImageReduced.Dispose();
    HOperatorSet.ReduceDomain(ho_image, ho_RegionFillUp, out ho_ImageReduced);

    ho_wafer_region.Dispose();
    HOperatorSet.Difference(ho_ImageReduced, ho_goucao, out ho_wafer_region);
    ho_ConnectedRegions.Dispose();
    HOperatorSet.Connection(ho_wafer_region, out ho_ConnectedRegions);
    using (HDevDisposeHelper dh = new HDevDisposeHelper())
    {
    ho_SelectedRegions.Dispose();
    HOperatorSet.SelectShape(ho_ConnectedRegions, out ho_SelectedRegions, "area", 
        "and", (0.5*hv_gao)*hv_kuan, 99999);
    }
    ho_RegionUnion.Dispose();
    HOperatorSet.Union1(ho_SelectedRegions, out ho_RegionUnion);
    ho_RegionErosion.Dispose();
    HOperatorSet.ErosionCircle(ho_RegionUnion, out ho_RegionErosion, 2);
    ho_ImageReduced1.Dispose();
    HOperatorSet.ReduceDomain(ho_image, ho_RegionErosion, out ho_ImageReduced1);




    ho_ImageMean.Dispose();
    HOperatorSet.MeanImage(ho_ImageReduced1, out ho_ImageMean, 41, 41);
    ho_RegionDynThresh.Dispose();
    HOperatorSet.DynThreshold(ho_ImageReduced1, ho_ImageMean, out ho_RegionDynThresh, 
        5, "dark");

    ho_RegionOpening.Dispose();
    HOperatorSet.OpeningRectangle1(ho_RegionDynThresh, out ho_RegionOpening, 3, 3);


    // stop(...); only in hdevelop
    ho_RegionFillUp.Dispose();
    ho_ImageReduced.Dispose();
    ho_wafer_region.Dispose();
    ho_ConnectedRegions.Dispose();
    ho_SelectedRegions.Dispose();
    ho_RegionUnion.Dispose();
    ho_RegionErosion.Dispose();
    ho_ImageReduced1.Dispose();
    ho_ImageMean.Dispose();
    ho_RegionDynThresh.Dispose();
    ho_RegionOpening.Dispose();


    return;
  }

#if !NO_EXPORT_MAIN
  // Main procedure 
 public void RunInspection(HObject ho_Image, out HObject ho_Wafer_bg, out HObject ho_Good, out HObject ho_Bad, out HTuple hv_kuan, out HTuple hv_gao, out HTuple hv_data_col_row)
  {


    // Local iconic variables 

    HObject ho_ImageCropped_Circle, ho_ImageResult;
    HObject ho_ImageRotated, ho_SelectedContours, ho_Wafer_image2_region;
    HObject ho_Wafer_image2, ho_RegionFillUp, ho_ImageMean1;
    HObject ho_RegionDynThresh, ho_original_shuxian_region;
    HObject ho_original_hengxian_region, ho_shuxian_region_connect;
    HObject ho_hengxian_region_connect, ho_weichuli_line_region1;
    HObject ho_weichuli_line_xld, ho_weichuli_line_region2;
    HObject ho_weichuli_line_xld2, ho_hengxian_region=null;
    HObject ho_shuxian_region=null, ho_hengxian_region_short;
    HObject ho_shuxian_region_short, ho_hengxian_region_long;
    HObject ho_shuxian_region_long, ho_shuxian_region_duo, ho_hengxian_region_duo;
    HObject ho_circle_counter, ho_RegionBorder, ho_shuxian_region_1;
    HObject ho_hengxian_region_1, ho_RegionUnion, ho_RegionUnion4;
    HObject ho_goucao=null, ho_wafer_counter, ho_image_cut;
    HObject ho_rectangle_wafer, ho_defect_region;

    // Local control variables 

    HTuple hv_Flag_dark_counter = new HTuple();
    HTuple hv_ImageFile = new HTuple(), hv_Width = new HTuple();
    HTuple hv_Height = new HTuple(), hv_T0 = new HTuple();
        HTuple hv_RotateAngle = new HTuple();
        HTuple hv_Min = new HTuple();

        HOperatorSet.GenEmptyObj(out ho_Wafer_bg);
        HOperatorSet.GenEmptyObj(out ho_Good);
        HOperatorSet.GenEmptyObj(out ho_Bad);
        // 如果报错说没赋值，可以在这里 new HTuple()
        // Initialize local and output iconic variables 

    HOperatorSet.GenEmptyObj(out ho_ImageCropped_Circle);
    HOperatorSet.GenEmptyObj(out ho_ImageResult);
    HOperatorSet.GenEmptyObj(out ho_ImageRotated);
    HOperatorSet.GenEmptyObj(out ho_SelectedContours);
    HOperatorSet.GenEmptyObj(out ho_Wafer_image2_region);
    HOperatorSet.GenEmptyObj(out ho_Wafer_image2);
    HOperatorSet.GenEmptyObj(out ho_RegionFillUp);
    HOperatorSet.GenEmptyObj(out ho_ImageMean1);
    HOperatorSet.GenEmptyObj(out ho_RegionDynThresh);
    HOperatorSet.GenEmptyObj(out ho_original_shuxian_region);
    HOperatorSet.GenEmptyObj(out ho_original_hengxian_region);
    HOperatorSet.GenEmptyObj(out ho_shuxian_region_connect);
    HOperatorSet.GenEmptyObj(out ho_hengxian_region_connect);
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_region1);
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_xld);
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_region2);
    HOperatorSet.GenEmptyObj(out ho_weichuli_line_xld2);
    HOperatorSet.GenEmptyObj(out ho_hengxian_region);
    HOperatorSet.GenEmptyObj(out ho_shuxian_region);
    HOperatorSet.GenEmptyObj(out ho_hengxian_region_short);
    HOperatorSet.GenEmptyObj(out ho_shuxian_region_short);
    HOperatorSet.GenEmptyObj(out ho_hengxian_region_long);
    HOperatorSet.GenEmptyObj(out ho_shuxian_region_long);
    HOperatorSet.GenEmptyObj(out ho_shuxian_region_duo);
    HOperatorSet.GenEmptyObj(out ho_hengxian_region_duo);
    HOperatorSet.GenEmptyObj(out ho_circle_counter);
    HOperatorSet.GenEmptyObj(out ho_RegionBorder);
    HOperatorSet.GenEmptyObj(out ho_shuxian_region_1);
    HOperatorSet.GenEmptyObj(out ho_hengxian_region_1);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion);
    HOperatorSet.GenEmptyObj(out ho_RegionUnion4);
    HOperatorSet.GenEmptyObj(out ho_goucao);
    HOperatorSet.GenEmptyObj(out ho_wafer_counter);
    HOperatorSet.GenEmptyObj(out ho_image_cut);
    HOperatorSet.GenEmptyObj(out ho_rectangle_wafer);
    HOperatorSet.GenEmptyObj(out ho_defect_region);
    //--------------------------------------------------------------------------------
    //程序名称：find_line_intersection.hdev
    //功能：检测最黑直线并计算交点
    //--------------------------------------------------------------------------------
    //有无黑色边框符号标志位
    hv_Flag_dark_counter.Dispose();
    hv_Flag_dark_counter = 0;
    //1. 初始化与图像读取
    dev_update_off();
    if (HDevWindowStack.IsOpen())
    {
      HOperatorSet.CloseWindow(HDevWindowStack.Pop());
    }

      
        //********************************************
        ho_ImageCropped_Circle.Dispose();
    get_wafer(ho_Image, out ho_ImageCropped_Circle);

    ho_ImageResult.Dispose();
    Mean_normalization_processing_Image(ho_ImageCropped_Circle, out ho_ImageResult
        );


    //********************************************



    //read_image (Image, ImageFile)
    hv_Width.Dispose();hv_Height.Dispose();
    HOperatorSet.GetImageSize(ho_ImageResult, out hv_Width, out hv_Height);

    hv_T0.Dispose();
    HOperatorSet.CountSeconds(out hv_T0);
    //Image_rectify (ImageResult, ImageRectified)
    //Wafer_get_origin (ImageRectified, Wafer_image)


    //1.5 图像旋转

    ho_ImageRotated.Dispose();ho_SelectedContours.Dispose();hv_RotateAngle.Dispose();
    Rotate_image_new(ho_ImageResult, out ho_ImageRotated, out ho_SelectedContours, 
        out hv_RotateAngle);
    //去掉 ImageRotated的黑边
    //Determine region of interest
    //MinContrast := 25
    //Radius := 10
    //find_rectification_grid (ImageRotated, Wafer_image2_region, MinContrast, Radius)
    //reduce_domain (ImageRotated, Wafer_image2_region, Wafer_image2)
    ho_Wafer_image2_region.Dispose();
    HOperatorSet.Threshold(ho_ImageRotated, out ho_Wafer_image2_region, 1, 255);
    ho_RegionFillUp.Dispose();
    HOperatorSet.FillUp(ho_Wafer_image2_region, out ho_RegionFillUp);
    ho_Wafer_image2.Dispose();
    HOperatorSet.ReduceDomain(ho_ImageRotated, ho_RegionFillUp, out ho_Wafer_image2
        );


    //Rotate_image (Image, Image_rotate, Height, Width)
    //

    //Wafer_get_origin (ImageRotated, Wafer_image2)



    ho_ImageMean1.Dispose();
    HOperatorSet.MeanImage(ho_Wafer_image2, out ho_ImageMean1, 31, 31);
    ho_RegionDynThresh.Dispose();
    HOperatorSet.DynThreshold(ho_Wafer_image2, ho_ImageMean1, out ho_RegionDynThresh, 
        5, "dark");




    //*************************************
    //closing_circle(  , RegionClosing, 5.5)




    //************************************
    //*得到长宽坐标

    //**得到宽
 
    get_kuan_gao(ho_Wafer_image2, out hv_kuan, out hv_gao);
    //*******************************

    ho_original_shuxian_region.Dispose();ho_original_hengxian_region.Dispose();hv_Min.Dispose();
    remove_dark_biankuang(ho_Wafer_image2, ho_RegionDynThresh, out ho_original_shuxian_region, 
        out ho_original_hengxian_region, hv_gao, hv_kuan, hv_Flag_dark_counter, out hv_Min);

    ho_shuxian_region_connect.Dispose();ho_hengxian_region_connect.Dispose();
    original_biankuang_connect(ho_Wafer_image2, ho_original_shuxian_region, ho_original_hengxian_region, 
        out ho_shuxian_region_connect, out ho_hengxian_region_connect, hv_kuan, hv_gao);

    ho_weichuli_line_region1.Dispose();ho_weichuli_line_xld.Dispose();
    counter_connect(ho_shuxian_region_connect, out ho_weichuli_line_region1, out ho_weichuli_line_xld, 
        hv_Width, hv_Height, hv_Min, hv_kuan, hv_gao);

    //area_center (RegionIntersection2, Area1, Row3, Column1)
    //hom_mat2d_identity (HomMat2D)
    //hom_mat2d_rotate (HomMat2D, rad(-90), Row3, Column1, HomMat2DRotate)

    //affine_trans_region (RegionIntersection2, RegionAffineTrans, HomMat2DRotate, 'constant')

    //counter_connect (RegionAffineTrans, weichuli_line_region2, weichuli_line_xld2, Width, Height, Min, kuan4, gao4)
    ho_weichuli_line_region2.Dispose();ho_weichuli_line_xld2.Dispose();
    counter_connect1(ho_hengxian_region_connect, out ho_weichuli_line_region2, out ho_weichuli_line_xld2, 
        hv_Width, hv_Height, hv_Min, hv_kuan, hv_gao);

    //*****************************************************************
    //********************************************************************
    ho_hengxian_region.Dispose();
    ho_hengxian_region = new HObject(ho_weichuli_line_region2);
    ho_shuxian_region.Dispose();
    ho_shuxian_region = new HObject(ho_weichuli_line_region1);
    //竖线先进行一步旋转操作
    //region_rotate (shuxian_region, region_rotate, rotate_row, rotate_col)
    //union1 (region_rotate, region_rotate)
    //get_region_runs (region_rotate, Row1, ColumnBegin, ColumnEnd)
    //tuple_min (ColumnBegin, Min)
    //counter_connect1 (region_rotate, weichuli_line_region1, weichuli_line_xld, Width, Height, Min, kuan2, gao2)
    //shuxian_region := weichuli_line_region1


    ho_hengxian_region_short.Dispose();
    line_clean(ho_Wafer_image2, ho_hengxian_region, out ho_hengxian_region_short, 
        hv_kuan, hv_gao);
    ho_shuxian_region_short.Dispose();
    line_clean(ho_Wafer_image2, ho_shuxian_region, out ho_shuxian_region_short, hv_kuan, 
        hv_gao);

    ho_hengxian_region_long.Dispose();
    line_enable_long_heng(ho_hengxian_region_short, out ho_hengxian_region_long, 
        hv_kuan, hv_gao);
    ho_shuxian_region_long.Dispose();
    line_enable_long_shu(ho_shuxian_region_short, out ho_shuxian_region_long, hv_kuan, 
        hv_gao);


    //***********************************************************************
    //*************************************************************************
    //横线膨胀，竖线膨胀
    ho_shuxian_region_duo.Dispose();
    shuxian_pingyi(ho_Wafer_image2, ho_shuxian_region_long, out ho_shuxian_region_duo, 
        hv_kuan, hv_gao);
    ho_hengxian_region_duo.Dispose();
    hengxian_pingyi(ho_Wafer_image2, ho_hengxian_region_long, out ho_hengxian_region_duo, 
        hv_kuan, hv_gao);

    //*****************************************************
    //把圆找出来，然后切割
    ho_circle_counter.Dispose();
    get_circle_counter(ho_Wafer_image2, out ho_circle_counter, hv_kuan, hv_gao);

    ho_RegionBorder.Dispose();
    HOperatorSet.Boundary(ho_circle_counter, out ho_RegionBorder, "inner");
    ho_shuxian_region_1.Dispose();
    HOperatorSet.Intersection(ho_circle_counter, ho_shuxian_region_duo, out ho_shuxian_region_1
        );
    ho_hengxian_region_1.Dispose();
    HOperatorSet.Intersection(ho_circle_counter, ho_hengxian_region_duo, out ho_hengxian_region_1
        );
    ho_RegionUnion.Dispose();
    HOperatorSet.Union2(ho_shuxian_region_1, ho_hengxian_region_1, out ho_RegionUnion
        );
    ho_RegionUnion4.Dispose();
    HOperatorSet.Union2(ho_RegionUnion, ho_RegionBorder, out ho_RegionUnion4);
    ho_goucao.Dispose();
    ho_goucao = new HObject(ho_RegionUnion4);
    //*****************************************************
    //获得内部芯片
    ho_wafer_counter.Dispose();
    get_wafer_counter(ho_Wafer_image2, ho_original_shuxian_region, ho_original_hengxian_region, 
        out ho_wafer_counter, hv_Flag_dark_counter);

    ho_image_cut.Dispose();
    wafer_cut(ho_Wafer_image2, ho_shuxian_region_duo, ho_hengxian_region_duo, ho_wafer_counter, 
        out ho_image_cut, hv_Flag_dark_counter);


    ho_rectangle_wafer.Dispose();
    get_rectangle_chip(ho_Wafer_image2, ho_image_cut, ho_shuxian_region_duo, ho_hengxian_region_duo, 
        ho_goucao, ho_wafer_counter, out ho_rectangle_wafer, hv_Flag_dark_counter);


    //Wafer_get_simple (goucao, Wafer_image2, wafer, kuan, gao)



    //*************************************************
    //内部芯片墨点确定
    ho_defect_region.Dispose();
    get_defect(ho_Wafer_image2, ho_rectangle_wafer, out ho_defect_region);




    //*******************************************************
    //数据的可视化
    //Data_visualization_no_counter(ho_Wafer_image2, ho_rectangle_wafer, ho_defect_region
    //    );


    //***************************************************


    //数据导出

    Get_row_col(ho_rectangle_wafer, ho_defect_region, ho_shuxian_region_duo, ho_hengxian_region_duo, 
        hv_kuan, hv_gao, out hv_data_col_row);

        // 赋值给外部参数
        ho_Wafer_bg.Dispose();
        ho_Wafer_bg = new HObject(ho_Wafer_image2);

        ho_Bad.Dispose();
        ho_Bad = new HObject(ho_defect_region);

        // 计算好芯片 (总芯片 减去 坏芯片)
        ho_Good.Dispose();
        HOperatorSet.Difference(ho_rectangle_wafer, ho_defect_region, out ho_Good);

     
    ho_ImageCropped_Circle.Dispose();
    ho_ImageResult.Dispose();
    ho_ImageRotated.Dispose();
    ho_SelectedContours.Dispose();
    ho_Wafer_image2_region.Dispose();
    ho_Wafer_image2.Dispose();
    ho_RegionFillUp.Dispose();
    ho_ImageMean1.Dispose();
    ho_RegionDynThresh.Dispose();
    ho_original_shuxian_region.Dispose();
    ho_original_hengxian_region.Dispose();
    ho_shuxian_region_connect.Dispose();
    ho_hengxian_region_connect.Dispose();
    ho_weichuli_line_region1.Dispose();
    ho_weichuli_line_xld.Dispose();
    ho_weichuli_line_region2.Dispose();
    ho_weichuli_line_xld2.Dispose();
    ho_hengxian_region.Dispose();
    ho_shuxian_region.Dispose();
    ho_hengxian_region_short.Dispose();
    ho_shuxian_region_short.Dispose();
    ho_hengxian_region_long.Dispose();
    ho_shuxian_region_long.Dispose();
    ho_shuxian_region_duo.Dispose();
    ho_hengxian_region_duo.Dispose();
    ho_circle_counter.Dispose();
    ho_RegionBorder.Dispose();
    ho_shuxian_region_1.Dispose();
    ho_hengxian_region_1.Dispose();
    ho_RegionUnion.Dispose();
    ho_RegionUnion4.Dispose();
    ho_goucao.Dispose();
    ho_wafer_counter.Dispose();
    ho_image_cut.Dispose();
    ho_rectangle_wafer.Dispose();
    ho_defect_region.Dispose();

    hv_Flag_dark_counter.Dispose();
    hv_ImageFile.Dispose();
    hv_Width.Dispose();
    hv_Height.Dispose();
    hv_T0.Dispose();
    hv_RotateAngle.Dispose();
   
    hv_Min.Dispose();
   

  }

}
#endif