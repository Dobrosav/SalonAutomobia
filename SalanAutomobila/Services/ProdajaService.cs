using Microsoft.EntityFrameworkCore;
using SalanAutomobila.Data;
using SalanAutomobila.Models;

namespace SalanAutomobila.Services
{
    public class ProdajaService
    {
        private readonly AutomobileDbContext _context;
        private readonly Repository<PoslovneInformacije> _poslovneInformacijeRepo;
        private readonly Repository<Korisnik> _korisnikRepo;

        public ProdajaService(AutomobileDbContext context)
        {
            _context = context;
            _poslovneInformacijeRepo = new Repository<PoslovneInformacije>(context);
            _korisnikRepo = new Repository<Korisnik>(context);
        }

        public async Task<bool> ProdajAutomobilAsync(int automobilId, decimal cenaProdaje, int prodavacId, Kupac kupac)
        {
            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                // Get business info for the car
                var poslovneInfo = await _poslovneInformacijeRepo.SearchAsync(p => p.AutomobilId == automobilId && p.IsActive);
                var info = poslovneInfo.FirstOrDefault();

                if (info == null || info.Prodato)
                {
                    return false; // Car not found or already sold
                }

                // Add or update customer
                var existingKupac = await _context.Kupci.FirstOrDefaultAsync(k => k.BrojLicneKarte == kupac.BrojLicneKarte);
                if (existingKupac == null)
                {
                    _context.Kupci.Add(kupac);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    kupac = existingKupac;
                }

                // Update business info
                info.Prodato = true;
                info.CenaProdaje = cenaProdaje;
                info.DatumProdaje = DateTime.Now;
                info.ProdavacId = prodavacId;
                info.KupacId = kupac.Id;

                await _poslovneInformacijeRepo.UpdateAsync(info);

                // Calculate and update seller's commission
                var prodavac = await _korisnikRepo.GetByIdAsync(prodavacId);
                if (prodavac != null)
                {
                    decimal razlika = cenaProdaje - info.CenaNabavke;
                    decimal provizija = Math.Max(razlika * 0.25m, 150);
                    prodavac.Zarada += provizija;
                    await _korisnikRepo.UpdateAsync(prodavac);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
