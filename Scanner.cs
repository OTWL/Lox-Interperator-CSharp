using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Text;


// Import so we do not have to do TokenType.EOF etc.
using static Lox_Interperator.TokenType;

namespace Lox_Interperator
{
    public class Scanner
    {
        // This is the "file" we are lexing
        private readonly string source;

        // Create a token list for all the tokens
        private readonly List<Token> tokens = new List<Token>();

        //Vars to keep track of where the scanner is

        //Points to first char in the lexeme
        private int start = 0;

        //Points to current char in the lexeme
        private int current = 0;

        // Keeps track of the line we are on so we can produce tokens that know their location (error handling)
        private int line = -1;

        //Constructor for the sccanner object taking the source we will be scanning
        public Scanner(string source)
        {
            this.source = source;
        }

        //Create dictornay of all reserved keywords
        private static readonly Dictionary<string, TokenType> keywords;

        static Scanner()
        {
            keywords = new Dictionary<string, TokenType>();
            keywords["and"] = AND;
            keywords["class"] = CLASS;
            keywords["else"] = ELSE;
            keywords["false"] = FALSE;
            keywords["for"] = FOR;
            keywords["fun"] = FUN;
            keywords["if"] = IF;
            keywords["nil"] = NIL;
            keywords["or"] = OR;
            keywords["print"] = PRINT;
            keywords["return"] = RETURN;
            keywords["super"] = SUPER;
            keywords["this"] = THIS;
            keywords["true"] = TRUE;
            keywords["var"] = VAR;
            keywords["while"] = WHILE;
        }


        public List<Token> scanTokens()
        {
            while (!isAtEnd())
            {
                //Start of lexeme
                start = current;

                //Scan the token
                scanToken();
            }

            //Not needed makes parser cleaner
            tokens.Add(new Token(EOF, "", null, line));

            // Return the tokens when we are doen lexing
            return tokens;
        }

        private void scanToken()
        {
            // Return current char then advance
            char c = advance();
            //C is orignal char here
            switch (c)
            {
                case '(': addToken(LEFT_PARAN); break;
                case ')': addToken(RIGHT_PARAN); break;
                case '{': addToken(LEFT_BRACE); break;
                case '}': addToken(RIGHT_BRACE); break;
                case ',': addToken(COMMA); break;
                case '.': addToken(DOT); break;
                case '-': addToken(MINUS); break;
                case '+': addToken(PLUS); break;
                case ';': addToken(SEMICOLON); break;
                case '*': addToken(STAR); break;

                // Operators
                //Check if the operators are alone or combined with their parteners
                case '!':
                    addToken(match('=') ? BANG_EQUAL : BANG);
                    break;
                case '=':
                    addToken(match('=') ? EQUAL_EQUAL : EQUAL);
                    break;
                case '<':
                    addToken(match('=') ? LESS_EQUAL : LESS);
                    break;
                case '>':
                    addToken(match('=') ? GREATER_EQUAL : GREATER);
                    break;
                case '/':
                    if (match('/'))
                    {
                        // A comment goes until the end of the line. We consume the entire line until we are doen with it

                        //If we look ahead and it's not a new line or the end of the file consume it
                        while (peek() != '\n' && !isAtEnd())
                        {
                            advance();
                        }
                    }
                    // /*
                    else if (match('*'))
                    {
                        //Consume until we find */ again
                        multiLine();
                        break;
                    }
                    else
                    {
                        addToken(SLASH);
                    }
                    break;

                // If it's whitespace, fallthourght hit bottom break and do nothing
                case ' ':
                case '\r':
                case '\t':
                    //Ignore whitespace
                    break;

                case '\n':
                    line++;
                    break;

                //String handeling
                case '"': stringLit(); break;

                //Call error if we cannot match anything
                default:
                    if (isDigit(c))
                    {
                        number();
                    }
                    else if (isAlpha(c))
                    {
                        identifier();
                    }
                    else
                    {
                        Lox.error(line, "Unexpected character.");
                    }
                    break;
            }
        }

        private void identifier()
        {
            //If it starts with _ or a letter consume the next char if it is number or letter until it's not
            while (isAlphaNumeric(peek())) advance();
            
            //after scan get what we scanned
            string text = source[start..current];

            // Init token type var
            TokenType type;

            // If not a reserve word, user-defined identifier else it returned a reserved word
            if (!keywords.TryGetValue(text, out type))
            {
                type = IDENTIFIER;
            }
            addToken(type);

        }

        private void multiLine()
        {
            //While not end of file and no */ in sight consume
            while (peek() != '*' && peekNext() != '/' && !isAtEnd()) advance();

            if (peek() == '*' && peekNext() == '/')
            {
                //We know it's end of the comment
                //Consume *
                advance();
                //Consume / so it does not end up as a Slash
                advance();
            }

        }

        private void number()
        {
            // The next digit is a number we consume it
            while (isDigit(peek())) advance();

            // If the next digit is a . and there is a number after it
            if (peek() == '.' && isDigit(peekNext()))
            {
                //consume the .
                advance();

                // Consume all the numbers after the .
                while (isDigit(peek())) advance();
            }

            //Add the token converted to a double
            addToken(NUMBER, Convert.ToDouble(source[start..current]));

        }

        //Handle strings
        private void stringLit()
        {

            // If it's the end of the string or file stop
            while (peek() != '"' && !isAtEnd())
            {
                //If it's the end of the line stop
                if (peek() == '\n') line++;

                //If it's apart of the string consume
                advance();
            }

            //Handle error
            if (isAtEnd())
            {
                // No closing "
                Lox.error(line, "Unterminated string.");
                return;
            }

            //The closing "
            advance();

            //Trim surrounding qoutes therefore -1
            // Second param is length
            int tempStart = start + 1;
            int tempEndRange = current - 1;

            string value = source[tempStart..tempEndRange];
            addToken(STRING, value);
        }

        private bool match(char expected)
        {
            // If the file is at the end it is not the combined version
            if (isAtEnd()) return false;

            // look at the next char to see if it is what we expect ex <=

            //current is the char we have not consumed yet
            if (source[current] != expected) return false;

            // Consume charecter
            ++current;
            return true;
        }

        //Like advance but does not consume the chars
        private char peek()
        {
            // If the file is at the end return null
            if (isAtEnd()) return '\0';
            return source[current];
        }

        // Could do overloading that takes look ahead amount
        private char peekNext()
        {
            // Our of range check
            if (current + 1 >= source.Length) return '\0';
            //return char 2 ahead
            return source[current + 1];
        }

        private bool isAlpha(char c)
        {
            return (c >= 'a' && c <= 'z') ||
                   (c >= 'A' && c <= 'Z') ||
                   c == '_';
        }

        //Both numbers and letters
        private bool isAlphaNumeric(char c)
        {
            return isAlpha(c) || isDigit(c);
        }

        private bool isDigit(char c)
        {
            return c >= '0' && c <= '9';
        }

        private bool isAtEnd()
        {
            // If the current lexeme is greater then the file length we are at the end
            return current >= source.Length;
        }

        //Helpers for scanTokens

        private char advance()
        {
            //Read first character THEN add one
            return source[current++];
        }

        //Nice if token has no literal value + or (
        private void addToken(TokenType type)
        {
            addToken(type, null);
        }

        // overloading
        // Used for tokens that has a literal value
        private void addToken(TokenType type, object literal)
        {
            // Position
            // Use range operator instead of current - start. Do not use ^ as that counts from the end
            string text = source[start..current];
            tokens.Add(new Token(type, text, literal, line));
        }

    }
}
