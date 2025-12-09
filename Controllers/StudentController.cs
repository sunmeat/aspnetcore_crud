using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace mvc.Controllers
{
    public class StudentController : Controller // контролер для CRUD-операцій над студентами
    {
        private readonly StudentContext _context; // контекст бази даних
        public StudentController(StudentContext context) // конструктор з ін'єкцією залежностей
        {
            _context = context;
        }

        // GET: Student
        public async Task<IActionResult> Index() // дія для відображення списку всіх студентів
        {
            return View(await _context.Students.ToListAsync()); // передає асинхронно отриманий список у подання, це модель даних
            // !!! перейти у файл Views / Student / Index.cshtml, подивитися як там отримується модель (32 рядок)
            // коментарі по всьому цьому файлу, включно з тег-хелперами ASP.NET Core
        }

        // GET: Student/Details/5
        public async Task<IActionResult> Details(int? id) // дія для перегляду деталей студента по айді
        {
            if (id == null) return NotFound(); // повертає помилку 404, якщо id відсутній

            var student = await _context.Students // асинхронно шукає студента за id
                .FirstOrDefaultAsync(m => m.Id == id); // отримує перший збіг або null
            if (student == null) return NotFound(); // повертає 404, якщо студент не існує

            return View(student); // передає знайденого студента у подання
        }

        // GET: Student/Create
        // це не просто метод, це так звана дія (action) контролера
        public IActionResult Create() // відображає форму створення нового студента
        {
            return View(); // повертає порожнє подання Create.cshtml, яке містить пусту форму для введення даних користувачем
        }

        // POST: Student/Create
        [HttpPost] // позначає метод як обробник POST-запиту
        [ValidateAntiForgeryToken] // перевіряє анти-підробний токен, щоб захиститися від CSRF атак https://corewin.ua/blog/cross-site-request-forgery-csrf/
        // сам токен можна побачити в браузері, на сторінці /Student/Create (в кінці форми, <input name="__RequestVerificationToken", значення токена генерує движок Razor, новий токен формується при кожному рендерингу
        public async Task<IActionResult> Create([Bind("Id,Name,Surname,Age,GPA")] Student student) // приймає модель зі вказаними полями
        { // цей метод спрацює вже при натисненні кнопки "Submit" у формі створення
            // [Bind("Id,Name,Surname,Age,GPA")] - це нейми інпутів з форми, які будуть прив'язані до відповідних властивостей моделі Student
            // Id не передається з форми, оскільки він зазвичай генерується базою даних автоматично
            // об'єкт типу Student буде автоматично створений через інжектування, і заповнений значеннями з форми завдяки механізму модельного зв'язування (model binding) ASP.NET Core
            if (ModelState.IsValid) // перевіряє валідність даних за анотаціями моделі
            {
                _context.Add(student); // додає нового студента до контексту
                await _context.SaveChangesAsync(); // асинхронно зберігає зміни в БД
                return RedirectToAction(nameof(Index)); // перенаправляє на список студентів, nameof захищає від випадково невірно вказаної назви сторінки
            }
            return View(student); // якщо не пройшли валідацію, залишаємося на сторінці створення (плюс будуть показані повідомлення про помилки)
            // і що цікаво, заповнені дані в полях залишаться, тому що вью отримає дані по моделі студента, параметр є, тут не просто return View();
        }

        // GET: Student/Edit/5
        public async Task<IActionResult> Edit(int? id) // відображає форму редагування
        {
            if (id == null) return NotFound(); // повертає 404

            var student = await _context.Students.FindAsync(id); // шукає студента за первинним ключем
            if (student == null) return NotFound(); // повертає 404, якщо не знайдено

            return View(student); // передає студента у форму редагування
        }

        // POST: Student/Edit/5
        [HttpPost] // обробляє POST-запит на оновлення
        [ValidateAntiForgeryToken] // захист від CSRF
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Surname,Age,GPA")] Student student) // приймає id та оновлені дані
        { // навіщо два рази айді?
          // параметр int id — це ID з URL (наприклад, /Student/Edit/5).
          // об'єкт student приходить з форми(body), і там теж є властивість Id.
          // два рази потрібно з питань безпеки — щоб переконатися, що користувач редагує саме той запис, ID якого в URL, а не підсовує в формі чужий Id (anti-forgery захист).
          // тобто id з маршруту — надійний, а student.Id може бути підроблений, тому їх порівнюють, це стандартний патерн в ASP.NET Core.
            if (id != student.Id) return NotFound(); // перевіряє, чи співпадає id з маршруту та моделі, якщо ні — 404

            if (ModelState.IsValid) // перевіряє валідність введених даних
            {
                try
                {
                    _context.Update(student); // позначає об'єкт як змінений
                    await _context.SaveChangesAsync(); // зберігає зміни в БД
                }
                catch (DbUpdateConcurrencyException) // ловить помилку конкурентного оновлення, якщо хтось інший змінив або видалив запис
                {
                    if (!StudentExists(student.Id)) return NotFound(); // перевіряє, чи студент ще існує
                    else throw; // інакше пробрасує виняток далі
                }
                return RedirectToAction(nameof(Index)); // після успіху — назад до списку
            }
            return View(student); // якщо дані невалідні — повертає форму з помилками
        }

        // GET: Student/Delete/5
        public async Task<IActionResult> Delete(int? id) // відображає сторінку підтвердження видалення
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);
            if (student == null) return NotFound();
            return View(student); // показує сторінку підтвердження з даними студента
        }

        // POST: Student/Delete/5
        [HttpPost, ActionName("Delete")] // ім'я дії для маршруту — Delete, треба вказати щоб не було конфлікту з GET-дією, т.як не можна створити два методи з однаковим ім'ям та сигнатурою
        [ValidateAntiForgeryToken] // захист від CSRF
        public async Task<IActionResult> DeleteConfirmed(int id) // підтверджує видалення
        {
            var student = await _context.Students.FindAsync(id); // шукає студента
            if (student != null) // якщо знайдено
            {
                _context.Students.Remove(student); // видаляє з контексту
            }
            await _context.SaveChangesAsync(); // зберігає видалення в БД
            return RedirectToAction(nameof(Index)); // перенаправляє на список
        }

        private bool StudentExists(int id) // перевіряє існування студента за id
        {
            return _context.Students.Any(e => e.Id == id); // повертає true, якщо є хоча б один збіг
        }
    }
}