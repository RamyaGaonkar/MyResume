using System;
namespace MyResume.Models
{
	public class ResumeViewModel
	{	
        // Top section
        public string FullName { get; set; }
        public string CurrentTitle { get; set; }
        public string ProfileSummary { get; set; }

        // Contact
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Location { get; set; }
        public List<string> Languages { get; set; }

        // Sections
        public List<string> TechnicalSkills { get; set; }
        public List<AwardItem> Awards { get; set; }
        public List<ExperienceItem> Experience { get; set; }
        public List<ProjectItem> HighlightProjects { get; set; }  
        public List<EducationItem> Education { get; set; }
        public List<string> Hobbies { get; set; }
    }

    public class AwardItem
    {
        public string Title { get; set; }
        public string YearOrContext { get; set; }
    }

    public class ExperienceItem
    {
        public string Company { get; set; }
        public string Role { get; set; }
        public string Location { get; set; }      
        public string Start { get; set; }         
        public string End { get; set; }           
        public List<string> Responsibilities { get; set; }
        public List<string> TechStack { get; set; }  
    }

    public class ProjectItem
    {
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public List<string> Highlights { get; set; }
        public List<string> TechStack { get; set; }
    }

    public class EducationItem
    {
        public string Institution { get; set; }
        public string Degree { get; set; }
        public string Period { get; set; }        
        public string ScoreOrGrade { get; set; }  
    }
}

