
using Microsoft.AspNetCore.Components;
using RCLAPI.DTO;
using RCLAPI.Services;
using RCLProdutos.Services.Interfaces;

namespace RCLProdutos.Shared.Slider
{
    public partial class SliderComponent
    {
        [SupplyParameterFromQuery]
        public string nomeCat { get; set; }

        [SupplyParameterFromQuery]
        public int Id { get; set; }

        [SupplyParameterFromQuery]
        private int compraSugerida { get; set; }

        [Parameter]
        public int? initProd { get; set; }

        [Inject]
        public IApiServices? _apiServices { get; set; }
       
        [Inject]
        public ISliderUtilsServices sliderUtilsService { get; set; }
        private List<ProdutoDTO>? produtos { get; set; }
        private List<ProdutoFavorito>? userFavoritos { get; set; }

        public ProdutoDTO sugestaoProduto = new ProdutoDTO();
        private int witdthPerc { get; set; } = 0;
        private bool IsDisabledNext { get; set; } = false;
        private bool IsDisbledPrevious { get; set; } = false;

        public static int? actualProd=0;
        protected override async Task OnInitializedAsync()
        {
            int? categoriasenviadaID;
            string? produtosEspecificos;
            Console.WriteLine($"Debug - Initial Values: Id={Id}, actualProd={actualProd}, nomeCat={nomeCat}");
           
            if (Id == 0 && actualProd == 0 || nomeCat == "Todos")
            {
                produtosEspecificos = "todos";
                categoriasenviadaID = null;
                Console.WriteLine("Debug - Condition 1: Setting todos/null");
            }
            else if (actualProd == Id)
            {
                categoriasenviadaID = Id;
                produtosEspecificos = "categoria";
                Console.WriteLine($"Debug - Condition 2: actualProd equals Id={Id}");
            }
            else
            {
                if (Id > 0)
                {
                    categoriasenviadaID = Id;
                    actualProd = Id;
                    produtosEspecificos = "categoria";
                    Console.WriteLine($"Debug - Condition 3a: Id > 0, setting to Id={Id}");
                }
                else
                {
                    categoriasenviadaID = actualProd;
                    produtosEspecificos = "categoria";
                    Console.WriteLine($"Debug - Condition 3b: Using actualProd={actualProd}");
                }
            }

            try
            {

                Console.WriteLine($"Debug - API Call Parameters: produtosEspecificos={produtosEspecificos}, categoriasenviadaID={categoriasenviadaID}");
                produtos = await _apiServices!.GetProdutosEspecificos(produtosEspecificos, categoriasenviadaID);
                Console.WriteLine($"Debug - Produtos count: {produtos.Count}");

              //  userFavoritos = await _apiServices!.GetFavoritos("Jorge");
              //  Console.WriteLine($"Debug - Favoritos count: {userFavoritos.Count}");

               /* int favoritosMatch = 0;
                for (int i = 0; i < userFavoritos.Count; i++)
                    for (int j = 0; j < produtos.Count; j++)
                        if (produtos[j].Id == userFavoritos[i].ProdutoId)
                        {
                            produtos[j].Favorito = userFavoritos[i].Efavorito;
                            favoritosMatch++;
                        }
                Console.WriteLine($"Debug - Matched favoritos: {favoritosMatch}");
              
                Random random = new Random();
                int[]? indices = produtos
                                       .Where(item => item is not null)
                                       .Select(item => item.Id)
                                       .ToArray();
                Console.WriteLine($"Debug - Valid indices count: {indices.Length}");

                int sugestaoProdutoId = random.Next(0, produtos.Count - 1);
                Console.WriteLine($"Debug - Selected sugestao index: {sugestaoProdutoId}");
                */
                sugestaoProduto = produtos[0];
                Console.WriteLine($"Debug - Sugestao produto ID: {sugestaoProduto?.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug - Error: {ex.Message}");
                Console.WriteLine($"Debug - Stack Trace: {ex.StackTrace}");
            }

            await LoadMarginsLeft();
            int qtdProd = produtos.Count;
            witdthPerc = qtdProd * 100;
            sliderUtilsService.WidthSlide2 = 100f / qtdProd;
            Console.WriteLine($"Debug - Final values: qtdProd={qtdProd}, witdthPerc={witdthPerc}, WidthSlide2={sliderUtilsService.WidthSlide2}");

            sliderUtilsService.OnChange += StateHasChanged;
        }

        async Task LoadMarginsLeft()
        {
            foreach (var produto in produtos)
            {
                sliderUtilsService.MarginLeftSlide.Add("margin-left:0%");
            }
        }

        void PreviousSlide()
        {
            if (sliderUtilsService.CountSlide != 0)
            {
                sliderUtilsService.MarginLeftSlide[sliderUtilsService.CountSlide - 1] = "margin-left:0%";
                sliderUtilsService.CountSlide--;
                IsDisabledNext = false;
                IsDisbledPrevious = false;
            }
            else
            {
                sliderUtilsService.MarginLeftSlide[0] = "margin-lef:0%";
                IsDisbledPrevious = true;
            }
            sliderUtilsService.Index = sliderUtilsService.CountSlide;
        }

        void NextSlide()
        {
            sliderUtilsService.CountSlide++;
            sliderUtilsService.Index = sliderUtilsService.CountSlide;
            if (sliderUtilsService.CountSlide < sliderUtilsService.MarginLeftSlide.Count)
            {
                string WidthSlideS = (Convert.ToString(sliderUtilsService.WidthSlide2));

                WidthSlideS = WidthSlideS.Replace(",", ".");

                //sliderUtilsService.MarginLeftSlide[sliderUtilsService.CountSlide - 1] = $"margin-left:-{WidthSlide}%";

                sliderUtilsService.MarginLeftSlide[sliderUtilsService.CountSlide - 1] = $"margin-left:-{sliderUtilsService.WidthSlide2}%";


                sliderUtilsService.MarginLeftSlide[sliderUtilsService.CountSlide - 1] = $"margin-left:-12.5%";

                IsDisabledNext = false;
                IsDisbledPrevious = false;
            }
            else
            {
                IsDisabledNext = true;
            }
        }
    }
}
