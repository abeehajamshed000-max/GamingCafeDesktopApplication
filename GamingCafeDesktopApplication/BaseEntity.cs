using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Text;

namespace oops_project2
{
       
        internal abstract class BaseEntity
        {
            public abstract string GetSummary();

            public virtual string GetEntityType()
            {
                return "Entity";
            }

            // Polymorphic method
            public virtual string Display()
            {
                return "[" + GetEntityType() + "] " + GetSummary();
            }
        }

    }

