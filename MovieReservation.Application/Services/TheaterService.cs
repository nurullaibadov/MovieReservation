using AutoMapper;
using MovieReservation.Application.DTOs.Common;
using MovieReservation.Application.DTOs.Theater;
using MovieReservation.Application.Interfaces.Repositories;
using MovieReservation.Application.Interfaces.Services;
using MovieReservation.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieReservation.Application.Services
{
    public class TheaterService : ITheaterService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TheaterService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ServiceResponse<TheaterDto>> GetTheaterByIdAsync(int id)
        {
            var theater = await _unitOfWork.Theaters.GetByIdAsync(id);
            if (theater == null)
            {
                return ServiceResponse<TheaterDto>.FailureResponse("Theater not found");
            }

            var theaterDto = _mapper.Map<TheaterDto>(theater);
            return ServiceResponse<TheaterDto>.SuccessResponse(theaterDto);
        }

        public async Task<ServiceResponse<IEnumerable<TheaterDto>>> GetAllTheatersAsync()
        {
            var theaters = await _unitOfWork.Theaters.GetAllAsync();
            var theaterDtos = _mapper.Map<IEnumerable<TheaterDto>>(theaters);
            return ServiceResponse<IEnumerable<TheaterDto>>.SuccessResponse(theaterDtos);
        }

        public async Task<ServiceResponse<IEnumerable<TheaterDto>>> GetTheatersByCityAsync(string city)
        {
            var theaters = await _unitOfWork.Theaters.GetTheatersByCityAsync(city);
            var theaterDtos = _mapper.Map<IEnumerable<TheaterDto>>(theaters);
            return ServiceResponse<IEnumerable<TheaterDto>>.SuccessResponse(theaterDtos);
        }

        public async Task<ServiceResponse<TheaterDetailsDto>> GetTheaterDetailsAsync(int id)
        {
            var theater = await _unitOfWork.Theaters.GetTheaterWithHallsAsync(id);
            if (theater == null)
            {
                return ServiceResponse<TheaterDetailsDto>.FailureResponse("Theater not found");
            }

            var theaterDetailsDto = _mapper.Map<TheaterDetailsDto>(theater);
            return ServiceResponse<TheaterDetailsDto>.SuccessResponse(theaterDetailsDto);
        }

        public async Task<ServiceResponse<TheaterDto>> CreateTheaterAsync(CreateTheaterDto createTheaterDto)
        {
            var theater = _mapper.Map<Theater>(createTheaterDto);
            await _unitOfWork.Theaters.AddAsync(theater);
            await _unitOfWork.SaveChangesAsync();

            var theaterDto = _mapper.Map<TheaterDto>(theater);
            return ServiceResponse<TheaterDto>.SuccessResponse(theaterDto, "Theater created successfully");
        }

        public async Task<ServiceResponse<TheaterDto>> UpdateTheaterAsync(int id, UpdateTheaterDto updateTheaterDto)
        {
            var theater = await _unitOfWork.Theaters.GetByIdAsync(id);
            if (theater == null)
            {
                return ServiceResponse<TheaterDto>.FailureResponse("Theater not found");
            }

            if (!string.IsNullOrEmpty(updateTheaterDto.Name))
                theater.Name = updateTheaterDto.Name;
            if (!string.IsNullOrEmpty(updateTheaterDto.Address))
                theater.Address = updateTheaterDto.Address;
            if (!string.IsNullOrEmpty(updateTheaterDto.City))
                theater.City = updateTheaterDto.City;
            if (!string.IsNullOrEmpty(updateTheaterDto.State))
                theater.State = updateTheaterDto.State;
            if (!string.IsNullOrEmpty(updateTheaterDto.ZipCode))
                theater.ZipCode = updateTheaterDto.ZipCode;
            if (!string.IsNullOrEmpty(updateTheaterDto.Phone))
                theater.Phone = updateTheaterDto.Phone;
            if (!string.IsNullOrEmpty(updateTheaterDto.Email))
                theater.Email = updateTheaterDto.Email;
            if (updateTheaterDto.Latitude.HasValue)
                theater.Latitude = updateTheaterDto.Latitude.Value;
            if (updateTheaterDto.Longitude.HasValue)
                theater.Longitude = updateTheaterDto.Longitude.Value;

            await _unitOfWork.Theaters.UpdateAsync(theater);
            await _unitOfWork.SaveChangesAsync();

            var theaterDto = _mapper.Map<TheaterDto>(theater);
            return ServiceResponse<TheaterDto>.SuccessResponse(theaterDto, "Theater updated successfully");
        }

        public async Task<ServiceResponse<bool>> DeleteTheaterAsync(int id)
        {
            var theater = await _unitOfWork.Theaters.GetByIdAsync(id);
            if (theater == null)
            {
                return ServiceResponse<bool>.FailureResponse("Theater not found");
            }

            theater.IsDeleted = true;
            theater.DeletedDate = DateTime.UtcNow;
            await _unitOfWork.Theaters.UpdateAsync(theater);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResponse<bool>.SuccessResponse(true, "Theater deleted successfully");
        }
    }
}
