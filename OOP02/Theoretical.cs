using System;
using System.Collections.Generic;
using System.Text;

namespace OOP02
{
    internal class Theoretical

    #region Q1
    {
        //a) What is the difference between a class and a struct? 

        // class is a refrence type while struct is a value type
        // class is more suitable for complex & large data
        // while struct is for small , simple data
        // struct stored on stack
        // while class data stored on heap while variables store a refrence to that object on stack
        // class support inheritance while struct didnot

        //b) Why are classes more suitable than structs for large applications? 

        //as classes support all oop features including inheritance
        // and its a modeling for the real-world entities
        // its define both properties/fields & methods (behavior) of an object
    #endregion

    #region Q2

        //a) Which class is the parent class? 
        // shipment class

        //b) Which class is the child class? 
        // ExpressShipment class

        // c) What members are inherited by ExpressShipment? 
        // the property public string Trackingcode

        //d) Why is inheritance better than duplicating the same code in multiple classes? 
        // as it achieves Code Reusability , Readability & Less Code & easy to Maintain 
        #endregion

    }
}
