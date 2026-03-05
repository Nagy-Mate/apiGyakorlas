using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Vizibicikli.Data;

namespace Vizibicikli.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SzemelyekController(SzemelyekDbContext db) : ControllerBase
{
    [HttpGet]
    public ActionResult GetSzemelyek()
    {
        return Ok( db.Szemelyek.ToList());
    }

    [HttpGet("{id}")]
    public ActionResult GetSzemely(int id)
    {
        return Ok(db.Szemelyek.FirstOrDefault(sz => sz.Id == id));
    }

    [HttpPost]
    public ActionResult CreateSzemely([FromBody] SzemelyDto szemely)
    {
        try
        {
            db.Szemelyek.Add(new Szemelyek 
            { 
                Azonosito = szemely.Azonosito, 
                Kora = szemely.Kora, 
                Kperc = szemely.Kperc, 
                Nev = szemely.Nev, 
                Vora = szemely.Vora, 
                Vperc = szemely.Vperc
            });

            db.SaveChanges();

            return Created();    
        }
        catch
        {
            return BadRequest();
        }
       
    }

    [HttpPut]
    public ActionResult UpdateSzemely([FromBody] Szemelyek szemely)
    {
        var sz = db.Szemelyek.FirstOrDefault(s => s.Id == szemely.Id);
        if (sz == null)
            return NotFound();
        try
        {
            db.Szemelyek.
                Where(s => s.Id == szemely.Id).
                ExecuteUpdate(e => e
                    .SetProperty(p => p.Nev, szemely.Nev)
                    .SetProperty(p => p.Azonosito, szemely.Azonosito)
                    .SetProperty(p => p.Kora, szemely.Kora)
                    .SetProperty(p => p.Kperc, szemely.Kperc)
                    .SetProperty(p => p.Vora, szemely.Vora)
                    .SetProperty(p => p.Vperc, szemely.Vperc)
                );
            return Ok();
        }
        catch
        {
            return BadRequest();
        }
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteSzemely(int id)
    {
        var sz = db.Szemelyek.FirstOrDefault(s => s.Id == id);
        if (sz == null) return NotFound();

        try
        {
            db.Szemelyek.Remove(sz);
            db.SaveChanges();
            return Ok();
        }
        catch
        {
            return BadRequest();
        }
    }

    [HttpGet("RevenueByBike/{vbicikli}")]
    public ActionResult GetRevenueByVB(char vbicikli) 
    {
        return Ok(GetRevenueByBike(vbicikli));

    }

    [HttpGet("LegtobbetMent")]
    public ActionResult GetLegtobbetMent()
    {

        var result = db.Szemelyek
       .AsEnumerable()
       .GroupBy(x => x.Azonosito)
       .Select(g => new
       {
           Bicikli = g.Key,
           OsszPerc = g.Sum(x =>
           {
               int kezdes = x.Kora * 60 + x.Kperc;
               int veg = x.Vora * 60 + x.Vperc;

               if (veg < kezdes)
                   veg += 24 * 60;

               return veg - kezdes;
           })
       })
       .OrderByDescending(x => x.OsszPerc)
       .FirstOrDefault();

        return Ok(result);

    }

    private int GetRevenueByBike(char azon)
    {
        int osszeg = 0;

        foreach (var szemely in db.Szemelyek)
        {
            if (szemely.Azonosito == azon)
            {
                int kezdes = szemely.Kora * 60 + szemely.Kperc;
                int veg = szemely.Vora * 60 + szemely.Vperc;

                if (veg < kezdes)
                {
                    veg += 24 * 60; 
                }

                int percek = veg - kezdes;

                int felorak = (int)Math.Ceiling(percek / 30.0);

                osszeg += felorak * 1000;
            }
        }

        return osszeg;
    }
}
