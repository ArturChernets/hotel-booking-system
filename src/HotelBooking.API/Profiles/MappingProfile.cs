using AutoMapper;
using HotelBooking.API.Models.Entities;
using HotelBooking.API.Models.ViewModels.Customer;
using HotelBooking.API.Models.ViewModels.Room;
using HotelBooking.API.Models.ViewModels.Booking;
using HotelBooking.API.Models.ViewModels.Payment;
using HotelBooking.API.Models.ViewModels.Employee;
using HotelBooking.API.Models.ViewModels.EmployeeRoom;

namespace HotelBooking.API.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Customer, CustomerViewModel>();
            CreateMap<CreateCustomerRequest, Customer>();
            CreateMap<UpdateCustomerRequest, Customer>();

            CreateMap<Room, RoomViewModel>();
            CreateMap<CreateRoomRequest, Room>();
            CreateMap<UpdateRoomRequest, Room>();

            CreateMap<Booking, BookingViewModel>()
                .ForMember(dest => dest.CustomerName, opt => 
                    opt.MapFrom(src => $"{src.Customer.FirstName} {src.Customer.LastName}"))
                .ForMember(dest => dest.RoomType, opt => opt.MapFrom(src => src.Room.Type))
                .ForMember(dest => dest.RoomPrice, opt => opt.MapFrom(src => src.Room.Price));
            CreateMap<CreateBookingRequest, Booking>();
            CreateMap<UpdateBookingRequest, Booking>();

            CreateMap<Payment, PaymentViewModel>()
                .ForMember(dest => dest.CustomerName, opt => 
                    opt.MapFrom(src => $"{src.Booking.Customer.FirstName} {src.Booking.Customer.LastName}"))
                .ForMember(dest => dest.RoomType, opt => opt.MapFrom(src => src.Booking.Room.Type));
            CreateMap<CreatePaymentRequest, Payment>();
            CreateMap<UpdatePaymentRequest, Payment>();

            CreateMap<Employee, EmployeeViewModel>();
            CreateMap<CreateEmployeeRequest, Employee>();
            CreateMap<UpdateEmployeeRequest, Employee>();

            CreateMap<EmployeeRoom, EmployeeRoomViewModel>()
                .ForMember(dest => dest.EmployeeName, opt => 
                    opt.MapFrom(src => $"{src.Employee.FirstName} {src.Employee.LastName}"))
                .ForMember(dest => dest.RoomType, opt => opt.MapFrom(src => src.Room.Type));
            CreateMap<CreateEmployeeRoomRequest, EmployeeRoom>();
            CreateMap<UpdateEmployeeRoomRequest, EmployeeRoom>();
        }
    }
}