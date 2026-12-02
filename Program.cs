namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    
    
    
    
    
    static void Main(string[] args)
    {

        string[] itemNames = { "apple", "sword", "bandages", "torch" };
        int[] itemQuantities = { 2, 1, 5, 3 };
        int[] itemValues = { 2, 50, 15, 5 };
        int totalsQuantities = 0;
        int totalsValues = 0;
        int mostExpensiveItemIndex = 0;
        Console.WriteLine("My Inventory :");
        for (int i = 0; i < itemNames.Length && i<itemQuantities.Length && i< itemValues.Length; i++)
        {
            Console.WriteLine($" {i+1}. {itemNames[i]} : {itemQuantities[i]} ( {itemValues[i]}gold) \n");
            totalsQuantities += itemQuantities[i];
            totalsValues += itemValues[i] * itemQuantities[i];
            if (itemValues[i]  > itemValues[mostExpensiveItemIndex])
            {
                mostExpensiveItemIndex = i;
            }
        }
        
        Console.WriteLine($"Values total of the inventrory : {totalsValues}");
        Console.WriteLine($"Number total of object in the inventory : {totalsQuantities}");
        Console.WriteLine($"The most valuebeale item of inventory : {itemNames[mostExpensiveItemIndex]}");





    }







}