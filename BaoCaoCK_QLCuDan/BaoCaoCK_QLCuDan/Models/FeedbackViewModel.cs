using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaoCaoCK_QLCuDan.Models
{
    
    public class FeedbackViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string UserName { get; set; }
        public string DisplayStatusColor => Status == "Resolved" ? "green" : "red";
    }
}