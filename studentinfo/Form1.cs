namespace studentinfo
{
    public partial class Form1 : Form
    {
        public static object? Student_List { get; internal set; }
        public static object? Students { get; internal set; }
        public static IEnumerable<object> Student { get; internal set; }

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student_Registrationnn studentForm = new Student_Registrationnn();
            studentForm.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Student_List Student_list = new Student_List();
            Student_list.Show();
        }
    }
}
