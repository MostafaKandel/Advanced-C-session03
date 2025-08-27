using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_C_session03
{
    public class LibraryEngine
    {
        public static void ProcessBook(List<Book> bList, fptr )
        {
            foreach (Book b in bList)
            {
                Console.WriteLine(fptr(b));
            }
        }
    }
}
