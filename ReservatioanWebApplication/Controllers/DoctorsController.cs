using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ReservatioanWebApplication.Dtos_datatTransferObj_;

using ReservatioanWebApplication.MyApplication.Interfaces;
using ReservatioanWebApplication.MyDomain.Entities;
using ReservatioanWebApplication.Wrapper;

namespace ReservatioanWebApplication.Controllers
{
    [ApiVersion(1)]
    [ApiController]
    [Route("v{v:apiversion}[Controller]/[action]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;
        public DoctorsController(IDoctorService doctorService)
        {

            _doctorService = doctorService;
        }

        [HttpPost]
        //public IActionResult Add([FromBody] AddDoctorRequest dto)
        //{
            //Doctor doctor = Doctor.Add(dto.FirstName, dto.LastName, dto.BirthDate, dto.Phone, dto.MedicalCode);
            //int result = _doctorService.Add(doctor);

            //Result<int> response = Result.Success(
            //    result,
            //    message: "Doctor added successfully"
            //);

            //return Ok(response);
        //}


        [HttpPut]
        //public IActionResult Update(int id, [FromBody] UpdateDoctorRequest dto)
        //{
        //    return Ok();
        //}

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok();
        }

        [HttpGet]
        public IActionResult GetById(int id)
        {
            return Ok();

        }



        [HttpDelete]
        public IActionResult Delete(int id)
        {
            return Ok();
        }
    }
}
