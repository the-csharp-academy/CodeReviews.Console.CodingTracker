namespace CodingTracker.Filter;

internal class Parser
{
   List<Token> _tokens;
   int _curIndex;
   bool _expectDateTime; // If true, then are the input parameters 'date' and 'time' available.
                         // Otherwise one can use only the parameter 'val' (duration)

   public Parser (List<Token> tokens, bool expectDateTime)
   {
      _tokens = tokens;
      _expectDateTime = expectDateTime;
   }

   public Expression Parse ()
   {
      Expression expr = ParseExpression ();
      if (!IsAtEnd ())
         throw ParseException.Report (Peek (), "Expression contains unrecognised character");

      return expr;
   }

   Expression ParseExpression ()
   {
      Expression expr = ParseEquality ();

      while (Match (TokenType.And, TokenType.Or))
      {
         Token op = Previous ();
         Expression exprRight = ParseEquality ();
         expr = new BinaryExpr (expr, op, exprRight);
      }

      return expr;
   }

   Expression ParseEquality ()
   {
      Expression expr = ParseComparison ();

      while (Match (TokenType.Equal, TokenType.NotEqual))
      {
         Token op = Previous ();
         Token op_prev = BeforePrevious ();

         Expression exprRight = ParseComparison ();
         BinaryExpr exprBin = new (expr, op, exprRight);
         if (op_prev.Type == TokenType.Date || op_prev.Type == TokenType.Time || op_prev.Type == TokenType.Val)
            exprBin.PrepareDataToCompare (op_prev.Type);

         expr = exprBin;
      }

      return expr;
   }

   Expression ParseComparison ()
   {
      Expression expr = ParseUnary ();

      while (Match (TokenType.Less, TokenType.LessOrEqual, TokenType.Greater, TokenType.GreaterOrEqual))
      {
         Token op = Previous ();
         Token op_prev = BeforePrevious ();

         Expression exprRight = ParseUnary ();
         BinaryExpr exprBin = new (expr, op, exprRight);
         if (op_prev.Type == TokenType.Date || op_prev.Type == TokenType.Time || op_prev.Type == TokenType.Val)
            exprBin.PrepareDataToCompare (op_prev.Type);

         expr = exprBin;
      }

      return expr;
   }

   Expression ParseUnary ()
   {
      if (Match (TokenType.Not))
      {
         Token op = Previous ();
         Expression expr = ParseUnary ();
         return new UnaryExpr (op, expr); 
      }

      return ParsePrimary ();
   }

   Expression ParsePrimary ()
   {
      if (Match (TokenType.Date))
      {
         if (!_expectDateTime)
            throw ParseException.Report (Peek (), "Parameter 'date' is not allowed");

         return new LiteralExpr ("date");
      }

      if (Match (TokenType.Time))
      {
         if (!_expectDateTime)
            throw ParseException.Report (Peek (), "Parameter 'time' is not allowed");

         return new LiteralExpr ("time");
      }

      if (Match (TokenType.Val))
      {
         if (_expectDateTime)
            throw ParseException.Report (Peek (), "Parameter 'val' is not allowed");

         return new LiteralExpr ("val");
      }

      if (Match (TokenType.And))
         return new LiteralExpr ("and");

      if (Match (TokenType.Or))
         return new LiteralExpr ("or");

      if (Match (TokenType.Text))
         return new LiteralExpr (Previous ().Literal);

      if (Match (TokenType.LeftBrace))
      {
         Expression expr = ParseExpression ();
         Consume (TokenType.RightBrace, "Expect ')' after expression.");
         return new GroupingExpr (expr);
      }

      throw ParseException.Report (Peek (), "Expect expression");
   }

   bool Match (params TokenType [] types)
   {
      foreach (var type in types)
      {
         if (Check (type))
         {
            Advance ();
            return true;
         }
      }

      return false;
   }

   bool Check (TokenType type)
   {
      if (IsAtEnd ())
         return false;

      return Peek ().Type == type;
   }

   Token Advance ()
   {
      if (!IsAtEnd ())
         ++_curIndex;

      return Previous ();
   }

   bool IsAtEnd ()
   {
      return Peek ().Type == TokenType.End;
   }

   Token Peek ()
   {
      return _tokens [_curIndex];
   }

   Token Previous ()
   {
      return _tokens [_curIndex - 1];
   }

   Token BeforePrevious ()
   {
      return _tokens [_curIndex - 2];
   }

   Token Consume (TokenType type, string message)
   {
      if (Check (type))
         return Advance ();

      throw ParseException.Report (Peek (), message);
   }
}