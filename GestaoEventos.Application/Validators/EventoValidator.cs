using FluentValidation;
using GestaoEvento.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GestaoEvento.Application.Validators
{
    public class  EventoValidator : AbstractValidator<Evento>
    {
        public EventoValidator()
        {
            RuleFor(e => e.Nome)
                .NotEmpty().WithMessage("O nome do evento é obrigatório.")
                .MaximumLength(100).WithMessage("O nome do evento deve ter no máximo 100 caracteres.");
            RuleFor(e => e.Descricao)
                .NotEmpty().WithMessage("A descrição do evento é obrigatória.")
                .MaximumLength(500).WithMessage("A descrição do evento deve ter no máximo 500 caracteres.");
            RuleFor(e => e.Data)
                .GreaterThan(DateTime.Now).WithMessage("A data do evento deve ser futura.");
            RuleFor(e => e.VagasTotais)
                .GreaterThan(0).WithMessage("O número total de vagas deve ser maior que zero.");
            RuleFor(e => e.Preco)
                .GreaterThanOrEqualTo(0).WithMessage("O preço do evento não pode ser negativo.");
            RuleFor(e => e.Local)
                .NotEmpty().WithMessage("O local do evento é obrigatório.")
                .MaximumLength(200).WithMessage("O local do evento deve ter no máximo 200 caracteres.");
             RuleFor(e => e.CapacidadeMaxima)
                .GreaterThan(0).WithMessage("A capacidade máxima deve ser maior que zero.")
                .GreaterThanOrEqualTo(e => e.VagasTotais).WithMessage("A capacidade máxima deve ser maior ou igual ao número total de vagas.");
        }
    }
}
