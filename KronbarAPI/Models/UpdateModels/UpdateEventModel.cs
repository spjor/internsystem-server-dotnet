using KronbarAPI.Models.DTO;

namespace KronbarAPI.Models;

public class UpdateEventModel
{
   
        public string Name { get; set; }
        public string Description { get; set; }
        public string fromDate { get; set; }
        public string toDate { get; set; }
        public int Hidden { get; set; }
        public int EventTypeId { get; set; }
        
    
}