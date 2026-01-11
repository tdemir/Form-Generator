using FormGenerator.Server.Data;
using FormGenerator.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace FormGenerator.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FormsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FormsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ActionResult<List<FormDefinition>>> GetForms()
        {
            return await _context.Forms.OrderByDescending(f => f.CreatedDate).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FormDefinition>> GetForm(int id)
        {
            var form = await _context.Forms
                .Include(f => f.Groups)
                .Include(f => f.Fields)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (form == null)
            {
                return NotFound();
            }

            // Ensure order
            form.Groups = form.Groups.OrderBy(g => g.Order).ToList();
            form.Fields = form.Fields.OrderBy(f => f.Order).ToList();

            return form;
        }

        [Authorize(Roles = AppRoles.SuperAdmin)]
        [HttpPost]
        public async Task<ActionResult<FormDefinition>> CreateForm(FormDefinition form)
        {
            // Fix up temporary negative IDs for new groups and fields
            FixGroupRelationships(form);

            _context.Forms.Add(form);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetForm), new { id = form.Id }, form);
        }

        [Authorize(Roles = AppRoles.SuperAdmin)]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateForm(int id, FormDefinition form)
        {
            if (id != form.Id)
            {
                return BadRequest();
            }

            var existingForm = await _context.Forms
                .Include(f => f.Groups)
                .Include(f => f.Fields)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (existingForm == null)
            {
                return NotFound();
            }

            // Update parent properties
            _context.Entry(existingForm).CurrentValues.SetValues(form);

            // ---------------------------------------------------------
            // 1. Handle Groups Update
            // ---------------------------------------------------------
            // Delete removed groups
            foreach (var existingGroup in existingForm.Groups.ToList())
            {
                if (!form.Groups.Any(g => g.Id == existingGroup.Id && g.Id > 0))
                {
                    _context.FormFieldGroups.Remove(existingGroup);
                }
            }

            // Map to track temp ID (-x) -> New Group Instance (Id=0)
            var tempGroupMap = new Dictionary<int, FormFieldGroup>();

            // Add/Update groups
            foreach (var group in form.Groups)
            {
                var existingGroup = existingForm.Groups.FirstOrDefault(g => g.Id == group.Id && group.Id > 0);
                if (existingGroup != null)
                {
                    _context.Entry(existingGroup).CurrentValues.SetValues(group);
                }
                else
                {
                    // New group
                    // Create a NEW instance to ensure we don't mess with tracking of the incoming object with negative ID if it matters,
                    // but mostly to ensure we set Id=0 cleanly before adding to the collection.
                    var newGroup = new FormFieldGroup
                    {
                        Id = 0, // Ensure new
                        Name = group.Name,
                        Order = group.Order,
                        ShowTitle = group.ShowTitle,
                        ShowBorder = group.ShowBorder,
                        FormId = existingForm.Id
                    };

                    if (group.Id < 0)
                    {
                        tempGroupMap[group.Id] = newGroup;
                    }

                    existingForm.Groups.Add(newGroup);
                }
            }

            // ---------------------------------------------------------
            // 2. Handle Fields Update
            // ---------------------------------------------------------
            // Delete removed fields
            foreach (var existingField in existingForm.Fields.ToList())
            {
                if (!form.Fields.Any(f => f.Id == existingField.Id && f.Id > 0))
                {
                    _context.FormFields.Remove(existingField);
                }
            }

            // Add/Update fields
            foreach (var field in form.Fields)
            {
                var existingField = existingForm.Fields.FirstOrDefault(f => f.Id == field.Id && f.Id > 0);
                
                // Determine the correct group for this field
                FormFieldGroup? targetGroup = null;
                int? targetGroupId = field.GroupId;

                if (field.GroupId.HasValue)
                {
                    if (field.GroupId.Value < 0 && tempGroupMap.TryGetValue(field.GroupId.Value, out var newGroup))
                    {
                        // It links to a new group we just created
                        targetGroup = newGroup;
                        targetGroupId = 0; // Will be set by EF when related object is saved
                    }
                    else if (field.GroupId.Value > 0)
                    {
                         // Existing group? Find it in existingForm.Groups to be safe?
                         // Or just let FK handle it.
                    }
                }

                if (existingField != null)
                {
                    // Update existing field
                    _context.Entry(existingField).CurrentValues.SetValues(field);
                    
                    // Manually fix up relationship if it changed to a new group
                    if (targetGroup != null)
                    {
                        existingField.Group = targetGroup;
                    }
                }
                else
                {
                    // Add new field
                    var newField = new FormField
                    {
                        Id = 0,
                        Name = field.Name,
                        Label = field.Label,
                        Type = field.Type,
                        Required = field.Required,
                        ShowLabel = field.ShowLabel,
                        VisibleInList = field.VisibleInList,
                        Order = field.Order,
                        Configuration = field.Configuration,
                        FormId = existingForm.Id,
                        GroupId = targetGroupId,
                        Group = targetGroup
                    };
                    
                    existingForm.Fields.Add(newField);
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FormExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        private void FixGroupRelationships(FormDefinition form)
        {
            // Map of Temporary ID -> Group Object
            var tempGroupMap = form.Groups.Where(g => g.Id < 0).ToDictionary(g => g.Id);

            foreach (var field in form.Fields)
            {
                if (field.GroupId.HasValue && field.GroupId.Value < 0)
                {
                    if (tempGroupMap.TryGetValue(field.GroupId.Value, out var group))
                    {
                        field.Group = group;
                        field.GroupId = 0; // Reset FK so EF doesn't try to save -1
                    }
                }
                else if (field.GroupId.HasValue && field.GroupId.Value > 0)
                {
                     // Existing group, ensure reference is null if we want to rely on ID,
                     // or find the group in form.Groups if we want to update it.
                     // Usually just ID is fine for existing.
                }
                

                if (field.Id < 0)
                {
                    field.Id = 0;
                }
            }

            // Reset temp IDs for groups to 0 so they are inserted
            foreach (var group in tempGroupMap.Values)
            {
                group.Id = 0;
            }

            
        }

        [Authorize(Roles = AppRoles.SuperAdmin)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteForm(int id)
        {
            var form = await _context.Forms.FindAsync(id);
            if (form == null)
            {
                return NotFound();
            }

            form.IsDeleted = true;
            form.DeletedDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FormExists(int id)
        {
            return _context.Forms.Any(e => e.Id == id);
        }
    }
}
