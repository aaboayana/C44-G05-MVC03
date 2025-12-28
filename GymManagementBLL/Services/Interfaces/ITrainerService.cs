using GymManagementBLL.ViewModels.TrainerViewModels;

namespace GymManagementBLL.Services.Interfaces;

public interface ITrainerService
{
    IEnumerable<TrainerViewModel> GetAllMember();
    bool CreateTrainer(CreateTrainerViewModel createdTrainer);
    TrainerViewModel? GetTrainerDetails(int TrainerId);
    TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId);
    bool UpdateTrainerDetails(int Id, TrainerToUpdateViewModel updatedTrainer);
    
    bool RemoveTrainer(int TrainerId);
}