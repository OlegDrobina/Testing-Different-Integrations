using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace TestingDifferentIntegrations
{
    internal class DataServiceRequestBody
    {
        public static string GetInsertRequestBody(string accountName)
        {
            string requestBody = $@"
{{
   ""operationType"":1,
   ""rootSchemaName"":""Account"",
   ""columnValues"":{{
      ""items"":{{
         ""Id"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":0,
               ""value"":""{Guid.NewGuid()}""
            }}
         }},
         ""Name"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":1,
               ""value"":""{accountName}""
            }}
         }},
         ""Owner"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":10,
               ""value"":{{
                  ""displayValue"":""Supervisor"",
                  ""primaryColorValue"":null,
                  ""value"":""410006e1-ca4e-4502-a9ec-e54d922d2c00""
               }}
            }}
         }},
         ""CreatedBy"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":10,
               ""value"":{{
                  ""displayValue"":""Supervisor"",
                  ""primaryColorValue"":null,
                  ""value"":""410006e1-ca4e-4502-a9ec-e54d922d2c00""
               }}
            }}
         }},
         ""ModifiedBy"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":10,
               ""value"":{{
                  ""displayValue"":""Supervisor"",
                  ""primaryColorValue"":null,
                  ""value"":""410006e1-ca4e-4502-a9ec-e54d922d2c00""
               }}
            }}
         }},
         ""PrimaryContact"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":10,
               ""value"":null
            }}
         }},
         ""Industry"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":10,
               ""value"":null
            }}
         }},
         ""Type"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":10,
               ""value"":null
            }}
         }},
         ""Phone"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":1,
               ""value"":null
            }}
         }},
         ""Web"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":1,
               ""value"":null
            }}
         }},
         ""Completeness"":{{
            ""expressionType"":2,
            ""parameter"":{{
               ""dataValueType"":4,
               ""value"":0
            }}
         }}
      }}
   }},
   ""queryKind"":0
}}";
            return requestBody;
        }
    }
}
