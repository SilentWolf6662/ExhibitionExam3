using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for Question
/// </summary>
public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");

        builder.HasKey(q => q.Id); // question har et guid Id
        builder.Property(q => q.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(q => q.Context).IsRequired();
    }
}