using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C_session03
{
    //public delegate string BookProcessDelegate(Book b);
    public class LibraryEngine
    {
        public static void ProcessBook(List<Book> bList,Func<Book,string> fptr )
        {
            foreach (Book b in bList)
            {
                Console.WriteLine(fptr(b));
            }
        }
    }
}
