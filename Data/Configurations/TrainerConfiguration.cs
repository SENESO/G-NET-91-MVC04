using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Data.Configurations
{
    public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(t => t.Name).HasMaxLength(50).IsRequired();
            builder.Property(t => t.Email).HasMaxLength(100).IsRequired();
            builder.HasIndex(t => t.Email).IsUnique();
            builder.Property(t => t.Phone).HasMaxLength(11).IsRequired();
            builder.HasIndex(t => t.Phone).IsUnique();
            builder.Property(t => t.Speciality).IsRequired();

            builder.OwnsOne(t => t.Address, address =>
            {
                address.Property(a => a.Street).HasMaxLength(100);
                address.Property(a => a.City).HasMaxLength(50);

                address.HasData(
                    new { TrainerId = 1, BuildingNumber = (int?)12, Street = "Tahrir Street", City = "Cairo" },
                    new { TrainerId = 2, BuildingNumber = (int?)5, Street = "Nile Street", City = "Giza" },
                    new { TrainerId = 3, BuildingNumber = (int?)20, Street = "Corniche Road", City = "Alexandria" }
                );
            });

            builder.HasData(
                new
                {
                    Id = 1,
                    Name = "Ahmed Samy",
                    Email = "ahmed.samy@gym.com",
                    Phone = "01012345678",
                    DateOfBirth = new DateTime(1990, 5, 10),
                    Gender = Gender.Male,
                    HireDate = new DateTime(2020, 1, 15),
                    Speciality = TrainerSpeciality.StrengthTraining
                },
                new
                {
                    Id = 2,
                    Name = "Sara Adel",
                    Email = "sara.adel@gym.com",
                    Phone = "01123456789",
                    DateOfBirth = new DateTime(1995, 8, 20),
                    Gender = Gender.Female,
                    HireDate = new DateTime(2021, 3, 1),
                    Speciality = TrainerSpeciality.Yoga
                },
                new
                {
                    Id = 3,
                    Name = "Omar Khaled",
                    Email = "omar.khaled@gym.com",
                    Phone = "01234567890",
                    DateOfBirth = new DateTime(1988, 11, 2),
                    Gender = Gender.Male,
                    HireDate = new DateTime(2019, 6, 10),
                    Speciality = TrainerSpeciality.Cardio
                }
            );

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Trainer_Email_Format", "[Email] LIKE '%@%.%'");
                t.HasCheckConstraint("CK_Trainer_Phone_Egyptian",
                    "LEN([Phone]) = 11 AND LEFT([Phone], 3) IN ('010', '011', '012', '015')");
            });
        }
    }
}
