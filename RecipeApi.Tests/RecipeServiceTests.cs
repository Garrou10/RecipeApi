using Moq;
using RecipeApi.Models;
using RecipeApi.Repositories;
using RecipeApi.Services;
using Xunit;

namespace RecipeApi.Tests
{
    public class RecipeServiceTests
    {
        private readonly Mock<IRecipeRepository> _repositoryMock;
        private readonly RecipeService _service;

        public RecipeServiceTests()
        {
            _repositoryMock = new Mock<IRecipeRepository>();
            _service = new RecipeService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetAllRecipesAsync_ShouldReturnAllRecipes()
        {
            var recipes = new List<Recipe> { new Recipe { Id = 1, Name = "Taco" }, new Recipe { Id = 2, Name = "Pasta" } };
            _repositoryMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(recipes);

            var result = await _service.GetAllRecipesAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetRecipeByIdAsync_ShouldReturnRecipe_WhenExists()
        {
            var recipe = new Recipe { Id = 1, Name = "Taco" };
            _repositoryMock.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(recipe);

            var result = await _service.GetRecipeByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Taco", result?.Name);
        }

        [Fact]
        public async Task CreateRecipeAsync_ShouldCallAddAsync()
        {
            var recipe = new Recipe { Name = "Pizza" };
            _repositoryMock.Setup(repo => repo.CreateAsync(recipe)).ReturnsAsync(recipe);

            var result = await _service.CreateRecipeAsync(recipe);

            _repositoryMock.Verify(repo => repo.CreateAsync(It.IsAny<Recipe>()), Times.Once);
            Assert.Equal("Pizza", result.Name);
        }

        [Fact]
        public async Task DeleteRecipeAsync_ShouldCallDeleteAsync()
        {
            int recipeId = 1;

            await _service.DeleteRecipeAsync(recipeId);

            _repositoryMock.Verify(repo => repo.DeleteAsync(recipeId), Times.Once);
        }

        [Fact]
        public async Task SearchRecipesAsync_ShouldReturnFilteredRecipes()
        {
            var term = "Pasta";
            var recipes = new List<Recipe> { new Recipe { Id = 1, Name = "Pasta Carbonara" } };
            _repositoryMock.Setup(repo => repo.SearchAsync(term)).ReturnsAsync(recipes);

            var result = await _service.SearchRecipesAsync(term);

            Assert.Single(result);
            Assert.Contains(result, r => r.Name.Contains("Pasta"));
        }
    }
}