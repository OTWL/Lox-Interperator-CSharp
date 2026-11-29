using System;
using System.IO;
using System.Collections.Generic;

namespace Lox_Interperator
{
    public class Lox
    {

        // Bool flag for if the compiler had an error
        static bool hadError = false;

        // How the program runs
        static void Main(string[] args)
        {
            if (args.Length > 1)
            {
                Console.WriteLine("Usage: cslox [script]");
                Environment.Exit(64);
            }
            else if (args.Length == 1)
            {
                // pass the file path
                runFile(args[0]);
            }
            else
            {
                //Enter command line mode
                runPrompt();
            }
        }

        private static void runFile(string filePath)
        {
            //Read all the text from the file
            string content = File.ReadAllText(filePath);

            //Begin lexxing
            run(content);

            // Indicate code has an error do not run it
            if (hadError) Environment.Exit(65);
        }

        private static void runPrompt()
        {
            //Create infinte loop
            while (true)
            {
                //Can add a welcome screen


                //Write to console
                Console.Write("> ");

                //Get user input
                string line = Console.ReadLine();

                //Check if null (Cntrl + D) then exit
                if (line == null || line == "quit" || line == ":q") break;

                //Call tokenizer
                run(line);

                //Clear screen on request
                if (line == "clear" || line == "cls")
                {
                    Console.Clear();
                }

                //If user makes a mistake don't kill the entire session
                hadError = false;
            }
        }

        private static void run(string source)
        {
            // Instasiate Custom scanner Class
            Scanner scanner = new Scanner(source);

            //Scan tokens and return a list of all the tokens
            List<Token> tokens = scanner.scanTokens();

            //Print all the tokens we scanned
            foreach (Token token in tokens)
            {
                Console.WriteLine("Token: " + token.type + " lexeme: " + token.lexeme + " literal: " + token.literal);
            }
        }

        // If we get an error report it
        public static void error(int line, string message)
        {
            report(line, "", message);
        }

        //These functions are seperate as it is good practice to seperate what reports from what generates
        private static void report(int line, string where, string message)
        {
            Console.Error.WriteLine("[line " + line + "] Error" + where + ": " + message);
            hadError = true;
        }
    }
}
