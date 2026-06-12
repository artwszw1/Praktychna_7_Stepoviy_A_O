using System;
using System.Text.RegularExpressions;

namespace Praktuchna_7_Stepoviy.Models;

/// <summary>
/// Базовий клас для представлення особи.
/// </summary>
public abstract class Person
{
    private string _fullName = string.Empty;
    private DateTime _dateOfBirth;
    private string _personalEmail = string.Empty;

    public string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("ПІБ не може бути порожнім.");

            var words = value.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length < 3)
                throw new ArgumentException("ПІБ має містити щонайменше 3 слова (прізвище, ім'я, по батькові).");
            if (value.Trim().Length < 5)
                throw new ArgumentException("ПІБ має містити мінімум 5 символів.");

            _fullName = value.Trim();
        }
    }

    public DateTime DateOfBirth
    {
        get => _dateOfBirth;
        set
        {
            if (value >= DateTime.Today)
                throw new ArgumentException("Дата народження повинна бути в минулому.");
            if (value < new DateTime(1900, 1, 1))
                throw new ArgumentException("Некоректна дата народження.");
            _dateOfBirth = value;
        }
    }

    public string PersonalEmail
    {
        get => _personalEmail;
        set
        {
            if (!string.IsNullOrEmpty(value) &&
                !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Некоректний формат email.");
            _personalEmail = value ?? string.Empty;
        }
    }

    public string Notes { get; set; } = string.Empty;

    public int Age
    {
        get
        {
            var today = DateTime.Today;
            int age = today.Year - _dateOfBirth.Year;
            if (_dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }
    }

    protected Person() { }

    protected Person(string fullName, DateTime dateOfBirth, string personalEmail)
    {
        FullName = fullName;
        DateOfBirth = dateOfBirth;
        PersonalEmail = personalEmail;
    }

    /// <summary>
    /// Повертає базову інформацію про особу.
    /// </summary>
    public virtual string GetInfo()
    {
        return $"ПІБ: {FullName}, Дата народження: {DateOfBirth:dd.MM.yyyy} (Вік: {Age} р.), Email: {PersonalEmail}";
    }
}
