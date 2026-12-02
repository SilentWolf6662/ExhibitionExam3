using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.Persistence.Configurations;
public class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.ToTable("Players");

        builder.HasKey(p => p.Id); // Spilleren har et guid Id
        builder.Property(p => p.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(p => p.QuizId).IsRequired();

        // Optimistisk concurrency: UPDATE ... WHERE Version = <den hentede version>, ellers DbUpdateConcurrencyException
        builder.Property(p => p.Version).IsConcurrencyToken();

        builder.OwnsMany(p => p.Answers, a =>
        {
            a.ToTable("PlayerAnswers");
            a.WithOwner().HasForeignKey("PlayerId");
            a.HasKey("PlayerId", nameof(PlayerAnswer.QuestionId));
            // Id'et kommer fra domænet. Uden denne linje tror EF, at databasen laver det, og gemmer nye rækker som UPDATE i stedet for INSERT
            a.Property(x => x.QuestionId).ValueGeneratedNever();
        });

        builder.Navigation(p => p.Answers)
            .HasField("_answers")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

