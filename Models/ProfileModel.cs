using PetManage.Services;
using SQLite;

namespace PetManage.Models
{
    [Table("Profile")]
    public class ProfileModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; } = 1;
        public int PetID { get; set; } = 1;
        public string Name { get; set; } = string.Empty;
        public string Breed { get; set; } = string.Empty;
        public string TypeOfPet { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public double Weight { get; set; } = 0;
        public DateTime Birth { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string FavouriteDryFood { get; set; } = string.Empty;
        public string FavouriteWetFood { get; set; } = string.Empty;
        public string FavouriteLitter { get; set; } = string.Empty;
        public string LocalizationName { get; set; } = string.Empty;

        [Ignore]
        public string BreedDisplayName => LocalizationManager.Instance[Breed];
        [Ignore]
        public string AnimalTypeDisplayName => LocalizationManager.Instance[TypeOfPet];

    }
}
