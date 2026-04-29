namespace Abbigliamento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> nome = new List<string>();
            List<string> cat = new List<string>();
            List<double> prezzo = new List<double>();
            List<bool> disponibilita = new List<bool>();
            double prezzotot = 0;
            double mediaprezzo = 0;
            int count = 0;
            string[] data = File.ReadAllLines("prodotti_abbigliamento.csv");
            for (int i = 1; i < data.Length; i++)
            {
                string[] riga = data[i].Split(",");
                nome.Add(riga[1]);
                cat.Add(riga[2]);
                string prezzosost = riga[3].Replace(".", ",");
                prezzo.Add(Convert.ToDouble(prezzosost));
                if (riga[4] == "Non disponibile")
                {
                    disponibilita.Add(false);
                    count++;
                }
                else
                {
                    disponibilita.Add(true);
                }

            }
            for (int i = 0; i < prezzo.Count; i++)
            {

                prezzotot = prezzotot + prezzo[i];
                mediaprezzo = prezzotot / i;
            }

            List<string> categorie = new List<string>();
            for (int i = 0; i < categorie.Count; i++)
            {
                if (categorie.Contains(categorie[i]) != false)
                {
                    categorie.Add(categorie[i]);
                }
            }

            string filepat = "prodotti_abbigliamento_aggiornati.csv";
            if (!File.Exists(filepat))
            {
                File.Create(filepat);
            }
            List<double> prezziAumentati = new List<double>();
            string[] file2 = File.ReadAllLines("prodotti_abbigliamento.csv");
            File.WriteAllLines(filepat, file2);
            double p = 0;
            for (int i = 0; i < prezziAumentati.Count; i++)
            {
                double prezziTemporaneo = 0;
                prezziTemporaneo = (prezzo[i] * 10) / 100;
                prezziAumentati.Add(prezziTemporaneo);

            }
            using (StreamWriter sw = new StreamWriter(filepat, true))
            {
                sw.WriteLine("ID,Nomi,Categorie,Prezzi,Disponibilita");
                for (int i = 0; i < prezziAumentati.Count; i++)
                {
                    sw.WriteLine($"{i + 1},{nome[i]},{cat[i]},{disponibilita[i]},{prezziAumentati[i]}");
                }
            }
            Console.WriteLine("costo  media totale dei vestiti è : " + mediaprezzo);
            Console.WriteLine("numero totale di prodotti non disponibili : " + count);
            Console.WriteLine("ci sono : " + categorie + " categorie");


        }
    }
}
namespace Abbigliamento
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> nome = new List<string>();
            List<string> cat = new List<string>();
            List<double> prezzo = new List<double>();
            List<bool> disponibilita = new List<bool>();
            double prezzotot = 0;
            double mediaprezzo = 0;
            int count = 0;
            string[] data = File.ReadAllLines("prodotti_abbigliamento.csv");
            for (int i = 1; i < data.Length; i++)
            {
                string[] riga = data[i].Split(",");
                nome.Add(riga[1]);
                cat.Add(riga[2]);
                string prezzosost = riga[3].Replace(".", ",");
                prezzo.Add(Convert.ToDouble(prezzosost));
                if (riga[4] == "Non disponibile")
                {
                    disponibilita.Add(false);
                    count++;
                }
                else
                {
                    disponibilita.Add(true);
                }

            }
            for (int i = 0; i < prezzo.Count; i++)
            {

                prezzotot = prezzotot + prezzo[i];
                mediaprezzo = prezzotot / i;
            }

            List<string> categorie = new List<string>();
            for (int i = 0; i < categorie.Count; i++)
            {
                if (categorie.Contains(categorie[i]) != false)
                {
                    categorie.Add(categorie[i]);
                }
            }

            string filepat = "prodotti_abbigliamento_aggiornati.csv";
            if (!File.Exists(filepat))
            {
                File.Create(filepat);
            }
            List<double> prezziAumentati = new List<double>();
            string[] file2 = File.ReadAllLines("prodotti_abbigliamento.csv");
            File.WriteAllLines(filepat, file2);
            double p = 0;
            for (int i = 0; i < prezziAumentati.Count; i++)
            {
                double prezziTemporaneo = 0;
                prezziTemporaneo = (prezzo[i] * 10) / 100;
                prezziAumentati.Add(prezziTemporaneo);

            }
            using (StreamWriter sw = new StreamWriter(filepat, true))
            {
                sw.WriteLine("ID,Nomi,Categorie,Prezzi,Disponibilita");
                for (int i = 0; i < prezziAumentati.Count; i++)
                {
                    sw.WriteLine($"{i + 1},{nome[i]},{cat[i]},{disponibilita[i]},{prezziAumentati[i]}");
                }
            }
            Console.WriteLine("costo  media totale dei vestiti è : " + mediaprezzo);
            Console.WriteLine("numero totale di prodotti non disponibili : " + count);
            Console.WriteLine("ci sono : " + categorie + " categorie");


        }
    }
}