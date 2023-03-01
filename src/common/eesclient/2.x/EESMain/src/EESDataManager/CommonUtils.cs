using System;

namespace EESDataManager
{
    public class CommonUtils
    {
        /// <summary>
        /// Check the path. If it is not exist, create the folder
        /// </summary>
        /// <param name="path"></param>
        public static void CreateFolder(string path)
        {            
            bool exist = System.IO.Directory.Exists(path);            
            if (!exist)
            {               
                System.IO.Directory.CreateDirectory(path);                
            }
        }

        public static bool CheckFileExist(string path)
        {
            bool isExist =  false;
            isExist = System.IO.File.Exists(path);
            return isExist;
        }



    }
}
