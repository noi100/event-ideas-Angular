using Microsoft.AspNetCore.Mvc;

namespace EventIdeasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventIdeasController : ControllerBase
    {
        // רשימה ששומרת את הנתונים בזיכרון של השרת
        private static List<EventIdea> _ideas = new List<EventIdea>
        {
            new EventIdea { Id = 1, Name = "סדנת שוקולד חווייתית", ActivityType = "סדנה", TargetAudience = "ילדים", Time = 60, Status = "ממתין לאישור" },
            new EventIdea { Id = 2, Name = "הרצאה על בינה מלאכותית", ActivityType = "הרצאה", TargetAudience = "מבוגרים", Time = 90, Status = "מאושר" }
        };

        // קבלת כל הרעיונות
        [HttpGet]
        public ActionResult<IEnumerable<EventIdea>> GetAll()
        {
            return Ok(_ideas);
        }

        //  קבלת רעיון ספציפי לפי מזהה
        [HttpGet("{id}")]
        public ActionResult<EventIdea> GetById(int id)
        {
            var idea = _ideas.FirstOrDefault(x => x.Id == id);
            if (idea == null) return NotFound("הרעיון לא נמצא");
            return Ok(idea);
        }

        //  הוספת רעיון חדש
        [HttpPost]
        public ActionResult<EventIdea> Insert([FromBody] EventIdea newIdea)
        {
            // שדות חובה
            if (string.IsNullOrEmpty(newIdea.Name) || string.IsNullOrEmpty(newIdea.ActivityType) || string.IsNullOrEmpty(newIdea.TargetAudience))
            {
                return BadRequest("נא למלא את כל השדות!");
            }

            // בדיקה של 3 תווים
            if (newIdea.Name.Trim().Length < 3)
            {
                return BadRequest("שגיאה בשרת: שם הרעיון חייב להכיל לפחות 3 תווים!");
            }

            //   משך הזמן חייב להיות חיובי
            if (newIdea.Time <= 0)
            {
                return BadRequest("שגיאה בשרת: משך הזמן חייב להיות מספר חיובי וגדול מ-0!");
            }

            // בדיקת כפילות שם
            if (_ideas.Any(x => x.Name.Trim().ToLower() == newIdea.Name.Trim().ToLower()))
            {
                return BadRequest("שגיאה: כבר קיים רעיון עם שם כזה במערכת!");
            }

            // אם הכל תקין
            newIdea.Id = _ideas.Count > 0 ? _ideas.Max(x => x.Id) + 1 : 1;
            newIdea.Status = "ממתין לאישור";

            _ideas.Add(newIdea);
            return Ok(newIdea);
        }

        //  עדכון רעיון קיים
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] EventIdea updatedIdea)
        {
            var existingIdea = _ideas.FirstOrDefault(x => x.Id == id);
            if (existingIdea == null) return NotFound("הרעיון לעדכון לא נמצא");

            existingIdea.Name = updatedIdea.Name;
            existingIdea.ActivityType = updatedIdea.ActivityType;
            existingIdea.TargetAudience = updatedIdea.TargetAudience;
            existingIdea.Time = updatedIdea.Time;

            return NoContent();
        }

        //  מחיקת רעיון
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var idea = _ideas.FirstOrDefault(x => x.Id == id);
            if (idea == null) return NotFound("הרעיון למחיקה לא נמצא");

            _ideas.Remove(idea);
            return NoContent();
        }
    }
}