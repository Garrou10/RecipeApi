using Microsoft.AspNetCore.Mvc;
using Moq;
using RecipeApi.Controllers;
using RecipeApi.Models;
using RecipeApi.Services;
using Xunit;

namespace RecipeApi.Tests
{
    public class RecipesControllerTests
    {
        private readonly Mock<IRecipeService> _serviceMock;
        private readonly RecipesController _controller;

        public RecipesControllerTests()
        {
            _serviceMock = new Mock<IRecipeService>();
            _controller = new RecipesController(_serviceMock.Object);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOk_WithListOfRecipes()
        {
            var recipes = new List<Recipe> { new Recipe { Id = 1, Name = "Pannkaka" } };
            _serviceMock.Setup(s => s.GetAllRecipesAsync()).ReturnsAsync(recipes);

            var result = await _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedRecipes = Assert.IsAssignableFrom<IEnumerable<Recipe>>(okResult.Value);
            Assert.Single(returnedRecipes);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenRecipeDoesNotExist()
        {
            _serviceMock.Setup(s => s.GetRecipeByIdAsync(99)).ReturnsAsync((Recipe?)null);

            var result = await _controller.GetById(99);

            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task Create_ShouldReturnCreatedAtAction_WithNewRecipe()
        {
            var newRecipe = new Recipe { Id = 1, Name = "Lasagne" };
            _serviceMock.Setup(s => s.CreateRecipeAsync(It.IsAny<Recipe>())).ReturnsAsync(newRecipe);

            var result = await _controller.Create(newRecipe);

            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedRecipe = Assert.IsType<Recipe>(createdAtActionResult.Value);
            Assert.Equal("Lasagne", returnedRecipe.Name);
        }

        [Fact]
        public async Task Delete_ShouldReturnNoContent_WhenSuccessful()
        {
            var recipeId = 1;
            _serviceMock.Setup(s => s.GetRecipeByIdAsync(recipeId)).ReturnsAsync(new Recipe { Id = recipeId });

            var result = await _controller.Delete(recipeId);

            Assert.IsType<NoContentResult>(result);
            _serviceMock.Verify(s => s.DeleteRecipeAsync(recipeId), Times.Once);
        }

        [Fact]
        public async Task Search_ShouldReturnOk_WithResults()
        {
            var term = "Kyckling";
            var recipes = new List<Recipe> { new Recipe { Name = "Grillad Kyckling" } };
            _serviceMock.Setup(s => s.SearchRecipesAsync(term)).ReturnsAsync(recipes);

            var result = await _controller.Search(term);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedRecipes = Assert.IsAssignableFrom<IEnumerable<Recipe>>(okResult.Value);
            Assert.Single(returnedRecipes);
        }
    }
}