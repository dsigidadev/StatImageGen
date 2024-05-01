using Microsoft.EntityFrameworkCore;
using StatImageGen.Api.Core.Domain;

namespace StatImageGen.Api.Core.Services;

public class TemplateLoader : ITemplateLoader
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<Template> _templateRepository;

    public TemplateLoader(IUnitOfWork unitOfWork)
        => (_templateRepository, _unitOfWork) 
            = (unitOfWork.GetRepository<Template>(), unitOfWork);
    
    public void Load()
    {
        string folderPath = TemplateConstants.TemplatesDirectory;
        if (!Directory.Exists(folderPath))
            throw new Exception("Folder Template not found");
        string[] files = GetFilesFromDirectory(folderPath);
        var templatesFromDb = GetTemplatesFromDatabase();
       
        List<Template> templatesToDb = new();
        foreach (string filePath in files)
        {
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            var templateFromDb = templatesFromDb.FirstOrDefault(GetByName(fileName));
            if(templateFromDb is not null) 
                continue;
            var template = Template.CreateEmpty(fileName);
            templatesToDb.Add(template);
            Console.WriteLine($"File Name: {fileName} load");
        }
        
        if(!templatesToDb.Any()) return;
        var insertResult = InsertNewTemplatesToDatabase(templatesToDb);
        Console.WriteLine($"Inserted {insertResult} to database");
    }

    private Func<Template, bool> GetByName(string fileName)
        => t => t.Name == fileName;
    
    private int InsertNewTemplatesToDatabase(IEnumerable<Template> templates)
    {
        _templateRepository.InsertMany(templates);
        return _unitOfWork.Save();
    }
    
    private string[] GetFilesFromDirectory(string folderPath)
        => Directory.GetFiles(folderPath);
    
    private List<Template> GetTemplatesFromDatabase()
        =>  _templateRepository
            .GetQueryable()
            .AsNoTracking()
            .ToList();
}