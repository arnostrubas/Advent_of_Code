namespace Day10
{
    public class Machine(ushort lights, List<ushort> controls, List<List<int>> int_controls, List<int> voltages)
    {
        public ushort lights { get; private set; } = lights;
        public List<ushort> ushort_controls { get; private set; } = controls;
        public List<List<int>> int_controls { get; private set; } = int_controls;
        public List<int> voltages { get; private set; } = voltages;
        public ushort applyControl(int control_index)
        {
            return (ushort)(this.lights ^ ushort_controls[control_index]);
        }
    }
}