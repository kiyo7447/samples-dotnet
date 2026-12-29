using System;
using System.Collections.Generic;
using System.Text;

namespace BlazorTest.Shared
{
    public class BaseModel
    {
        // System.Text.Jsonはフィールドを送らないため、プロパティにする。
        public Dictionary<string, string> ErrorMessage { get; set; } = new Dictionary<string, string>();

//		public IEnumerable<KeyValuePair<string,string>> ErrorMessage2 = new 

        public bool IsValid(string propertyName= null)
        {
            if (propertyName != null)
                return !ErrorMessage.ContainsKey(propertyName);
            else
               return ErrorMessage.Count > 0 ? false : true;
        }

    }
}
