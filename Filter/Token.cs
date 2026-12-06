namespace CodingTracker.Filter;

public enum TokenType
{
   LeftBrace,
   RightBrace,
   Equal,
   NotEqual,
   Less,
   Greater,
   LessOrEqual,
   GreaterOrEqual,
   Text,
   And,
   Or,
   Not,
   Date,
   Time,
   Val,
   End
};

public class Token
{
   public TokenType Type;
   public string Lexeme;

   public string? Literal;
   public int Position;

   public Token (TokenType type, string lexeme, string? literal, int position)
   {
      Type = type;
      Lexeme = lexeme;
      Literal = literal;
      Position = position;
   }
}