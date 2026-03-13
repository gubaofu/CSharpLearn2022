using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CSharpLearn.Model
{
    [Serializable]
    [XmlRoot("ClassRoom")]
    public class ClassRoom
    {
        [XmlAttribute("ClassName")]
        public string ClassName { get; set; }

        [XmlElement("StudentCount")]
        public int StudentCount => Students?.Count ?? 0;

        [XmlArray("Students")]
        [XmlArrayItem("Student")]
        public List<Student> Students { get; set; }

        public ClassRoom()
        {
            Students = new List<Student>();
        }
    }
}
