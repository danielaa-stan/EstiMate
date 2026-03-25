using EstiMateDB.DTOs;
using EstiMateDB.Models;
using Riok.Mapperly.Abstractions;

namespace EstiMateDB.Mappers
{
    [Mapper]
    public partial class ContractMapper
    {
        public ContractMapper(UserMapper userMapper, ProjectMapper projectMapper)
        {
            UserMapper = userMapper;
            ProjectMapper = projectMapper;
        }
        // Creating (Input: DTO -> Domain Model)
        public partial Contract MapToContract(ContractCreateDto dto);

        // Reading (Output: Domain Model -> DTO)
        [MapperIgnoreSource(nameof(Contract.Project))]
        [MapperIgnoreSource(nameof(Contract.AcceptedBid))]
        [MapperIgnoreSource(nameof(Contract.Stages))]
        public partial ContractReadDto MapToContractReadDto(Contract contract);

        public List<ContractReadDto> MapToContractReadDtoList(IEnumerable<Contract> contracts)
        {
            if (contracts == null) return new List<ContractReadDto>();

            return contracts.Select(c => MapToContractReadDto(c)).ToList();
        }

        [UseMapper]
        public ProjectMapper ProjectMapper { get; }
        [UseMapper]
        public  UserMapper UserMapper;
    }
}