using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveAllocation.Commands.CreateLeaveAllocation
{
    public class CreateLeaveAllocationCommandHandler : IRequestHandler<CreateLeaveAllocationCommand, Unit>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IUserService _userService;

        public CreateLeaveAllocationCommandHandler(
            IMapper mapper,
            ILeaveAllocationRepository leaveAllocationRepository,
            ILeaveTypeRepository leaveTypeRepository,
            IUserService userService)
        {
            _mapper = mapper;
            _leaveAllocationRepository = leaveAllocationRepository;
            _leaveTypeRepository = leaveTypeRepository;
            _userService = userService;
        }

        public async Task<Unit> Handle(CreateLeaveAllocationCommand request, CancellationToken cancellationToken)
        {
            var validator = new CreateLeaveAllocationCommandValidator(_leaveTypeRepository);
            var validationRequest = await validator.ValidateAsync(request, cancellationToken);

            if (validationRequest.Errors.Any())
                throw new BadRequestException("Invalid Leave Allocation Request", validationRequest);
            
            // Get Leave type for allocations
            var leaveType = await _leaveTypeRepository.GetByIdAsync(request.LeaveTypeId);

            // Get Employees
            var employees = await _userService.GetEmployees();

            // Get Period
            var period = DateTime.Now.Year;

            // Assign Allocations If an allocation doesn't already exist for period and leave type
            var allocations = new List<Domain.LeaveAllocation>();
            foreach (var employee in employees)
            {
                var allocationExists = await _leaveAllocationRepository
                    .AllocationExists(employee.Id, request.LeaveTypeId, period);

                if (!allocationExists)
                    allocations.Add(new Domain.LeaveAllocation
                    {
                        EmployeeId = employee.Id,
                        LeaveTypeId = leaveType.Id,
                        Period = period,
                        NumberOfDays = leaveType.DefaultDays
                    });

                else
                    continue;
                
            }

            if(allocations.Any())
                await _leaveAllocationRepository.AddAllocations(allocations);

            return Unit.Value;
        }
    }
}
