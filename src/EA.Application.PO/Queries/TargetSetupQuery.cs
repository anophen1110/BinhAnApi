using DocumentFormat.OpenXml.VariantTypes;
using EA.Application.PO.DTOs;
using EA.Domain.PO.Interfaces;
using EA.Domain.PO.Models;
using EA.NetDevPack.FopExpression;
using EA.NetDevPack.Queries;
using System.ComponentModel.DataAnnotations;
using static System.Net.Mime.MediaTypeNames;

namespace EA.Application.PO.Queries
{
    public class TargetSetupListboxQuery : IQuery<IEnumerable<TargetSetupComboBoxDto>>
    {
        public TargetSetupListboxQuery()
        {
        }
    }
    public class TargetSetupQueryById : IQuery<TargetSetupItemDto>
    {
        public TargetSetupQueryById(IEnumerable<Guid> ids)
        {
            Ids = ids;
        }
        public IEnumerable<Guid> Ids { get; set; }
    }
    public class TargetSetupQueryByParentId : IQuery<IEnumerable<TargetSetupItemDto>>
    {
        public TargetSetupQueryByParentId(Guid? id)
        {
            Id = id;
        }
        public Guid? Id { get; set; }
    }

    public class TargetSetupQuery : FopQuery, IQuery<PagedResult<IEnumerable<TargetSetupDto>>>
    {
        public TargetSetupQuery(string keyword, string filter, string order, int pageNumber, int pageSize)
        {
            Keyword = keyword;
            Filter = filter;
            Order = order;
            PageNumber = pageNumber;
            PageSize = pageSize;
        }
        public string? Keyword { get; set; }
    }
    public class TargetSetupQueryAll : IQuery<IEnumerable<TargetSetupGroupDto>>
    {
    }
    public class TargetSetupQueryHandler : 
        IQueryHandler<TargetSetupQuery, PagedResult<IEnumerable<TargetSetupDto>>>,
        IQueryHandler<TargetSetupListboxQuery, IEnumerable<TargetSetupComboBoxDto>>,
        IQueryHandler<TargetSetupQueryById, TargetSetupItemDto>,
        IQueryHandler<TargetSetupQueryByParentId, IEnumerable<TargetSetupItemDto>>,
        IQueryHandler<TargetSetupQueryAll, IEnumerable<TargetSetupGroupDto>>
    {
        private readonly ITargetSetupRepository _repository;
        private readonly ICriteriaGroupRepository _criteriaGroupRepository;
        public TargetSetupQueryHandler(ITargetSetupRepository respository, ICriteriaGroupRepository criteriaGroupRepository)
        {
            _repository = respository;
            _criteriaGroupRepository = criteriaGroupRepository;
        }

        public async Task<PagedResult<IEnumerable<TargetSetupDto>>> Handle(TargetSetupQuery request, CancellationToken cancellationToken)
        {
            var response = new PagedResult<IEnumerable<TargetSetupDto>>();

            var fopRequest = FopExpressionBuilder<TargetSetup>.Build(request.Filter, request.Order, request.PageNumber, request.PageSize);

            var (datas, count) = await _repository.Filter(request.Keyword, fopRequest);
            var criteriaGroups = await _criteriaGroupRepository.GetAll();
            var result = datas.Select(item => new TargetSetupDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                SortOrder = item.SortOrder,
                MethodEvaluete = item.MethodEvaluete,
                Description = item.Description,
                CriteriaGroupName = criteriaGroups.FirstOrDefault(x => x.Id == item.CriteriaGroupId)?.Name,
                Formula = item.Formula,
                MaximumScore = item.MaximumScore,
                PassingScore = item.PassingScore,
                Status = item.Status,
                ParentId   =item.ParentId,
                ParentName = item.ParentId is not null ? datas.FirstOrDefault(i => i.Id == item.ParentId)?.Name: null,
                CreatedBy = item.CreatedBy,
                CreatedByName = item.CreatedByName,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedByName = item.UpdatedByName,
                UpdatedDate = item.UpdatedDate
            });
            var detail = result.Count() > 0 ? BuildTree(result) : result;
            response.Items = detail;
            response.TotalCount = count;
            response.PageNumber = request.PageNumber;
            response.PageSize = request.PageSize;
            return response;
        }

        public async Task<IEnumerable<TargetSetupComboBoxDto>> Handle(TargetSetupListboxQuery request, CancellationToken cancellationToken)
        {
            var datas = await _repository.GetAll();
            var dataTree = datas.Select(data => new TargetSetupComboBoxDto()
            {
                Value = data.Id,
                Label = data.Name,
                ParentId = data.ParentId,
                SortOrder = data.SortOrder,
                CriteriaGroupId = data.CriteriaGroupId
            });
            var result = BuildTreeCombobox(dataTree);
            return result;
        }

        public async Task<TargetSetupItemDto> Handle(TargetSetupQueryById request, CancellationToken cancellationToken)
        {
            var datas = await _repository.Filter(request.Ids);
            var result = datas.Select(item => new TargetSetupItemDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                MethodEvaluete = item.MethodEvaluete,
                Status = item.Status,
                ParentId = item.ParentId,
                Description = item.Description,
                Formula = item.Formula,
                MaximumScore = item.MaximumScore,
                PassingScore = item.PassingScore,
                CreatedBy = item.CreatedBy,
                CreatedByName = item.CreatedByName,
                SortOrder = item.SortOrder,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedByName = item.UpdatedByName,
                UpdatedDate = item.UpdatedDate,
                CriteriaGroupId = item.CriteriaGroupId
            }).ToList();

            return result.Count() > 0 ? BuildTreeAndReturnRootNodes(result) : null;
        }
        public async Task<IEnumerable<TargetSetupItemDto>> Handle(TargetSetupQueryByParentId request, CancellationToken cancellationToken)
        {
            var datas = await _repository.Filter(request.Id);
            var result = datas.Select(item => new TargetSetupItemDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                MethodEvaluete = item.MethodEvaluete,
                Status = item.Status,
                ParentId = item.ParentId,
                SortOrder = item.SortOrder
            }).ToList();
            return result;
        }
        public async Task<IEnumerable<TargetSetupGroupDto>> Handle(TargetSetupQueryAll request, CancellationToken cancellationToken)
        {
            var datas = await _repository.GetAll();
            var criteriaGroups = await _criteriaGroupRepository.GetAll();
            var result = datas.Select(item => new TargetSetupDto()
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                SortOrder = item.SortOrder,
                MethodEvaluete = item.MethodEvaluete,
                Description = item.Description,
                CriteriaGroupName = criteriaGroups.FirstOrDefault(x => x.Id == item.CriteriaGroupId)?.Name,
                CriteriaGroupId = item.CriteriaGroupId,
                Formula = item.Formula,
                MaximumScore = item.MaximumScore,
                PassingScore = item.PassingScore,
                Status = item.Status,
                ParentId = item.ParentId,
                CreatedBy = item.CreatedBy,
                CreatedByName = item.CreatedByName,
                CreatedDate = item.CreatedDate,
                UpdatedBy = item.UpdatedBy,
                UpdatedByName = item.UpdatedByName,
                UpdatedDate = item.UpdatedDate
            });
            var item = result.Count() > 0 ? BuildTree(result) : result;
            var itemsAsDictionary = item.GroupBy(x => x.CriteriaGroupId).ToDictionary(
                                        group => group.Key.ToString(),
                                        group => new TargetSetupGroupDto
                                        {
                                            Id = group.Key,
                                            Name = criteriaGroups.FirstOrDefault(x => x.Id == group.Key)?.Name,
                                            Items = group.Select(x => x),
                                        }).Select(x => x.Value);
            return itemsAsDictionary;
        }

        private IEnumerable<TargetSetupDto> BuildTree(IEnumerable<TargetSetupDto> resource)
        {
            var groups = resource.GroupBy(i => i.ParentId);

            var roots = groups.FirstOrDefault(x => x.Key == null)
                              .OrderBy(x => x.SortOrder)
                              .ToList();
            if (roots.Count > 0)
            {
                var dict = groups.Where(g => g.Key != null)
                                 .ToDictionary(g => g.Key, g => g.OrderBy(x => x.SortOrder)
                                 .ToList());

                foreach (var item in roots)
                {
                    AddChildren(item, dict);
                }
            }
            return roots;
        }

        private void AddChildren(TargetSetupDto node, IDictionary<Guid?, List<TargetSetupDto>> source)
        {
            if (source.ContainsKey(node.Id))
            {
                node.Children = source[node.Id];
                //node.Expanded = true;
                foreach (var item in node.Children)
                {
                    AddChildren(item, source);
                }
            }
            else
            {
                node.Children = new List<TargetSetupDto>();
            }
        }

        private IEnumerable<TargetSetupComboBoxDto> BuildTreeCombobox(IEnumerable<TargetSetupComboBoxDto> resource)
        {
            var groups = resource.GroupBy(i => i.ParentId);

            var roots = groups.FirstOrDefault(x => x.Key == null)
                              .OrderBy(x => x.SortOrder)
                              .ToList();
            if (roots.Count > 0)
            {

                var dict = groups.Where(g => g.Key != null)
                                 .ToDictionary(g => g.Key, g => g.OrderBy(x => x.SortOrder)
                                 .ToList());

                foreach (var item in roots)
                {
                    AddChildrenCombobox(item, dict);
                }
            }
            return roots;
        }

        private void AddChildrenCombobox(TargetSetupComboBoxDto node, IDictionary<Guid?, List<TargetSetupComboBoxDto>> source)
        {
            if (source.ContainsKey(node.Value))
            {
                node.Children = source[node.Value];
                foreach (var item in node.Children)
                {
                    AddChildrenCombobox(item, source);
                }
            }
            else
            {
                node.Children = new List<TargetSetupComboBoxDto>();
            }
        }

        private TargetSetupItemDto BuildTreeAndReturnRootNodes(List<TargetSetupItemDto> flatItems)
        {
            flatItems.ForEach(i => i.Children = flatItems.Where(ch => ch.ParentId == i.Id).ToList());
            return flatItems.OrderByDescending(i => i.Children.Count).FirstOrDefault();
        }

       
    }

    

}
