using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for Quiz
/// </summary>
public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.ToTable("Quizzes");

        builder.HasKey(q => q.Id); // Quiz har et guid Id
        builder.Property(q => q.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(q => q.Title).IsRequired();
    }
}