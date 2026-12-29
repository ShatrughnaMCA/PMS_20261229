using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace NST.Noida.ERP.PMS.Models.Common
{
   public class UploadedFile
    {
        public string FolderName { get; set; }
        public string ParentID { get; set; }
        public string gstType { get; set; }
        
        public HttpPostedFileBase[] UploadFile { get; set; }
    }


}
