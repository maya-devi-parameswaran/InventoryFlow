using InventoryFlow.Application.Features.Orders;
using InventoryFlow.Application.Features.Orders.Commands.CancelOrder;
using InventoryFlow.Application.Features.Orders.Commands.CreateOrder;
using InventoryFlow.Application.Features.Orders.Commands.DeliverOrder;
using InventoryFlow.Application.Features.Orders.Commands.ShipOrder;
using InventoryFlow.Application.Features.Orders.Queries;
using InventoryFlow.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryFlow.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<CreateOrderResult>> Create(CreateOrderCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _mediator.Send(new GetOrderByIdQuery(id), ct));

        [HttpGet("mine")]
        public async Task<ActionResult<List<OrderDto>>> GetMine(CancellationToken ct)
            => Ok(await _mediator.Send(new GetMyOrdersQuery(), ct));

        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
        {
            await _mediator.Send(new CancelOrderCommand(id), ct);
            return NoContent();
        }

        [HttpPost("{id:guid}/ship")]
        [Authorize(Roles = $"{Roles.Staff},{Roles.Admin}")]
        public async Task<IActionResult> Ship(Guid id, CancellationToken ct)
        {
            await _mediator.Send(new ShipOrderCommand(id), ct);
            return NoContent();
        }

        [HttpPost("{id:guid}/deliver")]
        [Authorize(Roles = Roles.Staff)]
        public async Task<IActionResult> Deliver(Guid id, CancellationToken ct)
        {
            await _mediator.Send(new DeliverOrderCommand(id), ct);
            return NoContent();
        }
    }
}
