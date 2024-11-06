using Mma.Client.Domains;

namespace Mma.Client.Presentations;

public interface IMainView
{
    MainPresenter? Presenter { get; set; }

    string Matricule { get; set; }

    DateOnly Date { get; set; }

    Slot Slot { get; set; }

    int NbPersonnes { get; set; }

    string Description { get; set; }
    IReadOnlyList<EventViewModel> Items { get; set; }
}
