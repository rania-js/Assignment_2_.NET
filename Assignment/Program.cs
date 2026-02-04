using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata;
using System.Text;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharpAssignment
{
    class Program
    {
        // Class-level field for scope demonstrations
        static int classField = 100;

        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           C# FUNDAMENTALS - ASSIGNMENT WITH ANSWERS                ║");
            Console.WriteLine("║                      20 Questions                                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝\n");



            #region Question 1: Regions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 1: REGIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the purpose of #region and #endregion directives in C#? 
            //    How do they help in code organization?
            // 
            // Answer:
            //     Improve Code Readability and organization by grouping related sections of code into collapsible blocks
            //     Has no effect on program execution — it is only for developers
            //     Makes large code easier to manage
            // ══════════════════════════════════════════════════════════════════════

            //Nested Region Example
            //#region
            //Console.WriteLine("Q1: \n Backend =>.NET \n");
            //#region 
            //Console.WriteLine(" firstly : Fundamental of C#");
            //#endregion
            //#endregion

            Console.WriteLine("\n" + new string('-', 70) + "\n");
            #endregion

            #region Question 2: Variable Declaration - Explicit vs Implicit
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 2: VARIABLE DECLARATION - EXPLICIT VS IMPLICIT
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between explicit and implicit variable 
            //    declaration in C#? Provide examples of both.
            //
            // ══════════════════════════════════════════════════════════════════════



            // EXPLICIT DECLARATION 
            /*
              When we defiene a variable (declaration) , we must specify the type of data it will hold.
              Does not require initialization immediately
              Improves clarity and readability.
              Example:
                   int number = 10;
            */


            // IMPLICIT DECLARATION 
            /*
            Uses 'var' keyword.
            Compiler detects the data type automatically.
            Must be initialized during declaration.
            usage => when I am receiving data and I do not yet know its type
            Example: var number = 10; 
            */


            #endregion

            #region Question 3: Constants
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 3: CONSTANTS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write the syntax for declaring a constant in C#. Why would you use 
            //    a constant instead of a regular variable?
            //
            // ══════════════════════════════════════════════════════════════════════

            //Answer:
            /*
              usage => The value of a constant cannot be changed after declaration
              syntax => const + data type + variable name + initialization ;
             Constant examples => const double PI = 3.14159;
            */


            #endregion

            #region Question 4: Class-level vs Method-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CLASS-LEVEL VS METHOD-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Explain the difference between class-level scope and method-level 
            //    scope with examples.
            //
            // ══════════════════════════════════════════════════════════════════════

            /*
             * class-level
                 Variable declared inside the class but outside methods.
                 Accessible by all methods in the class.
                 Exists as long as the class object exists.

             * method-level
                Variable declared inside a method.
                Accessible only indide a method.
                Exists only while the method is running
              */

            //example =>
            //    class employee
            //{

            //    public int experience; //class level
            //    public int salary;     // class level

            //    public void calculat_Salary () {
            //        int hour = 8; //method level
            //        salary = 1200 * experience * hour;
            //    }
            //   Console.WriteLine(x); Error , can not access
            //}
            #endregion

            #region Question 5: Block-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 5: BLOCK-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            // 
            // Q: What is block-level scope? Give an example showing a variable that 
            //    is only accessible within a specific block.
            //
            //Answer:
            //   It can only be accessed inside that block and cannot be used outside it 
            //   like => if statements , loops 
            //
            //example
            //
            //    class maxNumber
            //{
            //    static void Main()
            //    {
            //        int[] numbers = { 1, 23, 54, 2, 445, 6, 8 };
            //        int max=0;
            //        for (int i = 0; i < numbers.Length; i++) {
            //            if (numbers[i] > max) 
            //              { max = numbers[i]; }
            //        }
            //        Console.WriteLine(max);
            //        Console.WriteLine(i); //Error , The variable (i) is defined in the for block, therefore it can only be accessed within the for block
            //    }
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 6: Variable Lifetime - Local vs Static
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 6: VARIABLE LIFETIME - LOCAL VS STATIC
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable lifetime? Explain the lifetime of local variables 
            //    vs static variables.
            //
            //Answer:
            //    Variable lifetime is the period of time during program execution
            //    when a variable exists in memory and can be used.
            //
            // lifetime of local variables :
            //      Created when the method/block starts execution
            //      Destroyed when the method/ block finishes execution

            // lifetime static variables :
            //      Created once when the program starts.
            //      Destroyed when the program ends
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 7: Garbage Collector
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 7: GARBAGE COLLECTOR
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the Garbage Collector in C#? How does it affect the 
            //    lifetime of objects?
            //
            //Answer:
            //  automatic memory management system .
            //  it automatically releases memory by removing objects that are no longer being used by the program
            //  when there are no pointer to object , Garbage Collector then removes it automatically
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 8: Variable Shadowing
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 8: VARIABLE SHADOWING
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable shadowing in C#? Does C# allow shadowing in 
            //    nested blocks within the same method?
            //  
            //Answer:
            //   when a variable declared in an inner scope has the same name as a variable in an outer scope
            //   C# does not allow shadowing inside nested blocks of the same method.
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 9: C# Naming Rules
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 9: C# NAMING RULES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: List five rules that must be followed when naming variables in C#.
            //
            //Answer:
            // 1.Should Be Meaningful and Descriptive
            // 2.Cannot Contain Spaces 
            // 3.Cannot Use C# Reserved Keywords
            // 4.Cannot Start with numbers
            // 5.C# is Case-Sensitiv
            // 6.Must Start with a Letter or _
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 10: Naming Conventions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 10: NAMING CONVENTIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What naming conventions are recommended for: (a) local variables, 
            //    (b) class names, (c) constants?
            //
            // Answer:
            //     Local variables = camelCase
            //     Class names and Constants = PascalCase
            // ══════════════════════════════════════════════════════════════════════
            #endregion

            #region Question 11: Error Types
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 11: ERROR TYPES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Compare and contrast syntax errors, runtime errors, and logical 
            //    errors. Provide an example of each.
            //
            //Answer:
            //Syntax errors:
            //    Detected by the compiler
            //    Program will not run until fixed
            //    example =>  int y = 5     //  Missing semicolon
            //
            //
            //Runtime Errors :
            //    Happen while program is running
            //    Crash the program if not handled
            //    Can be caught with try-catch
            //    example =>  int x = 10 / 0;    // DivideByZero
            //
            //
            //Logical Errors
            //    No compiler error, no exception
            //    Program runs but wrong result
            //    Hardest to detect and fix
            //    example =>  int sum = 10 + 20 + 30;   int avg = sum / 2;    // Should be /3
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 12: Exception Handling Importance
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 12: EXCEPTION HANDLING IMPORTANCE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Why is exception handling important in C#? What would happen if 
            //    you don't handle exceptions?
            //
            //Answer :
            //      Prevent application crash
            //      Show user-friendly messages
            //      Log details for debugging
            //      Guarantee cleanup(files, DB connections)
            //  if we don't handle exceptions =>  Program may terminate suddenly
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 13: try-catch-finally
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 13: TRY-CATCH-FINALLY
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write a code example demonstrating try-catch-finally. Explain when 
            //    the finally block executes.
            //
            //Answer :
            //try
            //{
            //    int avg = sum / number;  // if number = 0 Will throw DivideByZeroException
            //    Console.WriteLine(avg);        
            //}
            //catch (FormatException ex)
            //{
            //    Console.WriteLine("Invalid : " + ex.Message);
            //}
            //finally
            //{
            //    Console.WriteLine("done!");  //  Always runs (if number = 0 or not)
            //}
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 14: Common Built-in Exceptions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 14: COMMON BUILT-IN EXCEPTIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: List and explain five common built-in exceptions in C# with 
            //    scenarios when each would occur.
            //
            //Answer:
            // 1.DivideByZeroException
            //      Dividing an integer by zero
            //
            // 2.FormatException
            //      Invalid string format when parsing
            //
            // 3.NullReferenceException
            //      Using a member on null object
            //
            // 4.IndexOutOfRangeException
            //     Accessing invalid array index
            //
            // 5.FileNotFoundException
            //     File does not exist
            // ══════════════════════════════════════════════════════════════════════
            #endregion

            #region Question 15: Multiple catch Blocks
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 15: MULTIPLE CATCH BLOCKS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Why is the order of catch blocks important when handling multiple 
            //    exceptions? Write code showing correct ordering.
            //
            //Answer:
            //    Specific exceptions must come before general Exception
            //
            //example:
            //try
            //{
            //    int num = int.Parse(input);
            //    int result = 100 / num;
            //}
            //catch (FormatException) { Console.WriteLine("Not a number!"); }
            //catch (DivideByZeroException) { Console.WriteLine("Cannot / by 0!"); }
            //catch (Exception ex) { Console.WriteLine(ex.Message); }
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 16: throw Keyword
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 16: THROW KEYWORD
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between 'throw' and 'throw ex' when 
            //    re-throwing an exception? Which one preserves the stack trace?
            //
            //Answer:
            //  throw => Keeps original location of exception
            //  throw ex => Loses original location of exception
            //  So , 'throw' preserves stack trace
            // ══════════════════════════════════════════════════════════════════════
            #endregion

            #region Question 17: Stack and Heap Memory
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 17: STACK AND HEAP MEMORY
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Explain the differences between Stack and Heap memory in C#. 
            //    What types of data are stored in each?
            //  
            //Answer:
            //                    Stack	                Heap
            //   Speed          Very Fast	           Slower
            //   Size          Limited(~1MB)          Large(GBs)
            // Management        Automatic         Garbage Collector
            // types of data     Value Types         Reference Types
            // ══════════════════════════════════════════════════════════════════════


            #endregion

            #region Question 18: Value Types vs Reference Types
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 18: VALUE TYPES VS REFERENCE TYPES
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write a code example showing how value types and reference types 
            //    behave differently when assigned to another variable.
            //  
            //Answer:
            // value types  
            //      int a = 5;
            //      int b = a;
            //      b = 10;
            //     Console.WriteLine(a); //still  5 
            //
            // Reference Type 
            //     int[] arr1 = { 1, 2 };
            //     int[] arr2 = arr1;
            //     arr2[0] = 99;
            //   Console.WriteLine(arr1[0]); // 99 (changed)
            //
            // ══════════════════════════════════════════════════════════════════════

            #endregion

            #region Question 19: Object in C#
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 19: OBJECT IN C#
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Why is 'object' considered the base type of all types in C#? 
            //    What methods does every type inherit from System.Object?
            //
            //
            //Answer:
            //   All types inherit from Object.
            //   Common inherited methods:
            //        ToString()
            //        Equals()
            //       GetHashCode()
            //        GetType()
            // ══════════════════════════════════════════════════════════════════════

            #endregion

        }



    }


}