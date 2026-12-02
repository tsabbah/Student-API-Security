using FirstProjApi1.DataSimulation;
using FirstProjApi1.Model;
using FirstProjApi1.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FirstProjApi1.Controllers
{


    [Authorize]
    [Route("api/Students")]
    [ApiController]
    public class MyFirstApiController : ControllerBase
    {


        private readonly ILogger<MyFirstApiController> _logger;

        public MyFirstApiController(ILogger<MyFirstApiController> logger)
        {
            _logger = logger;
        }


        [Authorize(Roles ="Admin")]
        [HttpGet("AllStudents")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<StudentResponse>> GetAllStudents()
        {
            if(ClsDataSimulation.StudentsLis.Count==0)
                return NotFound("No Students Found");

            return Ok(ClsDataSimulation.StudentsLis.Select(StudentResponse.FromStudent));
        }


        [AllowAnonymous]
        [HttpGet("PassedStudents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<StudentResponse>> GetPassedStudents()
        {

            if (ClsDataSimulation.StudentsLis.Count == 0)
                return NotFound("No Students Found");

            var PassedStudents = ClsDataSimulation.StudentsLis.Where(s => s.Grade >= 50).Select(StudentResponse.FromStudent).ToList();

            if (PassedStudents.Count == 0)
                return NotFound("No Students Passed Found");

            return Ok(PassedStudents);

        }


        [AllowAnonymous]
        [HttpGet("AvgStudentsGrade")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Double> GetAvgGradeStudents()
        {

            if (ClsDataSimulation.StudentsLis.Count == 0)
                return NotFound("No Students Found");

            var AvgStudentsGrade=ClsDataSimulation.StudentsLis.Average(s=>s.Grade);

            return Ok(AvgStudentsGrade);

        }


        [HttpGet("StudentByID/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<StudentResponse>> GetStudentByID(int ID, [FromServices] IAuthorizationService authorizationService)
        {
            if (ID < 1)
                return BadRequest("Error ID Enter");

            if (ClsDataSimulation.StudentsLis == null)
                return NotFound("No Students Found");

            var StudentByID = ClsDataSimulation.StudentsLis.FirstOrDefault(s => s.Id == ID);

            if (StudentByID == null)
                return NotFound($"No Student By ID: {ID}");


            var authResult = await authorizationService.AuthorizeAsync(User, ID, "StudentOwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid();


            return Ok(StudentResponse.FromStudent(StudentByID));

        }


        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}", Name = "DeleteStudent")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteStudent(int id)
        {


        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";


            var adminId = User.FindFirstValue(
                ClaimTypes.NameIdentifier) ?? "unknown";


            if (id < 1)
            {
                _logger.LogWarning(
                    "Admin action blocked (invalid id). AdminId={AdminId}, Action=DeleteStudent, TargetId={TargetId}, IP={IP}",
                    adminId,
                    id,
                    ip
                );

                return BadRequest($"Not accepted ID {id}");
            }


            var student = ClsDataSimulation.StudentsLis.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning(
                    "Admin action failed (target not found). AdminId={AdminId}, Action=DeleteStudent, TargetId={TargetId}, IP={IP}",
                    adminId,
                    id,
                    ip
                );

                return NotFound($"Student with ID {id} not found.");
            }


            _logger.LogInformation(
                "Admin action started. AdminId={AdminId}, Action=DeleteStudent, TargetId={TargetId}, TargetEmail={TargetEmail}, IP={IP}",
                adminId,
                student.Id,
                student.Email,
                ip
            );


            ClsDataSimulation.StudentsLis.Remove(student);


            _logger.LogInformation(
                "Admin action succeeded. AdminId={AdminId}, Action=DeleteStudent, TargetId={TargetId}, IP={IP}",
                adminId,
                id,
                ip
            );

            return Ok($"Student with ID {id} has been deleted.");
        }


        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateStudent/{id}")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult UpdateStudent(int id, ClsStudents UpdateStudent)
        {

            if (id < 1)
                return BadRequest("Error Enter ID");

            if (ClsDataSimulation.StudentsLis.Count == 0)
                return NotFound("No Students Found");

            var student = ClsDataSimulation.StudentsLis.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            student.Name = UpdateStudent.Name;
            student.Age = UpdateStudent.Age;
            student.Grade = UpdateStudent.Grade;


            return Ok("Updated!");

        }


        }
}
