using Microsoft.AspNetCore.Mvc;
using Play.Catalog.Service.Dtos;
using System;
using System.Collections.Generic;

namespace Play.Catalog.Service.Controllers
{
    [ApiController]
    [Route("itemswithoutrepository")]
    public class ItemsWithoutrepositoryController : ControllerBase
    {
        // Temporary in-memory store
        private static readonly List<ItemDto> items = [
            new ItemDto
            {
                Id = Guid.NewGuid(),
                Name = "Potion",
                Description = "Restore a small amount of health",
                Price = 10.0m,
                CreatedDate = DateTimeOffset.UtcNow
            },
            new ItemDto
            {
                Id = Guid.NewGuid(),
                Name = "Antidote",
                Description = "Cures poison",
                Price = 20.0m,
                CreatedDate = DateTimeOffset.UtcNow
            },
            new ItemDto
            {
                Id = Guid.NewGuid(),
                Name = "Bronze Sword",
                Description = "Deals a moderate amount of damage",
                Price = 30.0m,
                CreatedDate = DateTimeOffset.UtcNow
            }
        ];

        [HttpGet]
        public ActionResult<IEnumerable<ItemDto>> GetItems()
        {
            return Ok(items);
        }

        [HttpGet("{id}")]
        public ActionResult<ItemDto> GetItem(Guid id)
        {
            var item = items.Find(i => i.Id == id);
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public ActionResult<ItemDto> CreateItem(CreateItemDto createItemDto)
        {
            var item = new ItemDto
            {
                Id = Guid.NewGuid(),
                Name = createItemDto.Name,
                Description = createItemDto.Description,
                Price = createItemDto.Price,
                CreatedDate = DateTimeOffset.UtcNow
            };
            items.Add(item);
            return CreatedAtAction(nameof(GetItem), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateItem(Guid id, UpdateItemDto updateItemDto)
        {
            var index = items.FindIndex(i => i.Id == id);
            if (index == -1)
                return NotFound();

            var existingItem = items[index];
            var updatedItem = new ItemDto
            {
                Id = existingItem.Id,
                Name = updateItemDto.Name,
                Description = updateItemDto.Description,
                Price = updateItemDto.Price,
                CreatedDate = existingItem.CreatedDate
            };
            items[index] = updatedItem;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteItem(Guid id)
        {
            var index = items.FindIndex(i => i.Id == id);
            if (index == -1)
                return NotFound();

            items.RemoveAt(index);
            return NoContent();
        }
    }
}