using System;
using System.Collections.Generic;
using System.Linq;

namespace DuelClubLab3
{
   

    public class WizardEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Rating { get; set; }
    }

    public class SpellEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Damage { get; set; }
    }

    public class WizardSpell
    {
        public int Id { get; set; }
        public int WizardId { get; set; }
        public int SpellId { get; set; }
    }

    public class DuelHistory
    {
        public int Id { get; set; }
        public int WinnerId { get; set; }
        public int LoserId { get; set; }
        public string TurnLog { get; set; }
    }

  
    //DB
    public class HogwartsDbContext
    {
        public List<WizardEntity> Wizards { get; set; }
        public List<SpellEntity> Spells { get; set; }
        public List<WizardSpell> WizardSpells { get; set; }
        public List<DuelHistory> DuelHistories { get; set; }

        public HogwartsDbContext()
        {
            Wizards = new List<WizardEntity>();
            Spells = new List<SpellEntity>();
            WizardSpells = new List<WizardSpell>();
            DuelHistories = new List<DuelHistory>();
            SeedData();
        }

        private void SeedData()
        {
            Wizards.Add(new WizardEntity { Id = 1, Name = "Гаррi", Rating = 1000 });
            Wizards.Add(new WizardEntity { Id = 2, Name = "Драко", Rating = 1000 });

            Spells.Add(new SpellEntity { Id = 1, Name = "Ступефай", Damage = 20 });
            Spells.Add(new SpellEntity { Id = 2, Name = "Експелiармус", Damage = 15 });

            WizardSpells.Add(new WizardSpell { Id = 1, WizardId = 1, SpellId = 1 });
            WizardSpells.Add(new WizardSpell { Id = 2, WizardId = 1, SpellId = 2 });
            WizardSpells.Add(new WizardSpell { Id = 3, WizardId = 2, SpellId = 2 });
        }
    }

   

    public interface IWizardRepository
    {
        WizardEntity GetById(int id);
        List<WizardEntity> GetAll();
        void Update(WizardEntity wizard);
    }

    public class WizardRepository : IWizardRepository
    {
        private readonly HogwartsDbContext _context;

        public WizardRepository(HogwartsDbContext context)
        {
            _context = context;
        }

        public WizardEntity GetById(int id)
        {
            return _context.Wizards.FirstOrDefault(w => w.Id == id);
        }

        public List<WizardEntity> GetAll()
        {
            return _context.Wizards;
        }

        public void Update(WizardEntity wizard)
        {
            // in-memory — нічого не потрібно
        }
    }

 

    public class WizardDTO
    {
        public string Name { get; set; }
        public int Rating { get; set; }
    }



    public static class WizardMapper
    {
        public static WizardDTO ToDTO(WizardEntity entity)
        {
            return new WizardDTO
            {
                Name = entity.Name,
                Rating = entity.Rating
            };
        }
    }



    public interface IWizardService
    {
        List<WizardDTO> GetAllWizards();
        void Duel(int wizard1Id, int wizard2Id);
    }

    public class WizardService : IWizardService
    {
        private readonly IWizardRepository _wizardRepository;
        private readonly HogwartsDbContext _context;

        public WizardService(IWizardRepository wizardRepository, HogwartsDbContext context)
        {
            _wizardRepository = wizardRepository;
            _context = context;
        }

        public List<WizardDTO> GetAllWizards()
        {
            return _wizardRepository
                .GetAll()
                .Select(WizardMapper.ToDTO)
                .ToList();
        }

        public void Duel(int wizard1Id, int wizard2Id)
        {
            var w1 = _wizardRepository.GetById(wizard1Id);
            var w2 = _wizardRepository.GetById(wizard2Id);

            var winner = new Random().Next(2) == 0 ? w1 : w2;
            var loser = winner == w1 ? w2 : w1;

            winner.Rating += 50;
            loser.Rating -= 50;

            _context.DuelHistories.Add(new DuelHistory
            {
                Id = _context.DuelHistories.Count + 1,
                WinnerId = winner.Id,
                LoserId = loser.Id,
                TurnLog = $"{winner.Name} переміг {loser.Name}"
            });
        }
    }
    ////////////////////////////////////////////////////////////////////////////////////////////

    class Program
    {
        static void Main()
        {
            HogwartsDbContext db = new HogwartsDbContext();

            IWizardRepository wizardRepo = new WizardRepository(db);
            IWizardService wizardService = new WizardService(wizardRepo, db);

            wizardService.Duel(1, 2);

            foreach (var wizard in wizardService.GetAllWizards())
            {
                Console.WriteLine($"{wizard.Name} | Rating: {wizard.Rating}");
            }
        }
    }
}
////////////////////////////////////////////////////////////////////////////////////////////
