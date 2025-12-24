using AutoMapper;
using DigiExam.Application.DTOs.CustomerDto;
using DigiExam.Application.DTOs.HistoryDto;
using DigiExam.Domain.Entities;

namespace DigiExam.Application.Mapper
{
    public class Mapper : Profile
    {
        public Mapper() { 
            
            CreateMap<Customers, ResponceCustomerDto>().ReverseMap(); ;
            CreateMap<Customers, UpdateCustomerDto>().ReverseMap(); ;
            CreateMap<Customers, CreateCustomerDto>().ReverseMap();
            CreateMap<Customers, IEnumerable<ResponceCustomerDto>>().ReverseMap();

            CreateMap<Histories, ResponceHistoryDto>().ReverseMap();
            CreateMap<Histories, UpdateHistoryDto>().ReverseMap();
            CreateMap<Histories, CreateHistoryDto>().ReverseMap();  
            CreateMap<Histories, IEnumerable<ResponceHistoryDto>>().ReverseMap();
        }
    }
}
