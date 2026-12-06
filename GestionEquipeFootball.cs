int choix = 0;
List<string> joueurs = new List<string>()
{
    "Kylian Mbappé",
    "Antoine Griezmann",
    "Ousmane Dembélé"
};



do
{
    AfficherMenu();
    int.TryParse(Console.ReadLine(), out choix);

    if (choix < 1 || choix > 5)
    {
        Console.WriteLine("Option inexistante");
    }
    switch (choix)
    {
        case 1:
            AfficherEquipe(joueurs);
            break;

        case 2:
            AjouterJoueur(joueurs);
            break;

        case 3:
            ModifierJoueur(joueurs);
            break;

        case 4:
            SupprimerJoueur(joueurs);
            break;

        case 5:
            QuitterApplication();
            break;
    }
} while (choix != 5);



void AfficherMenu()
{
    Console.WriteLine("====================================");
    Console.WriteLine("GESTIONNAIRE D'ÉQUIPE DE FOOTBALL");
    Console.WriteLine("====================================");
    Console.WriteLine("1. Afficher l'équipe");
    Console.WriteLine("2. Ajouter un joueur");
    Console.WriteLine("3. Modifier un joueur");
    Console.WriteLine("4. Supprimer un joueur");
    Console.WriteLine("5. Quitter");
    Console.Write("Choisissez une option : ");
}

void AfficherEquipe(List<string> joueurs)
{
    Console.WriteLine("--- EFFECTIF DE L'ÉQUIPE ---");
    if (joueurs.Count == 0)
    {
        Console.WriteLine("Aucun joueur dans l'équipe.");
    }
    else
    {
        for(int i = 0; i < joueurs.Count; i++)
        {
            Console.WriteLine((i+1)+". " + joueurs[i]);
        }

        Console.WriteLine("Nombre de joueurs dans l'équipe : " + joueurs.Count);
    }
}

void AjouterJoueur(List<string> joueurs)
{
    Console.WriteLine("--- AJOUT D'UN JOUEUR ---");
    Console.Write("Entrez le nom du joueur : ");


    string nom = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(nom))
    {
        Console.WriteLine("Attention le nom ne peux pas être vide !");
    }
    else
    {
        joueurs.Add(nom);
        Console.WriteLine("Le joueur " + nom + " a été ajouté à l'équipe");
    }
}

void ModifierJoueur(List<string> joueurs)
{
    Console.WriteLine("--- MODIFICATION D'UN JOUEUR ---");
    AfficherEquipe(joueurs);

    if (joueurs.Count > 0)
    {
        Console.WriteLine("Numéro du joueur à modifier : ");
        int numeromodif = int.Parse(Console.ReadLine());
        int nombrejoueur = joueurs.Count;
        if (numeromodif > 0 && numeromodif <= nombrejoueur)
        {
            int numerochoisi = numeromodif-1;

            Console.Write("Nouveau nom : ");
            string nouveaunom = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nouveaunom))
            {
                Console.WriteLine("Attention le nom ne peux pas être vide");
            }
            else
            {
                joueurs[numerochoisi] = nouveaunom;
                Console.WriteLine("Le joueur a été modifié avec succès.");
            }
        }
        else
        {
            Console.WriteLine("Ce joueur n'éxiste pas");
        }
    }
}

void SupprimerJoueur(List<string> joueurs)
{
    Console.WriteLine("--- SUPPRESSION D'UN JOUEUR ---");
    AfficherEquipe(joueurs);

    if (joueurs.Count > 0)
    {
        Console.Write("Numéro du joueur à supprimer : ");
        int numerojoueur = int.Parse(Console.ReadLine());

        if (numerojoueur >= 1 && numerojoueur <= joueurs.Count)
        {
            int numéro = numerojoueur-1;
            string nomJoueur = joueurs[numéro];

            Console.Write("Confirmez-vous la suppression de " + nomJoueur + " ? (O/N) : ");
            string reponse = Console.ReadLine();

            if (reponse == "o")
            {
                joueurs.RemoveAt(numéro);
                Console.WriteLine("Le joueur " + nomJoueur + " a été supprimé.");
            }
            else
            {
                Console.WriteLine("Suppression annulée");
            }
        }
        else
        {
            Console.WriteLine("Ce numéro de joueur n'existe pas");
        }
    }
}

void QuitterApplication()
{
    Console.WriteLine("Merci d'avoir utilisé le gestionnaire d'équipe de football.");
    Console.WriteLine("À bientôt !");
}