namespace CodingTracker.Filter;

internal class  ParseException : Exception
{
   public ParseException (string message)
      : base (message)
   { 
   }

   public ParseException (int pos, string posDesc, string message)
      : base ($"Error {posDesc}, Column {pos}: {message}")
   {
   }

   public static ParseException Report (Token token, string message)
   {
      if (token.Type == TokenType.End)
         return new ParseException (token.Position, "at end", message);

      return new ParseException (token.Position, $"at '{token.Lexeme}'", message);
   }
}