using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BlazorVending2.Models;

public partial class VendingMachines4Context : DbContext
{
    public VendingMachines4Context()
    {
    }

    public VendingMachines4Context(DbContextOptions<VendingMachines4Context> options)
        : base(options)
    {
    }

    public virtual DbSet<ВендинговыйАппарат> ВендинговыйАппаратs { get; set; }

    public virtual DbSet<ВремяОбслуживания> ВремяОбслуживанияs { get; set; }

    public virtual DbSet<ГрафикРабот> ГрафикРаботs { get; set; }

    public virtual DbSet<Заявка> Заявкаs { get; set; }

    public virtual DbSet<Изготовитель> Изготовительs { get; set; }

    public virtual DbSet<Календарь> Календарьs { get; set; }

    public virtual DbSet<МежпроверочныйИнтервал> МежпроверочныйИнтервалs { get; set; }

    public virtual DbSet<Обслуживание> Обслуживаниеs { get; set; }

    public virtual DbSet<Пользователь> Пользовательs { get; set; }

    public virtual DbSet<Приоритет> Приоритетs { get; set; }

    public virtual DbSet<Продажа> Продажаs { get; set; }

    public virtual DbSet<Ресурс> Ресурсs { get; set; }

    public virtual DbSet<Роль> Рольs { get; set; }

    public virtual DbSet<Смена> Сменаs { get; set; }

    public virtual DbSet<Сотрудник> Сотрудникs { get; set; }

    public virtual DbSet<Статус> Статусs { get; set; }

    public virtual DbSet<СтранаПроизводства> СтранаПроизводстваs { get; set; }

    public virtual DbSet<ТипАппарата> ТипАппаратаs { get; set; }

    public virtual DbSet<ТипОплаты> ТипОплатыs { get; set; }

    public virtual DbSet<Товар> Товарs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=VendingMachines4;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ВендинговыйАппарат>(entity =>
        {
            entity.HasKey(e => e.Код);

            entity.ToTable("Вендинговый_аппарат");

            entity.HasIndex(e => e.СерийныйНомер, "UQ__Вендинго__7BEC59113E4B0BBD").IsUnique();

            entity.HasIndex(e => e.ИнвентарныйНомер, "UQ__Вендинго__7C0DB97BD59863C1").IsUnique();

            entity.Property(e => e.Код).HasDefaultValueSql("(NEXT VALUE FOR [dbo].[SeqVendingID])");
            entity.Property(e => e.ДатаИзготовления).HasColumnName("Дата_изготовления");
            entity.Property(e => e.ДатаНачалаЭксплуатации).HasColumnName("Дата_начала_эксплуатации");
            entity.Property(e => e.ИнвентарныйНомер).HasColumnName("Инвентарный_номер");
            entity.Property(e => e.КодИзготовитель).HasColumnName("Код_изготовитель");
            entity.Property(e => e.КодКалендарь).HasColumnName("Код_календарь");
            entity.Property(e => e.КодОбслуживание).HasColumnName("Код_Обслуживание");
            entity.Property(e => e.КодПользователь).HasColumnName("Код_пользователь");
            entity.Property(e => e.КодПродажа).HasColumnName("Код_Продажа");
            entity.Property(e => e.КодРесурс).HasColumnName("Код_ресурс");
            entity.Property(e => e.КодСотрудник).HasColumnName("Код_сотрудник");
            entity.Property(e => e.КодСтатус).HasColumnName("Код_статус");
            entity.Property(e => e.КодСтранаПроизводства).HasColumnName("Код_страна_производства");
            entity.Property(e => e.КодТипАппарата).HasColumnName("Код_тип_аппарата");
            entity.Property(e => e.Местоположение).HasMaxLength(255);
            entity.Property(e => e.Модель).HasMaxLength(255);
            entity.Property(e => e.СерийныйНомер).HasColumnName("Серийный_номер");

            entity.HasOne(d => d.КодИзготовительNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодИзготовитель)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Вендингов__Код_О__6FE99F9F");

            entity.HasOne(d => d.КодКалендарьNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодКалендарь)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Вендингов__Код_к__70DDC3D8");

            entity.HasOne(d => d.КодОбслуживаниеNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодОбслуживание)
                .HasConstraintName("FK__Вендингов__Код_О__787EE5A0");

            entity.HasOne(d => d.КодПользовательNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодПользователь)
                .HasConstraintName("FK__Вендингов__Код_п__76969D2E");

            entity.HasOne(d => d.КодПродажаNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодПродажа)
                .HasConstraintName("FK__Вендингов__Код_П__778AC167");

            entity.HasOne(d => d.КодРесурсNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодРесурс)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Вендингов__Код_р__71D1E811");

            entity.HasOne(d => d.КодСотрудникNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодСотрудник)
                .HasConstraintName("FK__Вендингов__Код_с__75A278F5");

            entity.HasOne(d => d.КодСтатусNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодСтатус)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Вендингов__Код_с__72C60C4A");

            entity.HasOne(d => d.КодСтранаПроизводстваNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодСтранаПроизводства)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Вендингов__Код_с__74AE54BC");

            entity.HasOne(d => d.КодТипАппаратаNavigation).WithMany(p => p.ВендинговыйАппаратs)
                .HasForeignKey(d => d.КодТипАппарата)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Вендингов__Код_т__73BA3083");
        });

        modelBuilder.Entity<ВремяОбслуживания>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Время_об__AE76132E5ABF683F");

            entity.ToTable("Время_обслуживания");
        });

        modelBuilder.Entity<ГрафикРабот>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__График_р__AE76132E9B235914");

            entity.ToTable("График_работ");

            entity.Property(e => e.КодСмена).HasColumnName("Код_смена");
            entity.Property(e => e.КодСотрудник).HasColumnName("Код_сотрудник");

            entity.HasOne(d => d.КодСменаNavigation).WithMany(p => p.ГрафикРаботs)
                .HasForeignKey(d => d.КодСмена)
                .HasConstraintName("FK__График_ра__Код_с__04E4BC85");

            entity.HasOne(d => d.КодСотрудникNavigation).WithMany(p => p.ГрафикРаботs)
                .HasForeignKey(d => d.КодСотрудник)
                .HasConstraintName("FK__График_ра__Код_с__03F0984C");
        });

        modelBuilder.Entity<Заявка>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Заявка__AE76132E8B6A7CB1");

            entity.ToTable("Заявка");

            entity.Property(e => e.КодВендинговыйАппарат).HasColumnName("Код_вендинговый_аппарат");
            entity.Property(e => e.КодОбслуживание).HasColumnName("Код_обслуживание");
            entity.Property(e => e.КодПриоритет).HasColumnName("Код_приоритет");
            entity.Property(e => e.Описание).HasMaxLength(50);

            entity.HasOne(d => d.КодВендинговыйАппаратNavigation).WithMany(p => p.Заявкаs)
                .HasForeignKey(d => d.КодВендинговыйАппарат)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Заявка__Код_венд__7F2BE32F");

            entity.HasOne(d => d.КодОбслуживаниеNavigation).WithMany(p => p.Заявкаs)
                .HasForeignKey(d => d.КодОбслуживание)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Заявка__Код_обсл__7E37BEF6");

            entity.HasOne(d => d.КодПриоритетNavigation).WithMany(p => p.Заявкаs)
                .HasForeignKey(d => d.КодПриоритет)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Заявка__Описание__7D439ABD");
        });

        modelBuilder.Entity<Изготовитель>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Изготови__AE76132ED99D8785");

            entity.ToTable("Изготовитель");

            entity.Property(e => e.Название).HasMaxLength(50);
        });

        modelBuilder.Entity<Календарь>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Календар__AE76132E254B785D");

            entity.ToTable("Календарь");

            entity.Property(e => e.ДатаИнвентаризации).HasColumnName("Дата_инвентаризации");
            entity.Property(e => e.ДатаПоследнейПроверки).HasColumnName("Дата_последней_проверки");
        });

        modelBuilder.Entity<МежпроверочныйИнтервал>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Межпрове__AE76132EF5493D08");

            entity.ToTable("Межпроверочный_интервал");

            entity.Property(e => e.КоличествоМесяцев).HasColumnName("Количество_месяцев");
        });

        modelBuilder.Entity<Обслуживание>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Обслужив__AE76132E0014393E");

            entity.ToTable("Обслуживание");

            entity.Property(e => e.ДатаОбслуживания).HasColumnName("Дата_обслуживания");
            entity.Property(e => e.КодВремяОбслуживания).HasColumnName("Код_время_обслуживания");
            entity.Property(e => e.КодМежпроверочногоИнтервала).HasColumnName("Код_межпроверочного_интервала");
            entity.Property(e => e.ОписаниеРаботы).HasColumnName("Описание_работы");

            entity.HasOne(d => d.КодВремяОбслуживанияNavigation).WithMany(p => p.Обслуживаниеs)
                .HasForeignKey(d => d.КодВремяОбслуживания)
                .HasConstraintName("FK__Обслужива__Код_в__693CA210");

            entity.HasOne(d => d.КодМежпроверочногоИнтервалаNavigation).WithMany(p => p.Обслуживаниеs)
                .HasForeignKey(d => d.КодМежпроверочногоИнтервала)
                .HasConstraintName("FK__Обслужива__Описа__68487DD7");
        });

        modelBuilder.Entity<Пользователь>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Пользова__AE76132E5248F3DA");

            entity.ToTable("Пользователь");

            entity.Property(e => e.КодРоль).HasColumnName("Код_роль");
            entity.Property(e => e.Пароль).HasMaxLength(500);
            entity.Property(e => e.ЭлектроннаяПочта)
                .HasMaxLength(50)
                .HasColumnName("Электронная_почта");

            entity.HasOne(d => d.КодРольNavigation).WithMany(p => p.Пользовательs)
                .HasForeignKey(d => d.КодРоль)
                .HasConstraintName("FK__Пользоват__Код_р__4E88ABD4");
        });

        modelBuilder.Entity<Приоритет>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Приорите__AE76132EB1A2386C");

            entity.ToTable("Приоритет");

            entity.Property(e => e.Название).HasMaxLength(50);
        });

        modelBuilder.Entity<Продажа>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Продажа__AE76132E6EE933BF");

            entity.ToTable("Продажа");

            entity.Property(e => e.ДатаВремяПродажи)
                .HasPrecision(0)
                .HasColumnName("Дата_время_продажи");
            entity.Property(e => e.КодТипОплаты).HasColumnName("Код_тип_оплаты");
            entity.Property(e => e.КодТовар).HasColumnName("Код_товар");
            entity.Property(e => e.СуммаПродажи).HasColumnName("Сумма_продажи");

            entity.HasOne(d => d.КодТипОплатыNavigation).WithMany(p => p.Продажаs)
                .HasForeignKey(d => d.КодТипОплаты)
                .HasConstraintName("FK__Продажа__Код_тип__656C112C");

            entity.HasOne(d => d.КодТоварNavigation).WithMany(p => p.Продажаs)
                .HasForeignKey(d => d.КодТовар)
                .HasConstraintName("FK__Продажа__Код_тип__6477ECF3");
        });

        modelBuilder.Entity<Ресурс>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Ресурс__AE76132E6A9D4C25");

            entity.ToTable("Ресурс");
        });

        modelBuilder.Entity<Роль>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Роль__AE76132E7ADC0F5D");

            entity.ToTable("Роль");

            entity.Property(e => e.Название).HasMaxLength(50);
        });

        modelBuilder.Entity<Смена>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Смена__AE76132E7AC2FC60");

            entity.ToTable("Смена");

            entity.Property(e => e.КодЗаявка).HasColumnName("Код_заявка");
        });

        modelBuilder.Entity<Сотрудник>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Сотрудни__AE76132E5070A123");

            entity.ToTable("Сотрудник");

            entity.Property(e => e.Имя).HasMaxLength(50);
            entity.Property(e => e.Отчество).HasMaxLength(50);
            entity.Property(e => e.Фамилия).HasMaxLength(50);
        });

        modelBuilder.Entity<Статус>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Статус__AE76132EBC2BD580");

            entity.ToTable("Статус");

            entity.Property(e => e.Название).HasMaxLength(50);
        });

        modelBuilder.Entity<СтранаПроизводства>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Страна_п__AE76132E887B8377");

            entity.ToTable("Страна_производства");

            entity.Property(e => e.Название).HasMaxLength(50);
        });

        modelBuilder.Entity<ТипАппарата>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Тип_аппа__AE76132E744B2B37");

            entity.ToTable("Тип_аппарата");

            entity.Property(e => e.Название).HasMaxLength(50);
        });

        modelBuilder.Entity<ТипОплаты>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Тип_опла__AE76132ECF5C58B1");

            entity.ToTable("Тип_оплаты");

            entity.Property(e => e.Название).HasMaxLength(50);
        });

        modelBuilder.Entity<Товар>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("PK__Товар__AE76132E6E8F0E31");

            entity.ToTable("Товар");

            entity.Property(e => e.МинимальноеКоличество).HasColumnName("Минимальное_количество");
            entity.Property(e => e.Название).HasMaxLength(50);
            entity.Property(e => e.СредниеПродажи).HasColumnName("Средние_продажи");
        });
        modelBuilder.HasSequence("SeqVendingID").StartsAt(170001L);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
