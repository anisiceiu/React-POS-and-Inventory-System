using AutoMapper;
using Northwind.Application.DTOs;
using Northwind.Application.Interfaces;
using Northwind.Core.Interfaces;
using Northwind.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var Users = await _unitOfWork.UserRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(Users);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var User = await _unitOfWork.UserRepository.GetByIdAsync(id);
            return User == null ? null : _mapper.Map<UserDto>(User);
        }

        public async Task<UserDto> CreateAsync(UserDto UserDto)
        {
            if (await _unitOfWork.AccountRepository.AnyAsync(u => u.Username == UserDto.Username, false))
                throw new Exception("Username already exists");

            if (await _unitOfWork.AccountRepository.AnyAsync(u => u.Email == UserDto.Email, false))
                throw new Exception("Email already exists");

            // Create password hash and salt
            CreatePasswordHash(UserDto.Password, out byte[] passwordHash, out byte[] passwordSalt);

            var userEntity = _mapper.Map<User>(UserDto);
            userEntity.PasswordHash = passwordHash;
            userEntity.PasswordSalt = passwordSalt;
            userEntity.CreatedAt = DateTime.UtcNow;

            // Save user
            await _unitOfWork.AccountRepository.AddAsync(userEntity);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<UserDto>(UserDto);
        }

        public void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        public async Task<bool> UpdateAsync(UserDto UserDto)
        {
            var user = _mapper.Map<User>(UserDto);
            await _unitOfWork.UserRepository.UpdateAsync(user);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _unitOfWork.UserRepository.GetByIdAsync(id);
            if (user == null) return false;
            await _unitOfWork.UserRepository.DeleteAsync(user);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0;
        }
    }
}
