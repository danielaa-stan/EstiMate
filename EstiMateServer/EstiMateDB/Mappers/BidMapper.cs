using EstiMateDB.DTOs;
using EstiMateDB.Models;
using Riok.Mapperly.Abstractions;
using System.Collections.Generic;

namespace EstiMateDB.Mappers
{
    [Mapper]
    public partial class BidMapper
    {
        public BidMapper(UserMapper userMapper)
        {
            UserMapper = userMapper;
        }
        // Creating (Input: DTO -> Domain Model)
        public partial Bid MapToBid(BidCreateDto dto);

        // Reading (Output: Domain Model -> DTO)
        [MapperIgnoreSource(nameof(Bid.Project))]
        public partial BidReadDto MapToBidReadDto(Bid bid);

        public partial List<BidReadDto> MapToBidReadDtoList(List<Bid> bids);

        [UseMapper]
        public UserMapper UserMapper { get; }
    }
}