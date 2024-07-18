using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using BISTel.PeakPerformance.Client.CommonLibrary;
using FarPoint.Win.Spread;
using ColumnWidthChangedEventArgs = FarPoint.Win.Spread.ColumnWidthChangedEventArgs;
using ColumnWidthChangedEventHandler = FarPoint.Win.Spread.ColumnWidthChangedEventHandler;
using BISTel.PeakPerformance.Client.BISTelControl;
using BISTel.eSPC.Custom.Page.Common.Controls;

namespace BISTel.eSPC.Custom.Page.Common
{
    [Serializable]
    public class SpreadFilterCustom : MarshalByRefObject
    {
        private BSpread _spread;
        private FarPoint.Win.Spread.FpSpread _spreadFilter = new FpSpread();
        private float _orgHeight = 0;

        private string _WidthUpdate = "";
        private StringBuilder sCaption = new StringBuilder();
        private Point tPoint = new Point();
        private bool isCellClick;

        private CellVerticalAlignment _VerticalAlignment;
        private FarPoint.Win.Spread.ScrollBarPolicy _VerticalScroll;

        public EventHandler ResetCustomControlsLayout;

        Dictionary<int, FilterData> filtersString = new Dictionary<int, FilterData>();
        Dictionary<int, FilterData> filtersNumber = new Dictionary<int, FilterData>();
        Dictionary<int, FilterData> filtersDate = new Dictionary<int, FilterData>();
        Dictionary<int, FilterBoxCustom> filterByEachColumn = new Dictionary<int, FilterBoxCustom>(); //김범준 추가, Filter_Detail에 사용

        private bool _ReserveVisible = false;

        private bool _RowIncreament = false;
        private bool _isCaseSensitive = true;

        //private ToolTip _ToolTip;
        private WaterMarkToolTip _ToolTip;

        private string sData = "";

        private FarPoint.Win.Spread.SheetView fpSpread1_Sheet1;

        public bool PauseEvent;

        public override object InitializeLifetimeService()
        {
            return null;
        }

        public SpreadFilterCustom(BSpread spread)
        {
            _spread = spread;

            //_ToolTip = new ToolTip();
            _ToolTip = new WaterMarkToolTip();

            fpSpread1_Sheet1 = new SheetView();

            _spread.LeftChange += new FarPoint.Win.Spread.LeftChangeEventHandler(_spread_LeftChange);
            _spread.KeyUp += new KeyEventHandler(_spread_KeyUp);
            _spread.CellClick += new CellClickEventHandler(_spread_CellClick);

            _spreadFilter.LeftChange += new LeftChangeEventHandler(_spreadFilter_LeftChange);

            _spreadFilter.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] { fpSpread1_Sheet1 });

            _spreadFilter.CellClick += new CellClickEventHandler(_spreadFilter_CellClick);

            _spreadFilter.Visible = false;

            _spreadFilter.ActiveSheet.Rows.Default.Resizable = false;

            _spreadFilter.ColumnWidthChanged += new ColumnWidthChangedEventHandler(_spreadFilter_ColumnWidthChanged);

            _spreadFilter.Change += new ChangeEventHandler(_spreadFilter_Change);

            _spreadFilter.KeyUp += new KeyEventHandler(_spreadFilter_KeyUp);

            _spreadFilter.MouseEnter += new EventHandler(_spreadFilter_MouseEnter);
            _spreadFilter.MouseMove += new MouseEventHandler(_spreadFilter_MouseMove);

            _spread.ColumnWidthChanged += new ColumnWidthChangedEventHandler(_spread_ColumnWidthChanged);

            _spread.Resize += new EventHandler(_spread_Resize);


            _spreadFilter.EnterCell += new EnterCellEventHandler(_spreadFilter_EnterCell);
            _spreadFilter.LeaveCell += new LeaveCellEventHandler(_spreadFilter_LeaveCell);
            _spreadFilter.EditModeOn += new EventHandler(CallFilterBox);
            //_spreadFilter.LostFocus += new EventHandler(_spreadFilter_LostFocus);
            //_spreadFilter.GotFocus += new EventHandler(_spreadFilter_GotFocus);

            //Mapping Key Definition
            InputMap im;

            im = _spreadFilter.GetInputMap(FarPoint.Win.Spread.InputMapMode.WhenFocused);

            im.Put(new Keystroke(Keys.Enter, Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);
            im.Put(new Keystroke(Keys.F2, Keys.None), FarPoint.Win.Spread.SpreadActions.StartEditing);

            var im2 = _spreadFilter.GetInputMap(InputMapMode.WhenAncestorOfFocused);
            im2.Put(new Keystroke(Keys.Enter, Keys.None), FarPoint.Win.Spread.SpreadActions.MoveToNextRow);

            _spreadFilter.EditModeReplace = true;

            var cm = new ContextMenu();
            cm.MenuItems.Add("Clear All Filter", new EventHandler(FilterClearEvent));

            _spreadFilter.ContextMenu = cm;

            MakeCaption();

            try
            {
                if (Configuration.getInstance().CaseSensitive == false)
                    _isCaseSensitive = false;
            }
            catch { }
        }

        void _spreadFilter_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.X == tPoint.X && e.Y == tPoint.Y) return;

            tPoint = _spreadFilter.PointToScreen(new Point(e.X, e.Y));
            _ToolTip.point = tPoint;
        }

        private void MakeCaption()
        {
            sCaption.Clear();
            sCaption.AppendLine("%  : Like ");
            sCaption.AppendLine("Usage: % String ");
            sCaption.AppendLine("     : Datetime Type can not be compared exactly because a decimal point. Please use the '~' Filter");
            sCaption.AppendLine("Ex: % Person ==> Result:aPerson,aPersonb,Personb ");
            sCaption.AppendLine();

            sCaption.AppendLine("^  : Not Like ");
            sCaption.AppendLine("Usage: ^ String ");
            sCaption.AppendLine("     : Datetime Type can not be compared exactly because a decimal point. Please use the '~' Filter");
            sCaption.AppendLine("Ex: ^ Person ==> Result:Man,Woman,People ");
            sCaption.AppendLine();

            sCaption.AppendLine("=  : Equal           ");
            sCaption.AppendLine("Usage:= String or Number ");
            sCaption.AppendLine("     : Datetime Type can not be compared exactly because a decimal point. Please use the '~' Filter");
            sCaption.AppendLine("Ex: = Person ==> Result:Person ");
            sCaption.AppendLine();

            sCaption.AppendLine(">  : More than       ");
            sCaption.AppendLine("Usage:> Number or Datetime ");
            sCaption.AppendLine("Ex: > 5 ==> Result:6,7,8 ");
            sCaption.AppendLine();

            sCaption.AppendLine(">= : More than equal ");
            sCaption.AppendLine("Usage:>= Number or Datetime ");
            sCaption.AppendLine("Ex: >= 5 ==> Result:5,6,7,8 ");
            sCaption.AppendLine();

            sCaption.AppendLine("<  : Less than       ");
            sCaption.AppendLine("Usage:< Number or Datetime ");
            sCaption.AppendLine("Ex: < 5 ==> Result:1,2,3,4 ");
            sCaption.AppendLine();

            sCaption.AppendLine("<= : Less than equal ");
            sCaption.AppendLine("Usage:<= Number or Datetime ");
            sCaption.AppendLine("Ex: <= 5 ==> Result:1,2,3,4,5 ");
            sCaption.AppendLine();

            sCaption.AppendLine("~  : Between         ");
            sCaption.AppendLine("Usage:Number1 ~ Number2 or Datetime1 ~ Datetime2");
            sCaption.AppendLine("Ex: 1 ~ 5 ==> Result:1,2,3,4,5 ");
            sCaption.AppendLine();
        }


        public void Dispose()
        {
            try
            {
                _spread.LeftChange -= _spread_LeftChange;
                _spread.KeyUp -= _spread_KeyUp;
                _spread.CellClick -= _spread_CellClick;

                _spreadFilter.LeftChange -= _spreadFilter_LeftChange;

                // _spreadFilter.Sheets.AddRange(new FarPoint.Win.Spread.SheetView[] { fpSpread1_Sheet1 });

                _spreadFilter.CellClick -= _spreadFilter_CellClick;

                _spreadFilter.Visible = false;

                _spreadFilter.ColumnWidthChanged -= _spreadFilter_ColumnWidthChanged;

                _spreadFilter.Change -= _spreadFilter_Change;

                _spreadFilter.KeyUp -= _spreadFilter_KeyUp;

                _spreadFilter.MouseEnter -= _spreadFilter_MouseEnter;
                _spreadFilter.MouseMove -= _spreadFilter_MouseMove;

                _spread.ColumnWidthChanged -= _spread_ColumnWidthChanged;
                _spread.ActiveSheet.ColumnChanged -= ActiveSheet_ColumnChanged;
                _spread.Resize -= _spread_Resize;


                _spreadFilter.EnterCell -= _spreadFilter_EnterCell;
                _spreadFilter.LeaveCell -= _spreadFilter_LeaveCell;

                _spread = null;

                if (fpSpread1_Sheet1 != null)
                    fpSpread1_Sheet1.Dispose();
                fpSpread1_Sheet1 = null;

                _spreadFilter.Dispose();
                _spreadFilter = null;

                _ToolTip.RemoveAll();
                _ToolTip.Dispose();
                _ToolTip = null;

                sCaption.Clear();
            }
            catch (Exception) { }
        }

        void _spreadFilter_MouseEnter(object sender, EventArgs e)
        {
            if (isCellClick)
            {
                isCellClick = false;
                return;
            }

            _ToolTip.Active = true;
            //_ToolTip.IsDraw = false;
            SetTooltip(e);
        }

        private void SetTooltip(EventArgs e)
        {
            //var p = CalculateLocationOfToolTip(x, y, size);
            //_ToolTip.Show(sCaption, _spreadFilter, p.X, p.Y, Int32.MaxValue);
            _ToolTip.SetToolTip(_spreadFilter, sCaption.ToString());
            _ToolTip.AutoPopDelay = 20000;
        }

        #region ---- 크기, 위치 계산 ------------------------------------------
        ///// <summary>
        ///// ToolTip(Annotation)의 크기를 계산한다.
        ///// </summary>
        ///// <param name="tipText"></param>
        ///// <returns></returns>
        //private Size CalculateSizeOfToolTip(string tipText)
        //{
        //    string[] tips = tipText.Replace("\r\n", "^").Split('^');
        //    int maxLength = 0;

        //    for (int i = 0; i < tips.Length; i++)
        //    {
        //        if (i == 0)
        //        {
        //            maxLength = tips[i].Length;
        //        }
        //        else
        //        {
        //            int valLength = tips[i].Length;
        //            if (valLength > maxLength)
        //            {
        //                maxLength = valLength;
        //            }
        //        }
        //    }

        //    return new Size(maxLength * 6 - 5, tips.Length * 11 + 5);
        //}

        ///// <summary>
        ///// Annotation의 위치를 계산한다.
        ///// 차트를 4등분해서 그리는 위치를 찾는다.
        ///// 1 | 2
        ///// ------
        ///// 3 | 4
        ///// </summary>
        ///// <param name="x">마우스 클릭 x좌표</param>
        ///// <param name="y">마우스 클릭 y좌표</param>
        ///// <param name="annoOfSize">annotation의 크기</param>
        ///// <returns></returns>
        //private Point CalculateLocationOfToolTip(int x, int y, Size annoOfSize)
        //{
        //    int centerX = _spreadFilter.Width / 2;
        //    int centerY = _spreadFilter.Height / 2;

        //    Point p = new Point(x, y);

        //    if (centerX >= x && centerY >= y) // 1영역 : 그냥 마우스 클릭 위치에..
        //    {
        //    }
        //    else if (centerX <= x && centerY >= y) // 2 영역 : 마우스 클릭이 anno의 왼쪽 위 모서리가 된다.
        //        p.X = x - annoOfSize.Width;

        //    else if (centerX >= x && centerY <= y) // 3 영역 : 마우스 클릭위치의 anno의 오른쪽 아래 모서리
        //        p.Y = y - annoOfSize.Height;

        //    else // 4 영역 : 마우스 클릭위치의 anno의 왼쪽 아래 모서리
        //    {
        //        p.X = x - annoOfSize.Width;
        //        p.Y = y - annoOfSize.Height;
        //    }

        //    int chkDiff = _spreadFilter.Height - (annoOfSize.Height + p.Y);
        //    if (chkDiff < 0)
        //    {
        //        p.Y += chkDiff;
        //    }

        //    p = AnnotationInSpread(annoOfSize, p);

        //    return p;
        //}

        ///// <summary>
        ///// Annotation의 위치를 계산한다.
        ///// 차트를 4등분해서 그리는 위치를 찾았으나 그래도 제대로 맞춰지지 않은 상태이다.
        ///// 해당 로직을 수행하여 최대한 화면에 더 보여 줄 수 있도록 수정.
        ///// </summary>
        ///// <param name="x"></param>
        ///// <param name="y"></param>
        ///// <param name="size"></param>
        ///// <param name="p"></param>
        ///// <returns></returns>
        //private Point AnnotationInSpread(Size size, Point p) //int x, int y, 
        //{
        //    if (size.Width + p.X > _spread.Right)
        //        p.X = p.X - (p.X + size.Width - _spread.Right);

        //    if (p.X < 0)
        //        p.X = 5;

        //    if (size.Height + p.Y > _spread.Bottom)
        //        p.Y = p.Y + (size.Height - _spread.Bottom);

        //    if (p.Y < 0)
        //        p.Y = 5;

        //    return p;
        //}
        #endregion


        void _spreadFilter_GotFocus(object sender, EventArgs e)
        {
            int iRow = _spreadFilter.ActiveSheet.ActiveRowIndex;
            int iCol = _spreadFilter.ActiveSheet.ActiveColumnIndex;
            if (iRow < 0 || iCol < 0)
                return;
            sData = _spreadFilter.ActiveSheet.GetText(iRow, iCol);
            Console.WriteLine("GetFocus Local: [" + sData + "]  " + DateTime.Now.ToString());

        }

        void _spreadFilter_LostFocus(object sender, EventArgs e)
        {
            int iRow = _spreadFilter.ActiveSheet.ActiveRowIndex;
            int iCol = _spreadFilter.ActiveSheet.ActiveColumnIndex;
            if (iRow < 0 || iCol < 0)
                return;
            string sLocalData = _spreadFilter.ActiveSheet.GetText(iRow, iCol);
            Console.WriteLine("LostFocus Local: [" + sLocalData + "]  " + DateTime.Now.ToString());

            if (!sData.Equals(sLocalData))
                this.ExecuteFilter(_spread.isFilterDetailOn);

        }

        void _spreadFilter_LeaveCell(object sender, LeaveCellEventArgs e)
        {
            string sLocalData = _spreadFilter.ActiveSheet.GetText(e.Row, e.Column);
            Console.WriteLine("LeaveCell Local: [" + sLocalData + "]  " + DateTime.Now.ToString());
            if (!sData.Equals(sLocalData))
                this.ExecuteFilter(_spread.isFilterDetailOn);
        }

        void _spreadFilter_EnterCell(object sender, EnterCellEventArgs e)
        {
            sData = _spreadFilter.ActiveSheet.GetText(e.Row, e.Column);
            Console.WriteLine("EnterCell Local: [" + sData + "]  " + DateTime.Now.ToString());
        }
        
        private void CallFilterBox(object sender, EventArgs e)
        {
            //사용되고 있는 필터가 Detail이 아니라면 실행하지 않기
            if (_spread.isFilterDetailOn == false)
                return;

            //1. 필터 박스를 호출하는 컬럼 번호를 확인
            int col = _spreadFilter.ActiveSheet.ActiveColumnIndex;

            //2. 필터값 입력하는 창을 호출
            FilterBox filterForm = null;
            if (filterByEachColumn.ContainsKey(col) == true) //기존에 입력된 컬럼이면 기존 필터값을 불러오고,
            {
                filterForm = filterByEachColumn[col];
            }
            else//빈 필터값을 가진 컬럼이면 새로 불러온다
            {
                filterForm = new FilterBox(_spread, col);
                filterForm.Title = "Filter (" + _spread.ActiveSheet.Columns[col].CellType + ") : " + _spread.GetHeaderName(col);
            }
            //이 컬럼의 필터가 에러발 발생했었던 컬럼이라면 다시 리셋해준다.
            if (_spreadFilter.ActiveSheet.Cells[0, col].Value + "" == "Error")
            {
                _spreadFilter.ActiveSheet.Cells[0, col].Value = "";
                _spreadFilter.ActiveSheet.Cells[0, col].ResetBackColor();
            }
            filterForm.ShowDialog();

            //2-1. 필터창에서 바뀐게 없으면 이후를 실행 할 필요 없다.
            if (filterForm.filterChanged == false)
            {
                _spreadFilter.EditMode = false;
                return;
            }
            
            //2-2. 필터창에서 바뀐건 있는데, 존재하던 필터 정보가 삭제된 것이라면
            if (filterForm.filterChanged == true&& (filterForm.insertedSearchKeyword.Count==0 || filterForm.insertedSearchKeyword[0].Trim()==""))
            {
                _spreadFilter.ActiveSheet.Cells[0, col].Text = ""; //필터 기준을 보여주는 필터 셀의 내용을 삭제해주고
                _spreadFilter.EditMode = false;
                filterByEachColumn.Remove(col); //컬럼에 기록된 기존의 필터 내용을 삭제한다
                ExecuteFilter(_spread.isFilterDetailOn);
                return;//이후는 실행 불필요
            }

            //3. 필터 셀에, 사용자가 입력한 필터 값을 보여준다
            _spreadFilter.ActiveSheet.Cells[0, col].Text = filterForm.insertedFilterShownForUser;

            //4. 클릭된 필터 셀의 커서는 다시 닫아준다.
            _spreadFilter.EditMode = false;

            //5. 이미 필터가 추가된 적 있던 컬럼이라면, 기존의 필터 정보는 지워준다
            if( filterByEachColumn.ContainsKey(col))
                filterByEachColumn.Remove(col);

            //6. 필터 정보를 추가한다
            filterByEachColumn.Add(col, (FilterBoxCustom)filterForm);

            //7. 필터 실행
            ExecuteFilter(_spread.isFilterDetailOn);
        }

        private void FilterClearEvent(object sender, EventArgs e)
        {
            MenuItem mi = (MenuItem)sender;

            if (mi.Text == "Clear All Filter")
            {
                filterByEachColumn.Clear();
                for (int i = 0; i < _spreadFilter.ActiveSheet.ColumnCount; i++)
                    _spreadFilter.ActiveSheet.Cells[0, i].Text = "";

                ExecuteFilter(_spread.isFilterDetailOn);
            }

        }


        void _spread_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 38)
            {
                try
                {
                    if (!_spreadFilter.Visible)
                        return;
                    if (_spread.ActiveSheet.ActiveRowIndex == 0)
                    {
                        _spreadFilter.ActiveSheet.SetActiveCell(0, _spread.ActiveSheet.ActiveColumnIndex);
                        _spreadFilter.Focus();
                        //_spread.ActiveSheet.SetActiveCell(0, 0);
                        //_spread.ActiveSheet.RemoveSelection(0, 0, 1, 1);
                    }
                }
                catch (Exception)
                {
                }
            }

        }

        void _spreadFilter_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 40)
            {
                try
                {
                    _spread.ActiveSheet.SetActiveCell(0, _spreadFilter.ActiveSheet.ActiveColumnIndex);
                    _spread.Focus();
                }
                catch (Exception)
                {


                }
            }
            else if (e.KeyValue == 13)
            {
                int iRow = _spreadFilter.ActiveSheet.ActiveRowIndex;
                int iCol = _spreadFilter.ActiveSheet.ActiveColumnIndex;
                if (iRow < 0 || iCol < 0)
                    return;
                string sLocalData = _spreadFilter.ActiveSheet.GetText(iRow, iCol);
                Console.WriteLine("EnterKey Local: [" + sLocalData + "]  " + DateTime.Now.ToString());

                if (!sData.Equals(sLocalData))
                {
                    this.ExecuteFilter(_spread.isFilterDetailOn);
                    sData = sLocalData;
                }

            }
        }

        #region Public
        public void TempVisible(bool visible)
        {
            if (visible == false && _spreadFilter.Visible)
            {
                _spread.ActiveSheet.ColumnHeader.RowCount--;
            }
            else if (visible && _spreadFilter.Visible)
            {
                _spread.ActiveSheet.ColumnHeader.RowCount++;
            }

        }
        public bool Visible
        {
            get
            {
                if (_spreadFilter != null && _spreadFilter.Visible)
                    return true;
                else
                {
                    return false;
                }
            }
            set
            {
                if (value)
                {

                    FilterVisibleAction();
                }
                else if (_spreadFilter.Visible)
                {
                    sData = "";

                    _spread.ActiveSheet.ColumnHeader.Rows.Count--;
                    //_spread.ActiveSheet.ColumnHeader.Rows.Get(0).Height = _orgHeight;
                    _spread.ActiveSheet.ColumnHeader.Rows.Get(_spread.ActiveSheet.ColumnHeader.Rows.Count - 1).VerticalAlignment = _VerticalAlignment;
                    _spread.VerticalScrollBarPolicy = _VerticalScroll;

                    if(_spread.isFilterDetailOn == false) { 
                        if (filtersString.Count > 0 || filtersNumber.Count > 0 || filtersDate.Count > 0)
                        {
                            for (int i = 0; i < _spreadFilter.ActiveSheet.ColumnCount; i++)
                            {
                                _spreadFilter.ActiveSheet.Cells[0, i].Value = "";
                            }
                            ExecuteFilter(_spread.isFilterDetailOn);
                        }
                    }
                }


                _spreadFilter.Visible = value;

            }

        }

        private void FilterVisibleAction()
        {
            _spread.ActiveSheet.ColumnChanged -= ActiveSheet_ColumnChanged;
            _spread.ActiveSheet.ColumnChanged += new FarPoint.Win.Spread.SheetViewEventHandler(ActiveSheet_ColumnChanged);

            _spread.Parent.Controls.Add(_spreadFilter);

            _spreadFilter.BringToFront();

            if (_spreadFilter.Visible == false)
            {
                //COMMON-1942, Column의 Label이 변경되지 않도록 하기
                ArrayList alColumnLabelTemp = new ArrayList();
                int columnCount = _spread.ActiveSheet.Columns.Count;
                int columnIndex = 0;

                foreach (Column c in _spread.ActiveSheet.Columns)
                {
                    alColumnLabelTemp.Add(c.Label);
                }

                _spread.ActiveSheet.ColumnHeader.Rows.Count++;
                _RowIncreament = true;

                foreach (Column c in _spread.ActiveSheet.Columns)
                {
                    c.Label = alColumnLabelTemp[columnIndex].ToString();
                    columnIndex++;
                }

                InitColumnHeader();
                _VerticalAlignment = _spread.ActiveSheet.ColumnHeader.Rows.Get(_spread.ActiveSheet.ColumnHeader.Rows.Count - 1).VerticalAlignment;
                _spread.ActiveSheet.ColumnHeader.Rows.Get(_spread.ActiveSheet.ColumnHeader.Rows.Count - 1).
                    VerticalAlignment = CellVerticalAlignment.Top;

                _VerticalScroll = _spread.VerticalScrollBarPolicy;
                _spread.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.Always;
            }
        }


        public void InitColumnHeader()
        {
            //            _orgHeight = _spread.ActiveSheet.ColumnHeader.Rows.Get(0).Height;


            FilterColumnInit();
        }
        public void SetColumnFreeze(int col)
        {
            if (_spreadFilter != null && _spreadFilter.ActiveSheet != null)
            {
                _spreadFilter.ActiveSheet.FrozenColumnCount = col;
            }
        }
        public string GetFilterText(int col)
        {
            if(_spreadFilter.ActiveSheet.RowCount>0)
            {
                if(_spreadFilter.ActiveSheet.ColumnCount>col)
                {
                    return _spreadFilter.ActiveSheet.GetText(0, col);
                }
            }
            else
            {
                return "";
            }
            return "";
        }
        #endregion

        #region Operator

        #region double
        private bool MoreThanEqual(double filterValue, double spreadValue)
        {
            return filterValue <= spreadValue;
        }
        private bool MoreThan(double filterValue, double spreadValue)
        {
            return filterValue < spreadValue;
        }
        private bool LessThanEqual(double filterValue, double spreadValue)
        {
            return filterValue >= spreadValue;
        }
        private bool LessThan(double filterValue, double spreadValue)
        {
            return filterValue > spreadValue;
        }
        private bool Equal(double filterValue, double spreadValue)
        {
            return filterValue == spreadValue;
        }
        private bool Range(double fromValue, double toValue, double spreadValue)
        {
            return fromValue <= spreadValue && spreadValue <= toValue;
        }
        #endregion

        #region DateTime
        private bool MoreThanEqual(DateTime filterValue, DateTime spreadValue)
        {
            return filterValue <= spreadValue;
        }
        private bool MoreThan(DateTime filterValue, DateTime spreadValue)
        {
            return filterValue < spreadValue;
        }
        private bool LessThanEqual(DateTime filterValue, DateTime spreadValue)
        {
            return filterValue >= spreadValue;
        }
        private bool LessThan(DateTime filterValue, DateTime spreadValue)
        {
            return filterValue > spreadValue;
        }
        private bool Equal(DateTime filterValue, DateTime spreadValue)
        {
            return filterValue == spreadValue;
        }
        private bool Range(DateTime fromValue, DateTime toValue, DateTime spreadValue)
        {
            return fromValue <= spreadValue && spreadValue <= toValue;
        }

        #endregion

        private bool Like(string filterValue, string spreadValue)
        {
            return spreadValue.IndexOf(filterValue) >= 0;
        }

        private bool NotLike(string filterValue, string spreadValue)
        {
            return spreadValue.IndexOf(filterValue) == -1;
        }

        #endregion

        #region Event
        void _spread_Resize(object sender, EventArgs e)
        {
            spreadFilterWidth();
        }

        void _spreadFilter_Change(object sender, ChangeEventArgs e)
        {
            //ExecuteFilter();
        }

        void _spreadFilter_CellClick(object sender, CellClickEventArgs e)
        {
            _ToolTip.Active = false;
            //_ToolTip.IsDraw = false;
            isCellClick = true;
        }

        void _spread_CellClick(object sender, CellClickEventArgs e)
        {
            _spreadFilter_CellClick(sender, e);
        }

        void _spreadFilter_LeftChange(object sender, LeftChangeEventArgs e)
        {

            if (e.NewLeft != _spread.GetViewportLeftColumn(0))
            {
                _spread.SetViewportLeftColumn(0, e.ColumnViewportIndex, e.NewLeft);
            }
        }
        void _spreadFilter_ColumnWidthChanged(object sender, ColumnWidthChangedEventArgs e)
        {
            //SpreadColumnWidthChange();
        }

        void _spread_LeftChange(object sender, FarPoint.Win.Spread.LeftChangeEventArgs e)
        {
            if (_spreadFilter !=null)
            if (e.NewLeft != _spreadFilter.GetViewportLeftColumn(0))
            {
                _spreadFilter.SetViewportLeftColumn(0, e.ColumnViewportIndex, e.NewLeft);
            }
        }
        void _spread_ColumnWidthChanged(object sender, ColumnWidthChangedEventArgs e)
        {
            FilterColumnWidthChange(false);
        }


        void ActiveSheet_ColumnChanged(object sender, FarPoint.Win.Spread.SheetViewEventArgs e)
        {
            FilterColumnWidthChange(false);
        }

        private float GetHeadHeight()
        {
            float iHeight = 0;
            //_spreadFilter.ActiveSheet.ColumnHeader.RowCount = _spread.ActiveSheet.ColumnHeader.Rows.Count;
            for (int i = 0; i < _spread.ActiveSheet.ColumnHeader.Rows.Count - 1; i++)  //마지막 Row에 Filter를 넣을 것임.
            {
                iHeight += _spread.ActiveSheet.ColumnHeader.Rows.Get(i).Height;
                //_spreadFilter.ActiveSheet.ColumnHeader.Rows.Get(i).Height =
                //    _spread.ActiveSheet.ColumnHeader.Rows.Get(i).Height;

            }
            return iHeight;
        }
        #endregion


        public void UnExecuteFilter()
        {
            for (int a = 0; a < _spread.ActiveSheet.Rows.Count; a++)
                _spread.ActiveSheet.Rows[a].Visible = true;

            if (ResetCustomControlsLayout != null)
            {
                ResetCustomControlsLayout(this, null);
            }
        }

        private void SetErrorColumnInFilter(int colNum)
        {
            filterByEachColumn.Remove(colNum);
            _spreadFilter.ActiveSheet.Cells[0, colNum].Value = "Error";
            _spreadFilter.ActiveSheet.Cells[0, colNum].BackColor = Color.Pink;
        }


        #region Function
        /// <summary>
        /// Field Type : String,Number,Date
        /// Operator : &#62;, &#60;, &#62;=, &#60;=, =, Range(,), In()
        /// </summary>
        public void ExecuteFilter(bool isFilterDetailOn)
        {
            int colNum =0; //각 컬럼을 필터링 중, 에러가 발생하면 컬럼 번호를 Catch문에 전달하기 위해 밖으로 뺐음
            try
            {
                _spread.Cursor = Cursors.WaitCursor;
                _spread.SuspendLayout();

                if (_spread.isFilterDetailOn == true) {
                    //모든 Row의 Visible 상태를 다시 보이게 해주고, 
                    UnExecuteFilter();

                    //각 컬럼에서 주어진 필터값을 확인한다
                    for (colNum = 0; colNum < _spreadFilter.ActiveSheet.ColumnCount; colNum++)
                    {
                        //그런데 컬럼에 필터값이 배정되어 있지 않다면 그럴 필요 없으니, 바로 다음 컬럼으로 넘어간다.
                        if (filterByEachColumn.ContainsKey(colNum) == false)
                            continue;

                        filterByEachColumn[colNum].StartFilter();
                    }
                }
                else
                {
                    filtersString = new Dictionary<int, FilterData>();
                    filtersNumber = new Dictionary<int, FilterData>();
                    filtersDate = new Dictionary<int, FilterData>();

                    for (int i = 0; i < _spreadFilter.ActiveSheet.ColumnCount; i++)
                    {
                        if (_spreadFilter.ActiveSheet.Cells[0, i].Text.Trim().Length > 0)
                        {
                            if (_spread.ActiveSheet.Columns[i].CellType is FarPoint.Win.Spread.CellType.NumberCellType)
                            {
                                FilterData fdNumber = new FilterData(
                                    _spreadFilter.ActiveSheet.Cells[0, i].Value.ToString(),
                                    _spread.ActiveSheet.Columns[i].CellType);
                                if (fdNumber.HasError == false)
                                    filtersNumber.Add(i, fdNumber);
                                else
                                    return;
                            }
                            else if (
                                _spread.ActiveSheet.Columns[i].CellType is FarPoint.Win.Spread.CellType.GeneralCellType &&
                                ((FarPoint.Win.Spread.CellType.GeneralCellType)_spread.ActiveSheet.Columns[i].CellType)
                                    .IsDateFormat)
                            {
                                FilterData fdDatetime =
                                    new FilterData(_spreadFilter.ActiveSheet.Cells[0, i].Value.ToString(),
                                                   _spread.ActiveSheet.Columns[i].CellType);
                                if (fdDatetime.HasError == false)
                                    filtersDate.Add(i, fdDatetime);
                                else
                                    return;

                            }
                            else
                            {
                                FilterData fdString =
                                    new FilterData(_spreadFilter.ActiveSheet.Cells[0, i].Value.ToString(),
                                                   _spread.ActiveSheet.Columns[i].CellType);
                                if (fdString.HasError == false)
                                    filtersString.Add(i, fdString);
                                else
                                    return;
                            }
                        }
                    }

                    if (filtersString.Count > 0 || filtersNumber.Count > 0 || filtersDate.Count > 0)
                    {
                        for (int i = 0; i < _spread.ActiveSheet.RowCount; i++)
                        {
                            if (NumberOperatorActions(filtersNumber, i) == false)
                            {
                                continue;
                            }

                            if (DateOperatorActions(filtersDate, i) == false)
                            {
                                continue;
                            }

                            if (StringOperatorActions(filtersString, i) == false)
                            {
                                continue;
                            }

                            _spread.ActiveSheet.Rows[i].Visible = true;
                        }

                    }
                    else
                    {
                        for (int i = 0, iMax = _spread.ActiveSheet.Rows.Count - 1; i <= iMax; i++)
                            _spread.ActiveSheet.Rows[i].Visible = true;
                    }
                }
                spreadFilterWidth();
                _spread.ResumeLayout();
            }
            catch (Exception)
            {
                if (_spread.isFilterDetailOn == true)
                {
                    UnExecuteFilter();
                    SetErrorColumnInFilter(colNum);
                    ExecuteFilter(_spread.isFilterDetailOn);
                }
            }
            finally
            {
                if (_spreadFilter != null)
                {
                    _spreadFilter.ResumeLayout();
                    _spread.Cursor = Cursors.Default;
                }

                if (ResetCustomControlsLayout != null)
                {
                    ResetCustomControlsLayout(this, null);
                }
            }

        }
        private void spreadFilterWidth()
        {
            if (_spreadFilter != null)
                _spreadFilter.Width = _spread.Width - 18;
        }

        private bool StringOperatorActions(Dictionary<int, FilterData> filtersString, int row)
        {
            foreach (KeyValuePair<int, FilterData> keyValuePair in filtersString)
            {
                if (_spread.ActiveSheet.Cells[row, keyValuePair.Key].Value == null)
                {
                    if (keyValuePair.Value.StringValue.ToUpper() == "FALSE") //false인 경우 Null일 수 있다.
                    {
                        continue;
                    }
                    else
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }
                }

                string dataValue = keyValuePair.Value.StringValue;
                string spreadValue = "";

                if (keyValuePair.Value.ColumnDataType == "COMBO")
                {
                    spreadValue = _spread.ActiveSheet.Cells[row, keyValuePair.Key].Text.ToString();
                }
                else
                {
                    spreadValue = _spread.ActiveSheet.Cells[row, keyValuePair.Key].Value.ToString();
                }

                if (_isCaseSensitive == false)
                {
                    spreadValue = spreadValue.ToUpper();
                    dataValue = dataValue.ToUpper();
                }

                if (keyValuePair.Value.CommandType == FilterCommandType.Equal)
                {
                    if (dataValue.Equals(spreadValue) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;

                        return false;
                    }

                }
                else if (keyValuePair.Value.CommandType == FilterCommandType.Like)
                {
                    if (Like(dataValue, spreadValue) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }
                }
                else if (keyValuePair.Value.CommandType == FilterCommandType.NotLike)
                {
                    if (NotLike(dataValue, spreadValue) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }
                }
                else
                {
                    try
                    {
                        if (NumberOperatorAction(row, keyValuePair) == false)
                            return false;
                    }
                    catch
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }
                }

            }
            return true;
        }

        private bool DateOperatorActions(Dictionary<int, FilterData> filtersDate, int row)
        {
            foreach (KeyValuePair<int, FilterData> keyValuePair in filtersDate)
            {
                DateTime dataValue = keyValuePair.Value.DatetimeValue;
                DateTime spreadValue;
                if (_spread.ActiveSheet.Cells[row, keyValuePair.Key].Value is DateTime)
                    spreadValue = (DateTime)_spread.ActiveSheet.Cells[row, keyValuePair.Key].Value;
                else
                    spreadValue = DateTime.ParseExact(_spread.ActiveSheet.Cells[row, keyValuePair.Key].Value.ToString(), keyValuePair.Value.DateFormat, null);

                if (keyValuePair.Value.CommandType == FilterCommandType.LessThan)
                {
                    if (LessThan(dataValue, spreadValue) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }
                }
                else if (keyValuePair.Value.CommandType == FilterCommandType.LessThanEqual)
                {
                    if (LessThanEqual(dataValue, spreadValue) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }

                }
                else if (keyValuePair.Value.CommandType == FilterCommandType.MoreThan)
                {
                    if (MoreThan(dataValue, spreadValue) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }

                }
                else if (keyValuePair.Value.CommandType == FilterCommandType.MoreThanEqual)
                {
                    if (MoreThanEqual(dataValue, spreadValue) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }

                }
                else if (keyValuePair.Value.CommandType == FilterCommandType.Equal)
                {
                    if (Equal(dataValue, spreadValue) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }

                }
                else if (keyValuePair.Value.CommandType == FilterCommandType.DateRange)
                {
                    if (Range(keyValuePair.Value.FromDateTime, keyValuePair.Value.ToDateTime, spreadValue) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }

                }
                else if (keyValuePair.Value.CommandType == FilterCommandType.Like)
                {
                    if (Like(keyValuePair.Value.StringValue, _spread.ActiveSheet.Cells[row, keyValuePair.Key].Value.ToString()) == false)
                    {
                        _spread.ActiveSheet.Rows[row].Visible = false;
                        return false;
                    }

                }

            }
            return true;
        }

        private bool NumberOperatorActions(Dictionary<int, FilterData> filtersNumber, int i)
        {
            foreach (KeyValuePair<int, FilterData> keyValuePair in filtersNumber)
            {
                if (NumberOperatorAction(i, keyValuePair) == false)
                    return false;
            }
            return true;
        }

        private bool NumberOperatorAction(int row, KeyValuePair<int, FilterData> keyValuePair)
        {
            double dataValue = keyValuePair.Value.NumberValue;
            double spreadValue = Convert.ToDouble(_spread.ActiveSheet.Cells[row, keyValuePair.Key].Value);

            if (keyValuePair.Value.CommandType == FilterCommandType.LessThan)
            {
                if (LessThan(dataValue, spreadValue) == false)
                {
                    _spread.ActiveSheet.Rows[row].Visible = false;
                    return false;
                }
            }
            else if (keyValuePair.Value.CommandType == FilterCommandType.LessThanEqual)
            {
                if (LessThanEqual(dataValue, spreadValue) == false)
                {
                    _spread.ActiveSheet.Rows[row].Visible = false;
                    return false;
                }

            }
            else if (keyValuePair.Value.CommandType == FilterCommandType.MoreThan)
            {
                if (MoreThan(dataValue, spreadValue) == false)
                {
                    _spread.ActiveSheet.Rows[row].Visible = false;
                    return false;
                }

            }
            else if (keyValuePair.Value.CommandType == FilterCommandType.MoreThanEqual)
            {
                if (MoreThanEqual(dataValue, spreadValue) == false)
                {
                    _spread.ActiveSheet.Rows[row].Visible = false;
                    return false;
                }

            }
            else if (keyValuePair.Value.CommandType == FilterCommandType.Equal)
            {
                if (Equal(dataValue, spreadValue) == false)
                {
                    _spread.ActiveSheet.Rows[row].Visible = false;
                    return false;
                }

            }
            else if (keyValuePair.Value.CommandType == FilterCommandType.NumberRange)
            {
                if (Range(keyValuePair.Value.FromNumberValue, keyValuePair.Value.ToNumberValue, spreadValue) == false)
                {
                    _spread.ActiveSheet.Rows[row].Visible = false;
                    return false;
                }

            }
            else if (keyValuePair.Value.CommandType == FilterCommandType.Like)
            {
                if (Like(keyValuePair.Value.StringValue, _spread.ActiveSheet.Cells[row, keyValuePair.Key].Value.ToString()) == false)
                {
                    _spread.ActiveSheet.Rows[row].Visible = false;
                    return false;
                }

            }
            return true;
        }

        internal void SetHeaderColumnWidth(int rowHeaderWidth)
        {
            _spreadFilter.ActiveSheet.RowHeader.Columns[0].Width = rowHeaderWidth;
        }

        private void FilterColumnInit()
        {
            if (_spreadFilter.ActiveSheet.RowHeader.Columns[0].Width < 35)
                _spreadFilter.ActiveSheet.RowHeader.Columns[0].Width = 35;

            _spreadFilter.ActiveSheet.ColumnCount = _spread.ActiveSheet.ColumnCount;
            _spreadFilter.ActiveSheet.RowCount = 1;
            _spreadFilter.VerticalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.Never;
            _spreadFilter.HorizontalScrollBarPolicy = FarPoint.Win.Spread.ScrollBarPolicy.Never;

            _spreadFilter.ActiveSheet.RowHeader.Cells.Get(0, 0).Value = "Filter";

            _spreadFilter.ActiveSheet.ColumnHeader.Visible = false;

            _spreadFilter.Left = _spread.Left;
            _spreadFilter.Top = _spread.Top + (int)GetHeadHeight();

            spreadFilterWidth();
            if (_spread.ActiveSheet.Rows.Count > 0)
            {

                _spreadFilter.Height = (int)(  //GetHeadHeight() +
                                              _spread.ActiveSheet.Rows.Get(0).Height + 4);
                //_spread.ActiveSheet.ColumnHeader.Rows.Get(0).Height = _orgHeight +
                //                                                      _spread.ActiveSheet.Rows.Get(0).Height+2;
                _spreadFilter.ActiveSheet.Rows[0].Height = _spread.ActiveSheet.Rows.Get(0).Height;
            }
            else
            {
                _spread.ActiveSheet.RowCount = 1;
                _spreadFilter.Height = (int)( //GetHeadHeight() +
                                              _spread.ActiveSheet.Rows.Get(0).Height + 4);
                //_spread.ActiveSheet.ColumnHeader.Rows.Get(0).Height = _orgHeight +
                //                                                      _spread.ActiveSheet.Rows.Get(0).Height+2;

                _spreadFilter.ActiveSheet.Rows[0].Height = _spread.ActiveSheet.Rows.Get(0).Height;

                _spread.ActiveSheet.RowCount = 0;

            }

            FilterColumnWidthChange(true);

            initSpread();


        }

        private void initSpread()
        {
            _spreadFilter.ActiveSheet.ActiveSkin = new FarPoint.Win.Spread.SheetSkin(
    "CustomSkin1", System.Drawing.Color.White, System.Drawing.Color.Empty, System.Drawing.Color.Empty
    , _spread.ActiveSheet.ActiveSkin.GridLineColor // GridLineColor // System.Drawing.Color.FromArgb(((System.Byte)(204)), ((System.Byte)(204)), ((System.Byte)(153))) 
    , _spread.ActiveSheet.ActiveSkin.GridLines, _spread.ActiveSheet.ActiveSkin.HeaderBackColor
    , _spread.ActiveSheet.ActiveSkin.HeaderForeColor
    , _spread.ActiveSheet.ActiveSkin.SelectionBackColor, _spread.ActiveSheet.ActiveSkin.SelectionForeColor
    , _spread.ActiveSheet.ActiveSkin.EvenRowBackColor // even Row Color
    , _spread.ActiveSheet.ActiveSkin.OddRowBackColor // odd Row Color
    , _spread.ActiveSheet.ActiveSkin.FlatColumnHeader, _spread.ActiveSheet.ActiveSkin.FlatRowHeader, _spread.ActiveSheet.ActiveSkin.HeaderFontBold, _spread.ActiveSheet.ActiveSkin.ShowColumnHeader, _spread.ActiveSheet.ActiveSkin.ShowRowHeader);

            _spreadFilter.ActiveSheet.ColumnHeader.DefaultStyle.BackColor = _spread.ActiveSheet.ColumnHeader.DefaultStyle.BackColor;
            _spreadFilter.ActiveSheet.ColumnHeader.DefaultStyle.Font = _spread.ActiveSheet.ColumnHeader.DefaultStyle.Font;
            _spreadFilter.ActiveSheet.ColumnHeader.DefaultStyle.Parent = _spread.ActiveSheet.ColumnHeader.DefaultStyle.Parent;
            _spreadFilter.ActiveSheet.DefaultStyle.Font = _spread.ActiveSheet.DefaultStyle.Font;
            _spreadFilter.ActiveSheet.DefaultStyle.Parent = _spread.ActiveSheet.DefaultStyle.Parent;
            _spreadFilter.ActiveSheet.RowHeader.Columns.Default.Resizable = _spread.ActiveSheet.RowHeader.Columns.Default.Resizable;
            _spreadFilter.ActiveSheet.RowHeader.DefaultStyle.BackColor = _spread.ActiveSheet.RowHeader.DefaultStyle.BackColor;
            _spreadFilter.ActiveSheet.RowHeader.DefaultStyle.ForeColor = _spread.ActiveSheet.RowHeader.DefaultStyle.ForeColor;
            _spreadFilter.ActiveSheet.RowHeader.DefaultStyle.Font = _spread.ActiveSheet.RowHeader.DefaultStyle.Font;
            _spreadFilter.ActiveSheet.RowHeader.DefaultStyle.Parent = _spread.ActiveSheet.RowHeader.DefaultStyle.Parent;
            _spreadFilter.ActiveSheet.SheetCornerStyle.BackColor = _spread.ActiveSheet.SheetCornerStyle.BackColor;
            _spreadFilter.ActiveSheet.SheetCornerStyle.Parent = _spread.ActiveSheet.SheetCornerStyle.Parent;
            _spreadFilter.ActiveSheet.Rows.Default.Height = _spread.ActiveSheet.Rows.Default.Height;
            _spreadFilter.ActiveSheet.ColumnHeader.Rows.Default.Height = _spread.ActiveSheet.ColumnHeader.Rows.Default.Height;


            _spreadFilter.ActiveSheet.ColumnHeader.HorizontalGridLine =
                _spread.ActiveSheet.ColumnHeader.HorizontalGridLine;
            _spreadFilter.ActiveSheet.ColumnHeader.VerticalGridLine =
                _spread.ActiveSheet.ColumnHeader.VerticalGridLine;

            _spreadFilter.ActiveSheet.RowHeader.HorizontalGridLine =
                _spread.ActiveSheet.RowHeader.HorizontalGridLine;
            _spreadFilter.ActiveSheet.RowHeader.VerticalGridLine = _spread.ActiveSheet.RowHeader.VerticalGridLine;

            for (int i = 0; i < _spreadFilter.ActiveSheet.ColumnHeader.RowCount; i++)
            {
                _spreadFilter.ActiveSheet.ColumnHeader.Rows[0].BackColor =
                    _spread.ActiveSheet.ColumnHeader.Rows[0].BackColor;
                _spreadFilter.ActiveSheet.ColumnHeader.Rows[0].ForeColor =
                    _spread.ActiveSheet.ColumnHeader.Rows[0].ForeColor;

            }

            for (int i = 0; i < _spreadFilter.ActiveSheet.ColumnHeader.Columns.Count; i++)
            {
                _spreadFilter.ActiveSheet.ColumnHeader.Cells.Get(0, i).BackColor =
                    _spread.ActiveSheet.ColumnHeader.Cells.Get(0, i).BackColor;
            }
            //_spreadFilter.ActiveSheet.ColumnHeader.Cells.Get(0, i).BackColor;

            _spreadFilter.ActiveSheet.ColumnHeader.Visible = false;
        }
        private void SpreadColumnWidthChange()
        {
            if (_WidthUpdate.Length > 0 && _WidthUpdate.Equals("FILTER") == false)
            {

                for (int i = 0; i < _spreadFilter.ActiveSheet.ColumnCount; i++)
                {
                    _spread.ActiveSheet.Columns[i].Width = _spreadFilter.ActiveSheet.Columns[i].Width;
                }
            }
            if (_WidthUpdate.Length == 0)
                _WidthUpdate = "FILTER";

        }
        internal void FilterColumnWidthChange(bool isForce)
        {
            if (isForce == false && (_spreadFilter.ActiveSheet.Columns.Count == 0
                || PauseEvent || _spreadFilter.Visible == false)) return;

            try
            {
                for (int i = 0; i < _spread.ActiveSheet.ColumnCount; i++)
                {
                    //_spreadFilter.ActiveSheet.Columns[i].Width = _spread.ActiveSheet.Columns[i].Width;

                    //_spreadFilter.ActiveSheet.ColumnHeader.Cells[0, i].Text =
                    //    _spread.ActiveSheet.ColumnHeader.Cells[0, i].Text;

                    // For Spread 12 SP1
                    //_spreadFilter.ActiveSheet.ColumnHeader.Columns[i].Visible =
                    //    _spread.ActiveSheet.ColumnHeader.Columns[i].Visible;

                    //_spreadFilter.ActiveSheet.Columns[i].Visible =
                    //    _spread.ActiveSheet.Columns[i].Visible;

                    if (_spreadFilter.ActiveSheet.Columns[i].Width != _spread.ActiveSheet.Columns[i].Width)
                        _spreadFilter.ActiveSheet.Columns[i].Width = _spread.ActiveSheet.Columns[i].Width;
                    if (_spreadFilter.ActiveSheet.Columns[i].Visible != _spread.ActiveSheet.Columns[i].Visible)
                        _spreadFilter.ActiveSheet.Columns[i].Visible = _spread.ActiveSheet.Columns[i].Visible;
                    if (_spreadFilter.ActiveSheet.ColumnHeader.Cells[0, i].Text != _spread.ActiveSheet.ColumnHeader.Cells[0, i].Text)
                        _spreadFilter.ActiveSheet.ColumnHeader.Cells[0, i].Text = _spread.ActiveSheet.ColumnHeader.Cells[0, i].Text;
                }

            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
                return;
            }

            if (_spreadFilter.ActiveSheet.RowHeader.Columns.Count == 0 || _spread.ActiveSheet.RowHeader.Columns.Count == 0)
                return;

            float filterWidth1 = _spreadFilter.ActiveSheet.RowHeader.Columns.Get(0).Width;
            float spreadWidth1 = _spread.ActiveSheet.RowHeader.Columns.Get(0).Width;

            if (filterWidth1 > spreadWidth1)
            {
                if (_spread.ActiveSheet.RowHeader.Columns.Count == 0)
                    return;
                _spread.ActiveSheet.RowHeader.Columns.Get(0).Width = filterWidth1;
            }
            else if (filterWidth1 < spreadWidth1)
            {
                if (_spreadFilter.ActiveSheet.RowHeader.Columns.Count == 0)
                    return;
                _spreadFilter.ActiveSheet.RowHeader.Columns.Get(0).Width = spreadWidth1;
            }
        }
        #endregion

    }

    public class WaterMarkToolTip : ToolTip
    {
        public bool IsDraw = false;
        public Point point;

        public WaterMarkToolTip()
        {
            this.OwnerDraw = true;
            this.Draw += new DrawToolTipEventHandler(OnDraw);
        }
    
        public WaterMarkToolTip(System.ComponentModel.IContainer Cont)
        {
            this.OwnerDraw = true;
            this.Draw += new DrawToolTipEventHandler(OnDraw);
        }

        public new void Dispose()
        {
            this.Draw -= OnDraw;

            base.Dispose(true);
        }

        private void OnDraw(object sender, DrawToolTipEventArgs e)
        {
            if(IsDraw) return;
            
            var newArgs = new DrawToolTipEventArgs(e.Graphics, 
                                                    e.AssociatedWindow, 
                                                    e.AssociatedControl,
                                                    e.Bounds, e.ToolTipText,
                                                    this.BackColor, this.ForeColor,
                                                    new Font("Arial", 8.25f,
                                                    FontStyle.Regular));
            newArgs.DrawBackground();
            newArgs.DrawBorder();
            newArgs.DrawText(TextFormatFlags.TextBoxControl);

            IsDraw = true;
        }

        public override object InitializeLifetimeService()
        {
            return null;
        }
    }


   // class WaterMarkToolStripButton : ToolStripButton
   // {
   //     private WaterMarkToolTip toolTip;
   //     private string _toolTipText;

   //     public WaterMarkToolStripButton()
   //     {
   //         this.toolTip = new WaterMarkToolTip();
   //         this.toolTip.UseAnimation = true;
   //         this.toolTip.AutoPopDelay = 500;
   //         this.toolTip.AutomaticDelay = 500;

   //         this.MouseHover += new EventHandler(WaterMarkToolStrip_MouseHover);
   //     }

   //     void WaterMarkToolStrip_MouseHover(object sender, EventArgs e)
   //     {
   //         //this.AutoToolTip = false;

   //         //this.toolTip.Show(this._toolTipText, Owner, 1500 );
   //     }

   //     /// <summary>
   //     /// Get/Set ToolTipText for this control
   //     /// </summary>
   //     public new string WaterMarkToolTipText
   //     {
   //         get
   //         {
   //             return this._toolTipText;
   //         }
   //         set
   //         {
   //             this.toolTip.RemoveAll();
   //             this._toolTipText = " " + value + " ";
   //         }
   //     }
   //}
}
