using System;
using System.Collections.Generic;
using System.Text;

namespace Lox_Interperator
{
    public enum TokenType
    {
        // Single Char token
        LEFT_PARAN, RIGHT_PARAN, LEFT_BRACE, RIGHT_BRACE,
        COMMA, DOT, MINUS, PLUS, SEMICOLON, SLASH, STAR,

        // 1 or 2 char tokens
        BANG, BANG_EQUAL, EQUAL, EQUAL_EQUAL,
        GREATER, GREATER_EQUAL,
        LESS, LESS_EQUAL,

        //Literals (

        IDENTIFIER, STRING, NUMBER,

        //Key words

        AND, CLASS, ELSE, TRUE, FALSE, FUN, FOR, IF, NIL, OR, PRINT, RETURN, SUPER, THIS, VAR, WHILE,

        EOF

    }
}
