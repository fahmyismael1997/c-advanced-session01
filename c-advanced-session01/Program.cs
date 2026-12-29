using System.ComponentModel;

namespace c_advanced_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Q1: What is a generic class? Why use generics?

            //Generic class is a class allow to take any Types can store in it 
            // genarics help to type safe, Resubilty, best of preformance (don`t make boxing and unboxing),clean code
            #endregion

            #region Question 2
            /*Q2: Write a generic class Container<T> with Add and Get 
            methods.*/

            //Container<string> container = new Container<string>();
            //container.Add("Car");
            //Console.WriteLine(container.Get());
            #endregion

            #region Question 3
            /*:What are multiple type parameters? Write Pair<TKey, 
             TValue>.*/

            //Pair<string,int> pair=new Pair<string, int>("bus",13);
            //Console.WriteLine(pair);

            #endregion

            #region Question 4
            /*What is a generic method? Write Swap<T> method. */
            //generic method can take any type and make a proccess on it 

            //int a = 10, b = 20;
            //Console.WriteLine($"a={a} , b={b}");

            //Swap<int>(ref a, ref b);

            //Console.WriteLine($"a={a} , b={b}");
            #endregion

            #region Question 5
            //Q5: Write a generic method FindMax < T > that finds maximum value

            //Console.WriteLine( FindMax<int>(10,20));
            #endregion

            #region Question 6
            //Q6: What is a generic interface? Write IRepository<T>. 
            // generic interface : can interface can make any type and also i make conctract any thing implemet this interface can type of it

            #endregion

            #region Question 7
            //Q7: What is the 'struct' constraint? Write an example.

            // if T is a stract can make only or any value types can do with this function 
            //like where T : struct

            #endregion

            #region Qurstion 8
            //Q8: What is the 'class' constraint? Write an example. 

            //if T a class can make only or any reference type like string class 
            // where T : class

            #endregion

            #region Question 9
            //Q9: What is the 'new()' constraint? Write an example. 

            //if T a any class or struct or build in types have constractor parameter less
            // where T : new()
            #endregion

            #region Question 10
            //Q10:  What is the interface constraint? Write an example.

            // if T a interface mean is implemented this interface 
            // where T : IRepository
            #endregion

            #region Question 11
            //Q11: What is the base class constraint? Write an example.
            // if T is a chiled if this bese class 

            //public class fulltime<T>where T : Parson

            #endregion

            #region Question 12
            //Q12: How do you apply multiple constraints? Write an example.
            //if T is a multiple of these Types like class ,interface , parameter less constractor
            ////public class fulltime<T>where T : Parson,IRepository,new()
            #endregion

            #region Question 13
            //Q13: What does the 'default' keyword do in generics? 
            //will return the defult value of the type at runTime like int =0,string =null 
            #endregion

            #region Question 14
            //Q14: Write a SafeList<T> that returns default when the index is invalid.
            //safeList<int> list = new safeList<int>();
            //list.Add(1);
            //list.Add(2);
            //list.Add(3);
            //list.Add(4);

            //list.PrintList();
            //Console.WriteLine(list.Get(10));
            #endregion

            #region Question 15
            //Q15: What is covariance? Explain the 'out' keyword.
            //i mean T is a output Type only it that can`t be a Result of funvtion (Return type) , in the same away of in inhertants


            #endregion

            #region Question 16
            //Q16: What is contravariance? Explain the 'in' keyword. 
            // mean T is a input only it is a parmater of function ,in the Reverse away inheritance
            #endregion

            #region Question 17
            //Q17: What is the difference between covariance and contravariance ?
            //covariance: Return a data by out , in the same away of in inhertants
            //contravariance: Taka a data by in ,in the Reverse away inheritance
            #endregion

            #region Question 18
            //Q18: How do static members work in generic types?
            //static mempers is creat with any new type, i mean if we have static couter will count from zero with any defferant type 

            #endregion

            #region Question 19
            //Q19: How can you inherit from a generic class?

            //Uses the same : inheritance syntax. In multi-level inheritance,
            //a generic type parameter flows down only if each intermediate class keeps it open and forwards it, if an intermediate class closes it (Person<string>), lower levels don't automatically receive T.
            #endregion

            #region Question 20
            /*Q20: Complete Exercise - Create a generic Cache<TKey, 
            TValue > with Add, Get, Remove, Contains, and expiration support.*/


            #endregion


        }



        public static void Swap<T>(ref T a, ref T b) 
        
        {
            (a, b) = (b, a);
        
        }

        public static T FindMax<T>(T a,T b) where T : IComparable<T> 
        {
            return a.CompareTo(b) > 0 ?a: b;
        }

    }
}
