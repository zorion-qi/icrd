using BISTel.PeakPerformance.Client.SQLHandler;

/// <summary>
/// Name     : DataBase
/// Contents : 데이타베이스 작업을 수행하는 클래스로 Application 마다 고유한 DB명을 정의합니다. 
///            또한, Data 프로젝트에서는 반드시 상속받아야 할 클래스입니다.
/// Author   : R&D Client Team/Gary
/// Create   : 2006.11.15
/// Modify   : 
/// </summary>
namespace BISTel.Common.Common
{
    public class DataBase : SQLHandler
	{
		protected string _myName;

        public DataBase() : base(Definition.DBName) { }
        public DataBase(string dbName) : base(dbName) { }
    }
}
