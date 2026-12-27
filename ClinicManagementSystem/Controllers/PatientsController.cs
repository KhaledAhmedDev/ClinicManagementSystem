using ClinicManagementSystem.DTOs.ClinicDTOs;
using ClinicManagementSystem.DTOs.PatientDTOs;
using ClinicManagementSystem.Services.Contract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails),statusCode:StatusCodes.Status500InternalServerError)]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
          _patientService = patientService;
        }

        [HttpGet]
        //baseUrl/api/Patients
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDto>>>GetAll(CancellationToken ct)
        {
            return Ok(await _patientService.GetAllPatientsAsync(ct));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>>GetById(int id,CancellationToken ct)
        {
            var patient = await _patientService.GetPatientByIdAsync(id, ct);
            return patient is null ? NotFound() : Ok(patient);

        }

        [HttpPost]
        //basseUrl/api/Patients
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PatientDto>>Create(CreatePatientDto dto,CancellationToken ct)
        {
            var patient = await _patientService.CreatePatientAsync(dto, ct);

            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);

        }


        [HttpPut("{id}")]
        //PUT BaseUrl/api/Patients/3
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]


        public async Task<IActionResult>Update(int id,UpdatePatientDto dto,CancellationToken ct)
        {
            return await _patientService.UpdatePatientAsync(id, dto, ct) ? NoContent() : NotFound();
        }


        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult>Delete(int id,CancellationToken ct)
        {
            return await _patientService.DeletePatientAsync(id, ct) ? NoContent() : NotFound();
        }


    }
}
