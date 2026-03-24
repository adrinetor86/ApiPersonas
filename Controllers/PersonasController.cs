using ApiPersonas.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPersonas.Controllers
    {
    [Route("api/[controller]")]
    [ApiController]
    public class PersonasController : ControllerBase
        {
            private List<Persona> personas;

            public PersonasController()
            {
                personas = new List<Persona>
                {
                    new Persona
                    {
                        IdPersona = 1,
                        Nombre = "Jack",
                        Email = "dad@gmail.com",
                        Edad = 2
                    },
                    new Persona
                    {
                        IdPersona = 2,
                        Nombre = "Jack",
                        Email = "torrente@gmail.com",
                        Edad = 24
                    },
                    new Persona
                    {
                        IdPersona = 3,
                        Nombre = "dembele",
                        Email = "grgrgrg@gmail.com",
                        Edad = 24
                    },
                    new Persona
                    {
                        IdPersona = 4,
                        Nombre = "Paula",
                        Email = "grtrg@gmail.com",
                        Edad = 27
                    }
                };
            }
            
            [HttpGet]
            public ActionResult<List<Persona>> Get()
            {
                return personas;
            }
            
            [HttpGet("{id}")]
            public ActionResult<Persona> Find(int id)
            {
                return personas.FirstOrDefault(x => x.IdPersona == id);
            }
        }
    
    }
