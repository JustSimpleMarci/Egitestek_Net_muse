namespace Egitestek_Net_muse
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private List<Egitest> egitestek = new List<Egitest>();

        private void FajlBeolvasasa()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Égitestek fájl megnyitása";
            dialog.Filter = "Szövegfájlok (*.txt)|*.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                egitestek.Clear();

                using (StreamReader sr = new StreamReader(dialog.FileName))
                {
                    sr.ReadLine();

                    string? sor;
                    while ((sor = sr.ReadLine()) != null)
                    {
                        if (sor.Length > 0)
                        {
                            egitestek.Add(new Egitest(sor));
                        }
                    }
                }

                MessageBox.Show($"Beolvasott égitestek száma: {egitestek.Count}");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FajlBeolvasasa();
        }
    }
    public class Egitest
    {
        public string Nev { get; set; }
        public string Tipus { get; set; }
        public int Atmero { get; set; }
        public int HoldakSzama { get; set; }
        public int FelfedezesEve { get; set; }
        public string KepUrl { get; set; }

        public Egitest(string sor)
        {
            string[] adatok = sor.Split(':', 6);

            Nev = adatok[0];
            Tipus = adatok[1];
            Atmero = int.Parse(adatok[2]);
            HoldakSzama = int.Parse(adatok[3]);
            FelfedezesEve = int.Parse(adatok[4]);
            KepUrl = adatok[5];
        }
    }
}
