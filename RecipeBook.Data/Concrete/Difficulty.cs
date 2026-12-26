using System;

namespace RecipeBook.Data.Concrete;

public class Difficulty
{
    // enum: yalnızca belirli değerleri alabilen tür. Zorluk bu üçünden biri olur, yanlış bir metin yazılamaz.
    // Veritabanına adı değil sayısı kaydedilir (Easy için 1).
    public enum DifficultyLevel {Easy = 1, Medium = 2, Hard = 3}
}
