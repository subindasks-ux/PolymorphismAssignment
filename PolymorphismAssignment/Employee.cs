using System;
using System.Collections.Generic;
using System.Text;

namespace PolymorphismAssignment
{
    // Employee class implements the IQuittable interface.
    public class Employee : IQuittable
    {
        // Implements the Quit method from IQuittable.
        public void Quit()
        {
            Console.WriteLine("Employee has quit the job.");
        }
    }
}
