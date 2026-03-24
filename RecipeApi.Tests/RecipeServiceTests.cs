using Moq;
using RecipeApi.Models;
using RecipeApi.Repositories;
using RecipeApi.Services;
using Xunit;

namespace RecipeApi.Tests
{
    public class RecipeServiceTests
    {
        private readonly Mock<IRecipeRepository> _mockRepo;
        private readonly RecipeService _service;

        public RecipeServiceTests()
        {
            _mockRepo = new Mock<IRecipeRepository>();
            _service = new RecipeService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllRecipesAsync_ShouldReturnList()
        {
            var recipes = new List<Recipe> { new Recipe { Id = 1, Name = "Test" } };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(recipes);

            var result = await _service.GetAllRecipesAsync();

            Assert.Single(result);
        }

        [Fact]
        public async Task GetRecipeByIdAsync_ShouldReturnRecipe_WhenIdExists()
        {
            var recipe = new Recipe { Id = 1, Name = "Test" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(recipe);

            var result = await _service.GetRecipeByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result?.Id);
        }

        [Fact]
        public async Task GetRecipeByIdAsync_ShouldReturnNull_WhenIdDoesNotExist()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Recipe?)null);

            var result = await _service.GetRecipeByIdAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateRecipeAsync_ShouldReturnCreatedRecipe()
        {
            var recipe = new Recipe { Name = "New Recipe" };
            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Recipe>())).ReturnsAsync(recipe);

            var result = await _service.CreateRecipeAsync(recipe);

            Assert.Equal("New Recipe", result.Name);
        }

        [Fact]
        public async Task SearchRecipesAsync_ShouldReturnFilteredResults()
        {
            var term = "Pasta";
            var recipes = new List<Recipe> { new Recipe { Name = "Pasta Carbonara" } };
            _mockRepo.Setup(r => r.SearchAsync(term)).ReturnsAsync(recipes);

            var result = await _service.SearchRecipesAsync(term);

            Assert.Single(result);
        }

        [Fact]
        public async Task DeleteRecipeAsync_ShouldCallRepository()
        {
            await _service.DeleteRecipeAsync(1);

            _mockRepo.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task UpdateRecipeAsync_ShouldCallUpdate_WhenRecipeExists()
        {
            var recipe = new Recipe { Id = 1, Name = "Updated" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(recipe);

            await _service.UpdateRecipeAsync(recipe);

            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Recipe>()), Times.Once);
        }

        [Fact]
        public async Task SearchRecipesAsync_ShouldReturnAll_WhenTermIsEmpty()
        {
            var recipes = new List<Recipe> { new Recipe { Id = 1 }, new Recipe { Id = 2 } };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(recipes);

            var result = await _service.SearchRecipesAsync("");

            Assert.Equal(2, result.Count());
        }
    }
}