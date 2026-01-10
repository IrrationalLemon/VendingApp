using Microsoft.AspNetCore.Mvc;
using MachinesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MachinesApi.Controllers
{
    [ApiController]
    [Route("api/machines")]
    public class MachinesController : Controller
    {
        private readonly VendingMachines4Context _context;

        public MachinesController(VendingMachines4Context context)
        {
            _context = context;
        }

        [HttpGet("get-all-machines")]
        public IActionResult GetAllMachines()
        {
            var machines = _context.ВендинговыйАппаратs
                .Include(s => s.КодСтатусNavigation)
                .Include(c => c.КодИзготовительNavigation)
                .Select(m => new
                {
                    m.Код,
                    m.СерийныйНомер,
                    m.Модель,
                    m.Доход,
                    m.Местоположение,
                    m.ДатаНачалаЭксплуатации,
                    m.КодИзготовительNavigation,
                    m.КодСтатусNavigation
                });
            return Ok(machines);
        }

        [HttpGet("producers")]
        public IActionResult GetProducers()
        {
            var producers = _context.Изготовительs.ToList();
            return Ok(producers);

        }

        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            var status = _context.Статусs.ToList();
            return Ok(status);

        }

        [HttpGet("type")]
        public IActionResult GetType()
        {
            var type = _context.ТипАппаратаs.ToList();
            return Ok(type);
        }

        [HttpGet("calendar")]
        public IActionResult GetCalendar()
        {
            var calendar = _context.Календарьs.ToList();
            return Ok(calendar);

        }

        [HttpGet("resource")]
        public IActionResult GetResource()
        {
            var resource = _context.Ресурсs.ToList();
            return Ok(resource);
        }

        [HttpGet("country")]
        public IActionResult GetCountry()
        {
            var country = _context.СтранаПроизводстваs.ToList();
            return Ok(country);
        }

        [HttpPost]
        public IActionResult AddMachine(ВендинговыйАппаратДТО addMachineDTO)
        {
            try
            {
                var machine = new ВендинговыйАппарат()
                {
                    Местоположение = addMachineDTO.Местоположение,
                    Модель = addMachineDTO.Модель,
                    Доход = addMachineDTO.Доход,
                    СерийныйНомер = addMachineDTO.СерийныйНомер,
                    ИнвентарныйНомер = addMachineDTO.ИнвентарныйНомер,
                    ДатаИзготовления = addMachineDTO.ДатаИзготовления,
                    ДатаНачалаЭксплуатации = addMachineDTO.ДатаНачалаЭксплуатации, 
                    КодИзготовитель = addMachineDTO.КодИзготовитель,
                    КодКалендарь = addMachineDTO.КодКалендарь,
                    КодРесурс = addMachineDTO.КодРесурс,
                    КодСтатус = addMachineDTO.КодСтатус,
                    КодТипАппарата = addMachineDTO.КодТипАппарата,
                    КодСтранаПроизводства = addMachineDTO.КодСтранаПроизводства,
                    КодСотрудник = null,
                    КодПользователь = null
                };
                _context.ВендинговыйАппаратs.Add(machine);
                _context.SaveChanges();

                return Ok(machine);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка: {ex.Message}");
            }
        }

        [HttpPut("{serialNumber:long}")]
        public IActionResult EditMachine(long serialNumber, [FromBody] ОбновитьАппаратДТО updateMachine)
        {
            try
            {
                var machine = _context.ВендинговыйАппаратs.FirstOrDefault(s => s.СерийныйНомер == serialNumber);
                machine.Местоположение = updateMachine.Местоположение;
                machine.Модель = updateMachine.Модель;
                machine.Доход = updateMachine.Доход;
                machine.ИнвентарныйНомер = updateMachine.ИнвентарныйНомер;
                machine.ДатаИзготовления = updateMachine.ДатаИзготовления;
                machine.ДатаНачалаЭксплуатации = updateMachine.ДатаНачалаЭксплуатации;
                machine.КодИзготовитель = updateMachine.КодИзготовитель;
                machine.КодКалендарь = updateMachine.КодКалендарь;
                machine.КодРесурс = updateMachine.КодРесурс;
                machine.КодСтатус = updateMachine.КодСтатус;
                machine.КодТипАппарата = updateMachine.КодТипАппарата;
                machine.КодСтранаПроизводства = updateMachine.КодСтранаПроизводства;
                machine.КодСотрудник = null;
                machine.КодПользователь = null;

                _context.SaveChanges();
                return Ok(machine);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ошибка: {ex.Message}");
            }
        }

        [HttpDelete("{serialNumber:long}")]
        public IActionResult DeleteUser(long serialNumber)
        {
            var machine = _context.ВендинговыйАппаратs.FirstOrDefault(s => s.СерийныйНомер == serialNumber);
            if (machine is null)
            {
                return NotFound();
            }
            _context.ВендинговыйАппаратs.Remove(machine);
            _context.SaveChanges();
            return Ok(machine);
        }
    }
}

