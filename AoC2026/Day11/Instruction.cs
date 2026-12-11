namespace Day11
{
    public class Instruction
    {
        public long ExpressionNumber { get; set; }
        public long? PredicateNumber { get; set; }
        public FunctionType FunctionType { get; set; }
        public PredicateType PredicateType { get; set; }
        public Instruction(long expressionNum, long? predicateNum, FunctionType functionType, PredicateType predicateType)
        {
            ExpressionNumber = expressionNum;
            PredicateNumber = predicateNum;
            FunctionType = functionType;
            PredicateType = predicateType;
        }
        public long Calculate(long value)
        {
            if (FunctionType == FunctionType.minus) return ExpressionNumber - value;
            else return ExpressionNumber + value;
        }

        public bool CanBeExecuted(long value)
        {
            if (PredicateType == PredicateType.no) return true;
            if (PredicateType == PredicateType.higher) return PredicateNumber < value;
            else return PredicateNumber > value;
        }
    }
}
