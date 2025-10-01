using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using apiestudiante.DTOs;
using apiestudiante.Models;
using Microsoft.EntityFrameworkCore;

namespace apiestudiante.Services
{
    public class EstudianteService : IEstudianteService 
    {
        private readonly DbestudiantesContext _context;

        public EstudianteService(DbestudiantesContext context)
        {
            _context = context;
        }


        public Task<List<Estudiante>> GetAllEstudiantesAsync()
        {
            return _context.Estudiantes.ToListAsync();
            
            
        }
         public async Task<Estudiante> GetEstudianteByIdAsync(int id)
        {
            return await _context.Estudiantes.FindAsync(id);
        }


        public async Task<Estudiante> CreateEstudianteAsync(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();
            return estudiante;
        }

        public async Task<Estudiante> UpdateEstudianteAsync(int id, UpdateEstudianteDto dto)
        {
           var existente = await _context.Estudiantes.FindAsync(id);
            if (existente == null)
            {
                return null;
            }
      
           
            existente.Telefono = dto.Telefono;
            existente.Direccion = dto.Direccion;
            existente.Carrera = dto.Carrera;
            existente.Semestre = dto.Semestre;

            await _context.SaveChangesAsync();
            return existente;

        }

        public async Task<bool> DeleteEstudianteAsync(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
            {
                return false;
            }

            _context.Estudiantes.Remove(estudiante);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}

public interface IEstudianteService
{
    Task<List<Estudiante>> GetAllEstudiantesAsync();
    Task<Estudiante> GetEstudianteByIdAsync(int id);
    Task<Estudiante> CreateEstudianteAsync(Estudiante estudiante);
    Task<Estudiante> UpdateEstudianteAsync(int id, UpdateEstudianteDto dto);
    Task<bool> DeleteEstudianteAsync(int id);
}