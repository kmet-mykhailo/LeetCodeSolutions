namespace LeetcodeConsoleApp.Solutions.HashTable;

public class InsertDeleteGetRandom: ISolution {
    public void Run()
    {
        var set = new RandomizedSet();
        Console.WriteLine($"Result of insert 1: {set.Insert(1)}");
        Console.WriteLine($"Result of Remove 2: {set.Remove(2)}");
        Console.WriteLine($"Result of Insert 2: {set.Insert(2)}");
        Console.WriteLine($"Result of GetRandom: {set.GetRandom()}");
        Console.WriteLine($"Result of Remove 1: {set.Remove(1)}");
        Console.WriteLine($"Result of Insert 2: {set.Insert(2)}");
        Console.WriteLine($"Result of GetRandom: {set.GetRandom()}");
    }
    
    private class RandomizedSet
    {
        private readonly HashSet<int> _hashSet = [];
        
        public RandomizedSet() {
        
        }
    
        public bool Insert(int val) => _hashSet.Add(val);
    
        public bool Remove(int val) => _hashSet.Remove(val);
    
        public int GetRandom() => Random.Shared.GetItems([.._hashSet], 1)[0];
    }
}

