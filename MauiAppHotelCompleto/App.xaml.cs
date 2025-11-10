using MauiAppHotelCompleto.Models;

namespace MauiAppHotelCompleto
{
    public partial class App : Application
    {
        public List<Quarto> listas_quartos = new List<Quarto>
        {
            // Suíte Super Luxo
            new Quarto()
            {
                Descricao = "Suíte Super Luxo",
                ValorDiariaAdulto = 110.0,
                ValorDiariaCrianca= 55.0
            },

            // Suíte Luxo
            new Quarto()
            {
                Descricao = "Suíte Luxo",
                ValorDiariaAdulto = 80.0,
                ValorDiariaCrianca= 40.0
            },

            // Suíte Single
            new Quarto()
            {
                Descricao = "Suíte Single",
                ValorDiariaAdulto = 50,
                ValorDiariaCrianca= 25
            },

            // Suíte Crise
            new Quarto()
            {
                Descricao = "Suíte Crise",
                ValorDiariaAdulto = 25,
                ValorDiariaCrianca= 12.5
            },

        };
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Viwes.ContratacaoHospedagem());
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 600;


            return window;
        }
    }
}

