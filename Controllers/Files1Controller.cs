using Microsoft.AspNetCore.Mvc;
using PdfReader.Models;

namespace PdfReader.Controllers
{
    public class Files1Controller : Controller
    {
        private readonly IHostEnvironment _env;
        public Files1Controller(IHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet]
        public IActionResult Index(string filename = "")
        {
            FileClass model = new FileClass();
            model.FileName = filename;

            string basePath = $"{_env.ContentRootPath}\\wwwroot\\files";
            string path = string.IsNullOrEmpty(filename) ? basePath : Path.Combine(basePath, filename);

            if (Directory.Exists(path))
            {
                foreach (string pdfPath in Directory.EnumerateFiles(path, "*.pdf"))
                {
                    model.files.Add(new FileClass()
                    {
                        FileId = model.files.Count + 1,
                        FileName = Path.GetFileName(pdfPath),
                        FilePath = pdfPath,
                        FileSize = new FileInfo(pdfPath).Length
                    });
                }
            }
            else
            {
                // Handle the case where the path is not a directory
                ModelState.AddModelError("PathError", "The specified path is not a directory.");
            }

            return View(model);
        }




        [HttpPost]
        public IActionResult Index(IFormFile file, [FromServices] IHostEnvironment env)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("FileError", "No file was uploaded or the file is empty.");
                return Index(); // Return to the GET Index method with an error
            }

            try
            {
                // Sanitize the file name to prevent path traversal attacks
                string sanitizedFileName = Path.GetFileName(file.FileName);

                // Construct the file path
                string filePath = Path.Combine(env.ContentRootPath, "wwwroot", "files", sanitizedFileName);

                // Save the file
                using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
            }
            catch (Exception ex)
            {
                // Log the exception and add an error to the model state
                ModelState.AddModelError("FileError", $"An error occurred while uploading the file: {ex.Message}");
                return Index(); // Return to the GET Index method with an error
            }

            // Redirect to the GET Index method after successful upload
            return RedirectToAction(nameof(Index));
        }


        public IActionResult pdfreadnewtab(string filename)
        {

            string path = _env.ContentRootPath+"\\wwwroot\\files\\"+filename;
           
            return File(System.IO.File.ReadAllBytes(path),"application/pdf");

        }
    }
}
