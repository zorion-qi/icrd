using System;
using System.Collections.Generic;
using System.Text;

namespace EESMainContainer
{
    public class Function
    {
        private string _Name = "";
        private string _Func = "";
        private string _URL = "";
        private bool _Visible = true;
        private bool _IsTopMenu = false;
        private string _ClassName = "";
        private string _DLL = "";
        private string _IconName = "";
        private bool _IsMyMenu = false;
        private int _Order = -1;

        private bool _isOnlyOne = true;

        
        private Functions _Functions = new Functions();

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        public string Func
        {
            get { return _Func; }
            set { _Func= value; }
        }
        public string URL
        {
            get { return _URL; }
            set { _URL= value; }
        }
        public string ClassName
        {
            get { return _ClassName; }
            set { _ClassName= value; }
        }
        public string DLL
        {
            get { return _DLL; }
            set { _DLL= value; }
        }
        public bool Visible
        {
            get { return _Visible; }
            set { _Visible = value; }
        }
        public bool IsTopMenu
        {
            get { return _IsTopMenu; }
            set { _IsTopMenu = value; }
        }
        public Functions Functions
        {
            get { return _Functions; }
            set { _Functions = value; }
        }
        public bool IsMyMenu
        {
            get { return _IsMyMenu; }
            set { _IsMyMenu = value; }
        }
        public string IconName
        {
            get { return _IconName; }
            set { _IconName = value; }
        }
        public int Order
        {
            get { return _Order; }
            set { _Order = value; }
        }
        public bool IsOnlyOne
        {
            get { return _isOnlyOne; }
            set { _isOnlyOne = value; }
        }
    }

    public class Functions : System.Collections.ArrayList
    {
        SortedList<string, Function> _Functions = new SortedList<string, Function>();

        public int Add(Function value)
        {
            _Functions.Add(value.Name, value);
            return base.Add(value);
        }
        public void Remove(Function value)
        {
            _Functions.Remove(value.Name);
            base.Remove(value);
        }
        public override void RemoveAt(int index)
        {
            _Functions.Remove(((Function)base[index]).Name);
            base.RemoveAt(index);
        }
        public override void RemoveRange(int index, int count)
        {
            for (int i = 0; i < count; i++)
            {
                _Functions.Remove(((Function)base[index+i]).Name);
            }

            base.RemoveRange(index, count);
        }
        public override void Clear()
        {
            _Functions.Clear();
            base.Clear();
        }
        public new Function this[int index]
        {
            get
            {
                return (Function)base[index];
            }
            set
            {
                base[index] = value;
            }
        }

        public Function GetFunctionByName(string name)
        {
            if (_Functions.ContainsKey(name))
                return _Functions[name];
            else
            {
                for (int i = 0; i <base.Count; i++)
                {
                    Function function =(Function) base[i];

                    Function retFunc = function.Functions.GetFunctionByName(name) ;
                    if (retFunc != null)
                    {
                        return retFunc;
                    }
                }
                return null;
            }
        }

    }

    public class Solution
    {
        private string _Name = "";
        private bool _Default = false;
        private bool _Visible = true;
        private string _ConditionPosition = "left";
        private Functions _Functions = new Functions();

        public Functions Functions
        {
            get { return _Functions; }
            set { _Functions = value; }
        }

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public bool DefaultSolution
        {
            get { return _Default; }
            set { _Default = value; }
        }

        public bool Visible
        {
            get { return _Visible; }
            set { _Visible = value; }
        }

        public bool IsVisibleAreaAtTabTitle
        {
            get;
            set;
        }
        public string ConditionPosition
        {
            get { return _ConditionPosition; }
            set { _ConditionPosition = value; }
        }
        public Function FindFunction(string mainMenuName, string menuName)
        {
            Function functionMenu = null;
            Function function = null;
            if (mainMenuName.Length == 0)
            {
                for (int i = 0; i < _Functions.Count; i++)
                {
                    functionMenu = _Functions[i];
                    function = functionMenu.Functions.GetFunctionByName(menuName);
                    if (function != null)
                        break;
                }
            }
            else
            {
                functionMenu = _Functions.GetFunctionByName(mainMenuName);
                function = functionMenu.Functions.GetFunctionByName(menuName);
            }

            return function;
        }
    }
}
