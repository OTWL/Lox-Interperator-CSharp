using System;
using System.Collections.Generic;
using System.Text;

namespace Lox_Interperator
{
    public class Token
    {
        // Read only means values can only be assigned in the constructor
        public readonly TokenType type;
        public readonly string lexeme;
        // Save as an object as it can be a number or a string a bool or null
        public readonly object literal;

        public readonly int line;

        public Token(TokenType type, string lexeme, object literal, int line)
        {
            this.type = type;
            this.lexeme = lexeme;
            this.literal = literal;
            this.line = line;     
        }

        public string toString()
        {
            return type + " " + lexeme + " " + literal;
        }
    }
}
