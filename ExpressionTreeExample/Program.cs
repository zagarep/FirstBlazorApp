using ClassLibrary10;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
namespace NewsArticleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            NewsArticleCollection collection = new NewsArticleCollection();

            // Register event handler for article added
            collection.RegisterArticleAddedHandler((sender, article) =>
            {
                Console.WriteLine($"Article added: {article}");
            });

            // Register event handler for article removed
            collection.RegisterArticleRemovedHandler((sender, article) =>
            {
                Console.WriteLine($"Article removed: {article}");
            });

            // Register event handler for "Sports" category filter
            collection.RegisterArticleFilteredHandler("Sports", (sender, category) =>
            {
                Console.WriteLine($"Articles filtered by category '{category}'");
            });

            // Add articles
            var article1 = new NewsArticle("Football World Cup 2026 Schedule", "Sports");
            var article2 = new NewsArticle("New iPhone release", "Technology");
            var article3 = new NewsArticle("Olympic Games preparation update", "Sports");
            var article4 = new NewsArticle("Record profits for Apple", "Business");

            collection.AddArticle(article1);
            collection.AddArticle(article2);
            collection.AddArticle(article3);
            collection.AddArticle(article4);

            // Filter by Sports
            var sportsArticles = collection.FilterArticlesByCategory("Sports");
            foreach (var article in sportsArticles)
            {
                Console.WriteLine($"- {article}");
            }

            // Remove a Sports article
            collection.RemoveArticle(article1);

            // Filter again by Sports
            var updatedSportsArticles = collection.FilterArticlesByCategory("Sports");
            foreach (var article in updatedSportsArticles)
            {
                Console.WriteLine($"- {article}");
            }

            Console.ReadLine();
        }
    }
}

