namespace Day11
{
    public class Instruction
    {
        public Func<long, long> Function { get; set; }
        public Predicate<long> Predicate { get; set; }
        public long Compare { get; set; }
        public FunctionType FunctionType { get; set; }
        public PredicateType PredicateType { get; set; }
        public Instruction(Func<long, long> function, Predicate<long> predicate, FunctionType functionType, PredicateType predicateType, long compare)
        {
            Function = function;
            Predicate = predicate;
            FunctionType = functionType;
            PredicateType = predicateType;
            Compare = compare;
        }
    }
}
