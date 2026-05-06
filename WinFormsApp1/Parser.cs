
using System;
using System.IO;
using System.Runtime.Serialization;
using com.calitha.goldparser.lalr;
using com.calitha.commons;
using System.Windows.Forms;

namespace com.calitha.goldparser
{

    [Serializable()]
    public class SymbolException : System.Exception
    {
        public SymbolException(string message) : base(message)
        {
        }

        public SymbolException(string message,
            Exception inner) : base(message, inner)
        {
        }

        protected SymbolException(SerializationInfo info,
            StreamingContext context) : base(info, context)
        {
        }

    }

    [Serializable()]
    public class RuleException : System.Exception
    {

        public RuleException(string message) : base(message)
        {
        }

        public RuleException(string message,
                             Exception inner) : base(message, inner)
        {
        }

        protected RuleException(SerializationInfo info,
                                StreamingContext context) : base(info, context)
        {
        }

    }

    enum SymbolConstants : int
    {
        SYMBOL_EOF          =  0, // (EOF)
        SYMBOL_ERROR        =  1, // (Error)
        SYMBOL_WHITESPACE   =  2, // Whitespace
        SYMBOL_MINUS        =  3, // '-'
        SYMBOL_MINUSMINUS   =  4, // '--'
        SYMBOL_EXCLAMEQ     =  5, // '!='
        SYMBOL_LPAREN       =  6, // '('
        SYMBOL_RPAREN       =  7, // ')'
        SYMBOL_TIMES        =  8, // '*'
        SYMBOL_TIMESEQ      =  9, // '*='
        SYMBOL_COMMA        = 10, // ','
        SYMBOL_DOT          = 11, // '.'
        SYMBOL_DIV          = 12, // '/'
        SYMBOL_DIVEQ        = 13, // '/='
        SYMBOL_COLONEQ      = 14, // ':='
        SYMBOL_SEMI         = 15, // ';'
        SYMBOL_LBRACE       = 16, // '{'
        SYMBOL_RBRACE       = 17, // '}'
        SYMBOL_PLUS         = 18, // '+'
        SYMBOL_PLUSPLUS     = 19, // '++'
        SYMBOL_PLUSEQ       = 20, // '+='
        SYMBOL_LT           = 21, // '<'
        SYMBOL_LTEQ         = 22, // '<='
        SYMBOL_EQ           = 23, // '='
        SYMBOL_MINUSEQ      = 24, // '-='
        SYMBOL_EQEQ         = 25, // '=='
        SYMBOL_GT           = 26, // '>'
        SYMBOL_GTEQ         = 27, // '>='
        SYMBOL_BOOL         = 28, // bool
        SYMBOL_ELSE         = 29, // else
        SYMBOL_FLOAT64      = 30, // 'float64'
        SYMBOL_FOR          = 31, // for
        SYMBOL_FUNC         = 32, // func
        SYMBOL_ID           = 33, // Id
        SYMBOL_IF           = 34, // if
        SYMBOL_INT          = 35, // int
        SYMBOL_NUMBER       = 36, // Number
        SYMBOL_RANGE        = 37, // range
        SYMBOL_STRING       = 38, // String
        SYMBOL_VAR          = 39, // var
        SYMBOL_ARGLIST      = 40, // <ArgList>
        SYMBOL_ASSIGNSTMT   = 41, // <AssignStmt>
        SYMBOL_CALLSTMT     = 42, // <CallStmt>
        SYMBOL_ELSEPART     = 43, // <ElsePart>
        SYMBOL_EXPR         = 44, // <Expr>
        SYMBOL_FACTOR       = 45, // <Factor>
        SYMBOL_FORCLASSIC   = 46, // <ForClassic>
        SYMBOL_FORINFINITE  = 47, // <ForInfinite>
        SYMBOL_FORRANGE     = 48, // <ForRange>
        SYMBOL_FORWHILE     = 49, // <ForWhile>
        SYMBOL_FUNCDECL     = 50, // <FuncDecl>
        SYMBOL_IFSTMT       = 51, // <IfStmt>
        SYMBOL_INCDECSTMT   = 52, // <IncDecStmt>
        SYMBOL_PARAM        = 53, // <Param>
        SYMBOL_PARAMLIST    = 54, // <ParamList>
        SYMBOL_RELOP        = 55, // <RelOp>
        SYMBOL_SHORTDECSTMT = 56, // <ShortDecStmt>
        SYMBOL_STMT         = 57, // <Stmt>
        SYMBOL_STMTLIST     = 58, // <StmtList>
        SYMBOL_TERM         = 59, // <Term>
        SYMBOL_TYPE         = 60, // <Type>
        SYMBOL_VARDECSTMT   = 61  // <VarDecStmt>
    };

    enum RuleConstants : int
    {
        RULE_STMTLIST                                                        =  0, // <StmtList> ::= <Stmt> <StmtList>
        RULE_STMTLIST2                                                       =  1, // <StmtList> ::= <Stmt>
        RULE_STMT                                                            =  2, // <Stmt> ::= <VarDecStmt>
        RULE_STMT2                                                           =  3, // <Stmt> ::= <ShortDecStmt>
        RULE_STMT3                                                           =  4, // <Stmt> ::= <AssignStmt>
        RULE_STMT4                                                           =  5, // <Stmt> ::= <IncDecStmt>
        RULE_STMT5                                                           =  6, // <Stmt> ::= <IfStmt>
        RULE_STMT6                                                           =  7, // <Stmt> ::= <ForClassic>
        RULE_STMT7                                                           =  8, // <Stmt> ::= <ForWhile>
        RULE_STMT8                                                           =  9, // <Stmt> ::= <ForRange>
        RULE_STMT9                                                           = 10, // <Stmt> ::= <ForInfinite>
        RULE_STMT10                                                          = 11, // <Stmt> ::= <FuncDecl>
        RULE_STMT11                                                          = 12, // <Stmt> ::= <CallStmt>
        RULE_VARDECSTMT_VAR_ID                                               = 13, // <VarDecStmt> ::= var Id <Type>
        RULE_VARDECSTMT_VAR_ID_EQ                                            = 14, // <VarDecStmt> ::= var Id <Type> '=' <Expr>
        RULE_SHORTDECSTMT_ID_COLONEQ                                         = 15, // <ShortDecStmt> ::= Id ':=' <Expr>
        RULE_TYPE_INT                                                        = 16, // <Type> ::= int
        RULE_TYPE_FLOAT64                                                    = 17, // <Type> ::= 'float64'
        RULE_TYPE_STRING                                                     = 18, // <Type> ::= String
        RULE_TYPE_BOOL                                                       = 19, // <Type> ::= bool
        RULE_ASSIGNSTMT_ID_EQ                                                = 20, // <AssignStmt> ::= Id '=' <Expr>
        RULE_ASSIGNSTMT_ID_PLUSEQ                                            = 21, // <AssignStmt> ::= Id '+=' <Expr>
        RULE_ASSIGNSTMT_ID_MINUSEQ                                           = 22, // <AssignStmt> ::= Id '-=' <Expr>
        RULE_ASSIGNSTMT_ID_TIMESEQ                                           = 23, // <AssignStmt> ::= Id '*=' <Expr>
        RULE_ASSIGNSTMT_ID_DIVEQ                                             = 24, // <AssignStmt> ::= Id '/=' <Expr>
        RULE_INCDECSTMT_ID_PLUSPLUS                                          = 25, // <IncDecStmt> ::= Id '++'
        RULE_INCDECSTMT_ID_MINUSMINUS                                        = 26, // <IncDecStmt> ::= Id '--'
        RULE_EXPR_PLUS                                                       = 27, // <Expr> ::= <Expr> '+' <Term>
        RULE_EXPR_MINUS                                                      = 28, // <Expr> ::= <Expr> '-' <Term>
        RULE_EXPR                                                            = 29, // <Expr> ::= <Term>
        RULE_TERM_TIMES                                                      = 30, // <Term> ::= <Term> '*' <Factor>
        RULE_TERM_DIV                                                        = 31, // <Term> ::= <Term> '/' <Factor>
        RULE_TERM                                                            = 32, // <Term> ::= <Factor>
        RULE_FACTOR_LPAREN_RPAREN                                            = 33, // <Factor> ::= '(' <Expr> ')'
        RULE_FACTOR_ID                                                       = 34, // <Factor> ::= Id
        RULE_FACTOR_NUMBER                                                   = 35, // <Factor> ::= Number
        RULE_FACTOR_STRING                                                   = 36, // <Factor> ::= String
        RULE_IFSTMT_IF_LBRACE_RBRACE                                         = 37, // <IfStmt> ::= if <Expr> <RelOp> <Expr> '{' <StmtList> '}'
        RULE_IFSTMT_IF_LBRACE_RBRACE2                                        = 38, // <IfStmt> ::= if <Expr> <RelOp> <Expr> '{' <StmtList> '}' <ElsePart>
        RULE_ELSEPART_ELSE_LBRACE_RBRACE                                     = 39, // <ElsePart> ::= else '{' <StmtList> '}'
        RULE_ELSEPART_ELSE_IF_LBRACE_RBRACE                                  = 40, // <ElsePart> ::= else if <Expr> <RelOp> <Expr> '{' <StmtList> '}'
        RULE_ELSEPART_ELSE_IF_LBRACE_RBRACE2                                 = 41, // <ElsePart> ::= else if <Expr> <RelOp> <Expr> '{' <StmtList> '}' <ElsePart>
        RULE_RELOP_EQEQ                                                      = 42, // <RelOp> ::= '=='
        RULE_RELOP_EXCLAMEQ                                                  = 43, // <RelOp> ::= '!='
        RULE_RELOP_LT                                                        = 44, // <RelOp> ::= '<'
        RULE_RELOP_GT                                                        = 45, // <RelOp> ::= '>'
        RULE_RELOP_LTEQ                                                      = 46, // <RelOp> ::= '<='
        RULE_RELOP_GTEQ                                                      = 47, // <RelOp> ::= '>='
        RULE_FORCLASSIC_FOR_ID_COLONEQ_SEMI_SEMI_ID_PLUSPLUS_LBRACE_RBRACE   = 48, // <ForClassic> ::= for Id ':=' <Expr> ';' <Expr> <RelOp> <Expr> ';' Id '++' '{' <StmtList> '}'
        RULE_FORCLASSIC_FOR_ID_COLONEQ_SEMI_SEMI_ID_MINUSMINUS_LBRACE_RBRACE = 49, // <ForClassic> ::= for Id ':=' <Expr> ';' <Expr> <RelOp> <Expr> ';' Id '--' '{' <StmtList> '}'
        RULE_FORCLASSIC_FOR_ID_COLONEQ_SEMI_SEMI_LBRACE_RBRACE               = 50, // <ForClassic> ::= for Id ':=' <Expr> ';' <Expr> <RelOp> <Expr> ';' <AssignStmt> '{' <StmtList> '}'
        RULE_FORWHILE_FOR_LBRACE_RBRACE                                      = 51, // <ForWhile> ::= for <Expr> <RelOp> <Expr> '{' <StmtList> '}'
        RULE_FORRANGE_FOR_ID_COMMA_ID_COLONEQ_RANGE_ID_LBRACE_RBRACE         = 52, // <ForRange> ::= for Id ',' Id ':=' range Id '{' <StmtList> '}'
        RULE_FORINFINITE_FOR_LBRACE_RBRACE                                   = 53, // <ForInfinite> ::= for '{' <StmtList> '}'
        RULE_FUNCDECL_FUNC_ID_LPAREN_RPAREN_LBRACE_RBRACE                    = 54, // <FuncDecl> ::= func Id '(' ')' '{' <StmtList> '}'
        RULE_FUNCDECL_FUNC_ID_LPAREN_RPAREN_LBRACE_RBRACE2                   = 55, // <FuncDecl> ::= func Id '(' ')' <Type> '{' <StmtList> '}'
        RULE_FUNCDECL_FUNC_ID_LPAREN_RPAREN_LBRACE_RBRACE3                   = 56, // <FuncDecl> ::= func Id '(' <ParamList> ')' '{' <StmtList> '}'
        RULE_FUNCDECL_FUNC_ID_LPAREN_RPAREN_LBRACE_RBRACE4                   = 57, // <FuncDecl> ::= func Id '(' <ParamList> ')' <Type> '{' <StmtList> '}'
        RULE_PARAMLIST                                                       = 58, // <ParamList> ::= <Param>
        RULE_PARAMLIST_COMMA                                                 = 59, // <ParamList> ::= <Param> ',' <ParamList>
        RULE_PARAM_ID                                                        = 60, // <Param> ::= Id <Type>
        RULE_CALLSTMT_ID_LPAREN_RPAREN                                       = 61, // <CallStmt> ::= Id '(' ')'
        RULE_CALLSTMT_ID_LPAREN_RPAREN2                                      = 62, // <CallStmt> ::= Id '(' <ArgList> ')'
        RULE_CALLSTMT_ID_DOT_ID_LPAREN_RPAREN                                = 63, // <CallStmt> ::= Id '.' Id '(' ')'
        RULE_CALLSTMT_ID_DOT_ID_LPAREN_RPAREN2                               = 64, // <CallStmt> ::= Id '.' Id '(' <ArgList> ')'
        RULE_ARGLIST                                                         = 65, // <ArgList> ::= <Expr>
        RULE_ARGLIST_COMMA                                                   = 66  // <ArgList> ::= <Expr> ',' <ArgList>
    };

    public class MyParser
    {
        private LALRParser parser;
        ListBox lst;
        public MyParser(string filename,ListBox lst )
        {
            FileStream stream = new FileStream(filename,
                                               FileMode.Open, 
                                               FileAccess.Read, 
                                               FileShare.Read);
            this.lst = lst;
            Init(stream);
            stream.Close();
        }

        public MyParser(string baseName, string resourceName)
        {
            byte[] buffer = ResourceUtil.GetByteArrayResource(
                System.Reflection.Assembly.GetExecutingAssembly(),
                baseName,
                resourceName);
            MemoryStream stream = new MemoryStream(buffer);
            Init(stream);
            stream.Close();
        }

        public MyParser(Stream stream)
        {
            Init(stream);
        }

        private void Init(Stream stream)
        {
            CGTReader reader = new CGTReader(stream);
            parser = reader.CreateNewParser();
            parser.TrimReductions = false;
            parser.StoreTokens = LALRParser.StoreTokensMode.NoUserObject;

            parser.OnTokenError += new LALRParser.TokenErrorHandler(TokenErrorEvent);
            parser.OnParseError += new LALRParser.ParseErrorHandler(ParseErrorEvent);
        }

        public void Parse(string source)
        {
            NonterminalToken token = parser.Parse(source);
            if (token != null)
            {
                Object obj = CreateObject(token);
                //todo: Use your object any way you like
            }
        }

        private Object CreateObject(Token token)
        {
            if (token is TerminalToken)
                return CreateObjectFromTerminal((TerminalToken)token);
            else
                return CreateObjectFromNonterminal((NonterminalToken)token);
        }

        private Object CreateObjectFromTerminal(TerminalToken token)
        {
            switch (token.Symbol.Id)
            {
                case (int)SymbolConstants.SYMBOL_EOF :
                //(EOF)
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ERROR :
                //(Error)
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_WHITESPACE :
                //Whitespace
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_MINUS :
                //'-'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_MINUSMINUS :
                //'--'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EXCLAMEQ :
                //'!='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LPAREN :
                //'('
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RPAREN :
                //')'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_TIMES :
                //'*'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_TIMESEQ :
                //'*='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_COMMA :
                //','
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DOT :
                //'.'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DIV :
                //'/'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_DIVEQ :
                //'/='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_COLONEQ :
                //':='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SEMI :
                //';'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LBRACE :
                //'{'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RBRACE :
                //'}'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PLUS :
                //'+'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PLUSPLUS :
                //'++'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PLUSEQ :
                //'+='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LT :
                //'<'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_LTEQ :
                //'<='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EQ :
                //'='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_MINUSEQ :
                //'-='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EQEQ :
                //'=='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_GT :
                //'>'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_GTEQ :
                //'>='
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_BOOL :
                //bool
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ELSE :
                //else
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FLOAT64 :
                //'float64'
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FOR :
                //for
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FUNC :
                //func
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ID :
                //Id
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_IF :
                //if
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_INT :
                //int
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_NUMBER :
                //Number
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RANGE :
                //range
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_STRING :
                //String
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_VAR :
                //var
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ARGLIST :
                //<ArgList>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ASSIGNSTMT :
                //<AssignStmt>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_CALLSTMT :
                //<CallStmt>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_ELSEPART :
                //<ElsePart>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_EXPR :
                //<Expr>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FACTOR :
                //<Factor>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FORCLASSIC :
                //<ForClassic>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FORINFINITE :
                //<ForInfinite>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FORRANGE :
                //<ForRange>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FORWHILE :
                //<ForWhile>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_FUNCDECL :
                //<FuncDecl>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_IFSTMT :
                //<IfStmt>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_INCDECSTMT :
                //<IncDecStmt>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PARAM :
                //<Param>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_PARAMLIST :
                //<ParamList>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_RELOP :
                //<RelOp>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_SHORTDECSTMT :
                //<ShortDecStmt>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_STMT :
                //<Stmt>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_STMTLIST :
                //<StmtList>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_TERM :
                //<Term>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_TYPE :
                //<Type>
                //todo: Create a new object that corresponds to the symbol
                return null;

                case (int)SymbolConstants.SYMBOL_VARDECSTMT :
                //<VarDecStmt>
                //todo: Create a new object that corresponds to the symbol
                return null;

            }
            throw new SymbolException("Unknown symbol");
        }

        public Object CreateObjectFromNonterminal(NonterminalToken token)
        {
            switch (token.Rule.Id)
            {
                case (int)RuleConstants.RULE_STMTLIST :
                //<StmtList> ::= <Stmt> <StmtList>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMTLIST2 :
                //<StmtList> ::= <Stmt>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT :
                //<Stmt> ::= <VarDecStmt>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT2 :
                //<Stmt> ::= <ShortDecStmt>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT3 :
                //<Stmt> ::= <AssignStmt>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT4 :
                //<Stmt> ::= <IncDecStmt>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT5 :
                //<Stmt> ::= <IfStmt>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT6 :
                //<Stmt> ::= <ForClassic>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT7 :
                //<Stmt> ::= <ForWhile>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT8 :
                //<Stmt> ::= <ForRange>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT9 :
                //<Stmt> ::= <ForInfinite>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT10 :
                //<Stmt> ::= <FuncDecl>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_STMT11 :
                //<Stmt> ::= <CallStmt>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VARDECSTMT_VAR_ID :
                //<VarDecStmt> ::= var Id <Type>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_VARDECSTMT_VAR_ID_EQ :
                //<VarDecStmt> ::= var Id <Type> '=' <Expr>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_SHORTDECSTMT_ID_COLONEQ :
                //<ShortDecStmt> ::= Id ':=' <Expr>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_TYPE_INT :
                //<Type> ::= int
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_TYPE_FLOAT64 :
                //<Type> ::= 'float64'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_TYPE_STRING :
                //<Type> ::= String
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_TYPE_BOOL :
                //<Type> ::= bool
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ASSIGNSTMT_ID_EQ :
                //<AssignStmt> ::= Id '=' <Expr>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ASSIGNSTMT_ID_PLUSEQ :
                //<AssignStmt> ::= Id '+=' <Expr>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ASSIGNSTMT_ID_MINUSEQ :
                //<AssignStmt> ::= Id '-=' <Expr>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ASSIGNSTMT_ID_TIMESEQ :
                //<AssignStmt> ::= Id '*=' <Expr>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ASSIGNSTMT_ID_DIVEQ :
                //<AssignStmt> ::= Id '/=' <Expr>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_INCDECSTMT_ID_PLUSPLUS :
                //<IncDecStmt> ::= Id '++'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_INCDECSTMT_ID_MINUSMINUS :
                //<IncDecStmt> ::= Id '--'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_EXPR_PLUS :
                //<Expr> ::= <Expr> '+' <Term>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_EXPR_MINUS :
                //<Expr> ::= <Expr> '-' <Term>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_EXPR :
                //<Expr> ::= <Term>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_TERM_TIMES :
                //<Term> ::= <Term> '*' <Factor>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_TERM_DIV :
                //<Term> ::= <Term> '/' <Factor>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_TERM :
                //<Term> ::= <Factor>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FACTOR_LPAREN_RPAREN :
                //<Factor> ::= '(' <Expr> ')'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FACTOR_ID :
                //<Factor> ::= Id
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FACTOR_NUMBER :
                //<Factor> ::= Number
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FACTOR_STRING :
                //<Factor> ::= String
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_IFSTMT_IF_LBRACE_RBRACE :
                //<IfStmt> ::= if <Expr> <RelOp> <Expr> '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_IFSTMT_IF_LBRACE_RBRACE2 :
                //<IfStmt> ::= if <Expr> <RelOp> <Expr> '{' <StmtList> '}' <ElsePart>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ELSEPART_ELSE_LBRACE_RBRACE :
                //<ElsePart> ::= else '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ELSEPART_ELSE_IF_LBRACE_RBRACE :
                //<ElsePart> ::= else if <Expr> <RelOp> <Expr> '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ELSEPART_ELSE_IF_LBRACE_RBRACE2 :
                //<ElsePart> ::= else if <Expr> <RelOp> <Expr> '{' <StmtList> '}' <ElsePart>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_RELOP_EQEQ :
                //<RelOp> ::= '=='
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_RELOP_EXCLAMEQ :
                //<RelOp> ::= '!='
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_RELOP_LT :
                //<RelOp> ::= '<'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_RELOP_GT :
                //<RelOp> ::= '>'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_RELOP_LTEQ :
                //<RelOp> ::= '<='
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_RELOP_GTEQ :
                //<RelOp> ::= '>='
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FORCLASSIC_FOR_ID_COLONEQ_SEMI_SEMI_ID_PLUSPLUS_LBRACE_RBRACE :
                //<ForClassic> ::= for Id ':=' <Expr> ';' <Expr> <RelOp> <Expr> ';' Id '++' '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FORCLASSIC_FOR_ID_COLONEQ_SEMI_SEMI_ID_MINUSMINUS_LBRACE_RBRACE :
                //<ForClassic> ::= for Id ':=' <Expr> ';' <Expr> <RelOp> <Expr> ';' Id '--' '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FORCLASSIC_FOR_ID_COLONEQ_SEMI_SEMI_LBRACE_RBRACE :
                //<ForClassic> ::= for Id ':=' <Expr> ';' <Expr> <RelOp> <Expr> ';' <AssignStmt> '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FORWHILE_FOR_LBRACE_RBRACE :
                //<ForWhile> ::= for <Expr> <RelOp> <Expr> '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FORRANGE_FOR_ID_COMMA_ID_COLONEQ_RANGE_ID_LBRACE_RBRACE :
                //<ForRange> ::= for Id ',' Id ':=' range Id '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FORINFINITE_FOR_LBRACE_RBRACE :
                //<ForInfinite> ::= for '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FUNCDECL_FUNC_ID_LPAREN_RPAREN_LBRACE_RBRACE :
                //<FuncDecl> ::= func Id '(' ')' '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FUNCDECL_FUNC_ID_LPAREN_RPAREN_LBRACE_RBRACE2 :
                //<FuncDecl> ::= func Id '(' ')' <Type> '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FUNCDECL_FUNC_ID_LPAREN_RPAREN_LBRACE_RBRACE3 :
                //<FuncDecl> ::= func Id '(' <ParamList> ')' '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_FUNCDECL_FUNC_ID_LPAREN_RPAREN_LBRACE_RBRACE4 :
                //<FuncDecl> ::= func Id '(' <ParamList> ')' <Type> '{' <StmtList> '}'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PARAMLIST :
                //<ParamList> ::= <Param>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PARAMLIST_COMMA :
                //<ParamList> ::= <Param> ',' <ParamList>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_PARAM_ID :
                //<Param> ::= Id <Type>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_CALLSTMT_ID_LPAREN_RPAREN :
                //<CallStmt> ::= Id '(' ')'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_CALLSTMT_ID_LPAREN_RPAREN2 :
                //<CallStmt> ::= Id '(' <ArgList> ')'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_CALLSTMT_ID_DOT_ID_LPAREN_RPAREN :
                //<CallStmt> ::= Id '.' Id '(' ')'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_CALLSTMT_ID_DOT_ID_LPAREN_RPAREN2 :
                //<CallStmt> ::= Id '.' Id '(' <ArgList> ')'
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ARGLIST :
                //<ArgList> ::= <Expr>
                //todo: Create a new object using the stored tokens.
                return null;

                case (int)RuleConstants.RULE_ARGLIST_COMMA :
                //<ArgList> ::= <Expr> ',' <ArgList>
                //todo: Create a new object using the stored tokens.
                return null;

            }
            throw new RuleException("Unknown rule");
        }

        private void TokenErrorEvent(LALRParser parser, TokenErrorEventArgs args)
        {
            string message = "Token error with input: '"+args.Token.ToString()+"'";
            //todo: Report message to UI?
        }

        private void ParseErrorEvent(LALRParser parser, ParseErrorEventArgs args)
        {
            string message = "Parse error caused by token: '"+args.UnexpectedToken.ToString()+"in line: "+args.UnexpectedToken.Location.LineNr;
            lst.Items.Add(message);
            string m2=args.ExpectedTokens.ToString();
            lst.Items.Add(m2);  
            //todo: Report message to UI?

        }

    }
}
