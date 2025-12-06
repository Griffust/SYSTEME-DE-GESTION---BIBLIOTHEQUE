using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BibliothequeNumerique
{
   
    public abstract class Document
    {
        public Guid Id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int Annee { get; set; }

        protected Document(string titre, string auteur, int annee)
        {
            Id = Guid.NewGuid();
            Titre = titre;
            Auteur = auteur;
            Annee = annee;
        }

        // Constructeur
        protected Document(Guid id, string titre, string auteur, int annee)
        {
            Id = id;
            Titre = titre;
            Auteur = auteur;
            Annee = annee;
        }

        public abstract void AfficherDetails();

        internal abstract string GetTypeDocument();
        internal abstract string GetProprieteSpecifique();
    }

    public class Livre : Document
    {
        public int NombrePages { get; set; }

        public Livre(string titre, string auteur, int annee, int nombrePages)
            : base(titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public Livre(Guid id, string titre, string auteur, int annee, int nombrePages)
            : base(id, titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[LIVRE] {Titre}");
            Console.WriteLine($"  ID: {Id}");
            Console.WriteLine($"  Auteur: {Auteur}");
            Console.WriteLine($"  Annee: {Annee}");
            Console.WriteLine($"  Nombre de pages: {NombrePages}");
        }

        internal override string GetTypeDocument() => "Livre";
        internal override string GetProprieteSpecifique() => NombrePages.ToString();
    }

    
    public class Magazine : Document
    {
        public int Numero { get; set; }

        public Magazine(string titre, string auteur, int annee, int numero)
            : base(titre, auteur, annee)
        {
            Numero = numero;
        }

        public Magazine(Guid id, string titre, string auteur, int annee, int numero)
            : base(id, titre, auteur, annee)
        {
            Numero = numero;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[MAGAZINE] {Titre}");
            Console.WriteLine($"  ID: {Id}");
            Console.WriteLine($"  Auteur: {Auteur}");
            Console.WriteLine($"  Annee: {Annee}");
            Console.WriteLine($"  Numero: {Numero}");
        }

        internal override string GetTypeDocument() => "Magazine";
        internal override string GetProprieteSpecifique() => Numero.ToString();
    }

    
    public class DocumentPDF : Document
    {
        public double TailleEnMo { get; set; }

        public DocumentPDF(string titre, string auteur, int annee, double tailleEnMo)
            : base(titre, auteur, annee)
        {
            TailleEnMo = tailleEnMo;
        }

        public DocumentPDF(Guid id, string titre, string auteur, int annee, double tailleEnMo)
            : base(id, titre, auteur, annee)
        {
            TailleEnMo = tailleEnMo;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[PDF] {Titre}");
            Console.WriteLine($"  ID: {Id}");
            Console.WriteLine($"  Auteur: {Auteur}");
            Console.WriteLine($"  Annee: {Annee}");
            Console.WriteLine($"  Taille: {TailleEnMo} Mo");
        }

        internal override string GetTypeDocument() => "DocumentPDF";
        internal override string GetProprieteSpecifique() => TailleEnMo.ToString();
    }


    public class DocumentNonTrouveException : Exception
    {
        public DocumentNonTrouveException(string message) : base(message) { }
    }

    public class Bibliotheque
    {
        private List<Document> documents;

        public Bibliotheque()
        {
            documents = new List<Document>();
        }

        public void AjouterDocument(Document d)
        {
            if (d == null)
                throw new ArgumentNullException(nameof(d), "Le document ne peut pas etre null");

            documents.Add(d);
            Console.WriteLine($"Document '{d.Titre}' ajoute avec succes!");
        }

        public void SupprimerDocument(Guid id)
        {
            var document = documents.FirstOrDefault(d => d.Id == id);

            if (document == null)
                throw new DocumentNonTrouveException($"Aucun document trouve avec l'ID: {id}");

            documents.Remove(document);
            Console.WriteLine($"Document '{document.Titre}' supprime avec succes!");
        }

        public List<Document> Rechercher(string motCle)
        {
            if (string.IsNullOrWhiteSpace(motCle))
                throw new ArgumentException("Le mot-cle ne peut pas etre vide");

            var resultats = documents.Where(d =>
                d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            if (resultats.Count == 0)
                throw new DocumentNonTrouveException($"Aucun document trouve avec le mot-cle: '{motCle}'");

            return resultats;
        }

        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("La bibliotheque est vide.");
                return;
            }

            Console.WriteLine($"\n=== BIBLIOTHEQUE ({documents.Count} document(s)) ===\n");
            foreach (var doc in documents)
            {
                doc.AfficherDetails();
                Console.WriteLine();
            }
        }

        public void Sauvegarder(string cheminFichier)
        {
            try
            {
                // Utilisation de 'using' pour liberer automatiquement les ressources
                using (FileStream fs = new FileStream(cheminFichier, FileMode.Create, FileAccess.Write))
                using (StreamWriter writer = new StreamWriter(fs))
                {
                    foreach (var doc in documents)
                    {
                        // Format CSV: Type;Id;Titre;Auteur;Annee;ProprieteSpecifique
                        string ligne = $"{doc.GetTypeDocument()};{doc.Id};{doc.Titre};{doc.Auteur};{doc.Annee};{doc.GetProprieteSpecifique()}";
                        writer.WriteLine(ligne);
                    }
                }
                Console.WriteLine($"Bibliotheque sauvegardee dans '{cheminFichier}'");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Erreur: Acces refuse au fichier. {ex.Message}");
                throw;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Erreur d'acces au fichier: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la sauvegarde: {ex.Message}");
                throw;
            }
        }

        public void Charger(string cheminFichier)
        {
            if (!File.Exists(cheminFichier))
                throw new FileNotFoundException($"Le fichier '{cheminFichier}' n'existe pas.");

            try
            {
                documents.Clear();
                int ligneNumero = 0;

                // Utilisation de 'using' pour liberer automatiquement les ressources
                using (FileStream fs = new FileStream(cheminFichier, FileMode.Open, FileAccess.Read))
                using (StreamReader reader = new StreamReader(fs))
                {
                    string ligne;
                    while ((ligne = reader.ReadLine()) != null)
                    {
                        ligneNumero++;

                        if (string.IsNullOrWhiteSpace(ligne))
                            continue;

                        try
                        {
                            var parties = ligne.Split(';');

                            if (parties.Length != 6)
                                throw new FormatException($"Format incorrect a la ligne {ligneNumero}. Attendu: 6 champs, recu: {parties.Length}");

                            string type = parties[0];
                            Guid id = Guid.Parse(parties[1]);
                            string titre = parties[2];
                            string auteur = parties[3];
                            int annee = int.Parse(parties[4]);
                            string proprieteSpecifique = parties[5];

                            Document doc = type switch
                            {
                                "Livre" => new Livre(id, titre, auteur, annee, int.Parse(proprieteSpecifique)),
                                "Magazine" => new Magazine(id, titre, auteur, annee, int.Parse(proprieteSpecifique)),
                                "DocumentPDF" => new DocumentPDF(id, titre, auteur, annee, double.Parse(proprieteSpecifique)),
                                _ => throw new FormatException($"Type de document inconnu: '{type}' a la ligne {ligneNumero}")
                            };

                            documents.Add(doc);
                        }
                        catch (FormatException ex)
                        {
                            Console.WriteLine($"Ligne {ligneNumero} ignoree: {ex.Message}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Erreur a la ligne {ligneNumero}: {ex.Message}");
                        }
                    }
                }

                Console.WriteLine($"Bibliotheque chargee: {documents.Count} document(s) importe(s)");
            }
            catch (FileNotFoundException)
            {
                throw;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Erreur d'acces au fichier: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du chargement: {ex.Message}");
                throw;
            }
        }

        public int GetNombreDocuments() => documents.Count;
    }


    class Program
    {
        static Bibliotheque bibliotheque = new Bibliotheque();
        static string fichierDefaut = "bibliotheque_sauvegarde.txt";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("  SYSTEME DE GESTION - BIBLIOTHEQUE NUMERIQUE  ");

            bool continuer = true;

            while (continuer)
            {
                try
                {
                    AfficherMenu();
                    string choix = Console.ReadLine();

                    switch (choix)
                    {
                        case "1":
                            AjouterDocument();
                            break;
                        case "2":
                            bibliotheque.AfficherTous();
                            break;
                        case "3":
                            RechercherDocument();
                            break;
                        case "4":
                            SupprimerDocument();
                            break;
                        case "5":
                            SauvegarderBibliotheque();
                            break;
                        case "6":
                            ChargerBibliotheque();
                            break;
                        case "7":
                            continuer = false;
                            Console.WriteLine("\nAu revoir!");
                            break;
                        default:
                            Console.WriteLine("Choix invalide. Veuillez choisir entre 1 et 7.");
                            break;
                    }

                    if (continuer)
                    {
                        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErreur inattendue: {ex.Message}");
                    Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void AfficherMenu()
        {
            Console.WriteLine("\n                   MENU :");
            Console.WriteLine("│ 1. Ajouter un document             │");
            Console.WriteLine("│ 2. Afficher tous les documents     │");
            Console.WriteLine("│ 3. Rechercher par mot-cle          │");
            Console.WriteLine("│ 4. Supprimer un document           │");
            Console.WriteLine("│ 5. Sauvegarder dans un fichier     │");
            Console.WriteLine("│ 6. Charger depuis un fichier       │");
            Console.WriteLine("│ 7. Quitter                         │");
            Console.Write("\nVotre choix: ");
        }

        static void AjouterDocument()
        {
            Console.WriteLine("\n=== AJOUTER UN DOCUMENT ===");
            Console.WriteLine("Type de document:");
            Console.WriteLine("  1. Livre");
            Console.WriteLine("  2. Magazine");
            Console.WriteLine("  3. Document PDF");
            Console.Write("\nChoisissez le type: ");

            string typeChoix = Console.ReadLine();

            // Valider le choix avant de continuer
            if (typeChoix != "1" && typeChoix != "2" && typeChoix != "3")
            {
                Console.WriteLine("Erreur: Type de document invalide. Veuillez choisir 1, 2 ou 3.");
                return;
            }

            try
            {
                Console.Write("Titre: ");
                string titre = Console.ReadLine();

                Console.Write("Auteur: ");
                string auteur = Console.ReadLine();

                Console.Write("Annee: ");
                int annee = int.Parse(Console.ReadLine());

                Document doc = typeChoix switch
                {
                    "1" => CreerLivre(titre, auteur, annee),
                    "2" => CreerMagazine(titre, auteur, annee),
                    "3" => CreerDocumentPDF(titre, auteur, annee),
                    _ => null // Ce cas ne devrait jamais arriver maintenant
                };

                if (doc != null)
                    bibliotheque.AjouterDocument(doc);
            }
            catch (FormatException)
            {
                Console.WriteLine("Erreur: Format de nombre invalide");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout: {ex.Message}");
            }
        }

        static Livre CreerLivre(string titre, string auteur, int annee)
        {
            Console.Write("Nombre de pages: ");
            int nombrePages = int.Parse(Console.ReadLine());
            return new Livre(titre, auteur, annee, nombrePages);
        }

        static Magazine CreerMagazine(string titre, string auteur, int annee)
        {
            Console.Write("Numero: ");
            int numero = int.Parse(Console.ReadLine());
            return new Magazine(titre, auteur, annee, numero);
        }

        static DocumentPDF CreerDocumentPDF(string titre, string auteur, int annee)
        {
            Console.Write("Taille en Mo: ");
            double taille = double.Parse(Console.ReadLine());
            return new DocumentPDF(titre, auteur, annee, taille);
        }

        static void RechercherDocument()
        {
            Console.WriteLine("\n=== RECHERCHER UN DOCUMENT ===");
            Console.Write("Mot-cle (titre ou auteur): ");
            string motCle = Console.ReadLine();

            try
            {
                var resultats = bibliotheque.Rechercher(motCle);
                Console.WriteLine($"\n{resultats.Count} document(s) trouve(s):\n");

                foreach (var doc in resultats)
                {
                    doc.AfficherDetails();
                    Console.WriteLine();
                }
            }
            catch (DocumentNonTrouveException ex)
            {
                Console.WriteLine($"{ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la recherche: {ex.Message}");
            }
        }

        static void SupprimerDocument()
        {
            Console.WriteLine("\n=== SUPPRIMER UN DOCUMENT ===");

            if (bibliotheque.GetNombreDocuments() == 0)
            {
                Console.WriteLine("La bibliotheque est vide.");
                return;
            }

            bibliotheque.AfficherTous();
            Console.Write("ID du document a supprimer: ");
            string idStr = Console.ReadLine();

            try
            {
                Guid id = Guid.Parse(idStr);
                bibliotheque.SupprimerDocument(id);
            }
            catch (FormatException)
            {
                Console.WriteLine("Erreur: Format d'ID invalide");
            }
            catch (DocumentNonTrouveException ex)
            {
                Console.WriteLine($"{ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la suppression: {ex.Message}");
            }
        }

        static void SauvegarderBibliotheque()
        {
            Console.WriteLine("\n=== SAUVEGARDER LA BIBLIOTHEQUE ===");
            Console.Write($"Nom du fichier (defaut: {fichierDefaut}): ");
            string fichier = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fichier))
                fichier = fichierDefaut;

            try
            {
                bibliotheque.Sauvegarder(fichier);
            }
            catch (Exception)
            {
            }
        }

        static void ChargerBibliotheque()
        {
            Console.WriteLine("\n=== CHARGER LA BIBLIOTHEQUE ===");
            Console.Write($"Nom du fichier (defaut: {fichierDefaut}): ");
            string fichier = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fichier))
                fichier = fichierDefaut;

            try
            {
                bibliotheque.Charger(fichier);
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"{ex.Message}");
            }
            catch (Exception)
            {
            }
        }
    }
}