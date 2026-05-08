using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace SortService
{

    [ServiceContract]
    public interface IService1
    {
        // Method for sorting a string of numbers
        [OperationContract]
        string sort(string s); // Sort a string of numbers, separated by commas
    }

}


