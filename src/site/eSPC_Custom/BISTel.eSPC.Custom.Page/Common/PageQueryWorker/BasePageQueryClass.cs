using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using BISTel.PeakPerformance.Client.CommonLibrary;

namespace BISTel.eSPC.Custom.Page.Common.PageQueryWorker
{
    public abstract class BasePageQueryClass
    {
        public enum ConditionType
        {
            BY_PAGE_LINK_QUERY,
            BY_COMPONENT_CONDITION
        }

        public abstract void SetComponentCondition(ComponentCondition condition, string checkPoint);
        public abstract void ParseXml(XmlDocument xmlDoc);
        public abstract LinkedList GetCondition();
    }
}
