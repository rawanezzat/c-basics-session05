using System;
using System.Collections.Generic;
using System.Text;

namespace c_basics_session05
{
    internal class Book
    {
        private string password = "secrt";

        internal int copiesInStock =5;

        public string title = "Clean Code";

        public Genre Genre { get; set; }
    }
}
