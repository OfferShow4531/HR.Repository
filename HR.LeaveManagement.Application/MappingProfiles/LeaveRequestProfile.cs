using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveRequest.Commands.CreateLeaveRequest;
using HR.LeaveManagement.Application.Features.LeaveRequest.Queries.GetLeaveRequestDetail;
using HR.LeaveManagement.Application.Features.LeaveRequest.Queries.GetLeaveRequestList;
using HR.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.MappingProfiles
{
    public class LeaveRequestProfile : Profile
    {
        public LeaveRequestProfile()
        {
            // команда создания -> доменная сущность (это чинит ваш 500 на строке 78)
            CreateMap<CreateLeaveRequestCommand, LeaveRequest>();

            // сущность -> DTO для GET-запросов (иначе list/details тоже упадут с 500)
            CreateMap<LeaveRequest, LeaveRequestListDto>()
                .ForMember(d => d.Cancelled, o => o.MapFrom(s => s.Canceled)); 
            CreateMap<LeaveRequest, LeaveRequestDetailsDto>()
                .ForMember(d => d.Cancelled, o => o.MapFrom(s => s.Canceled));
        }
    }
}
