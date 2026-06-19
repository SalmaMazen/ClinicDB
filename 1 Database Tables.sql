CREATE DATABASE ClinicDB
GO
USE ClinicDB;
GO

CREATE TABLE Patients (
    PatientID INT PRIMARY KEY IDENTITY(1,1),
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    BirthDate DATE NOT NULL,
    Gender CHAR(1) NOT NULL,
    Email VARCHAR(254),
    Username VARCHAR(15),
    Passwordhash VARCHAR(255),
    PhoneNumber VARCHAR(11) NOT NULL,
    Address VARCHAR(100) NOT NULL );

CREATE TABLE Doctors(
    DoctorID INT PRIMARY KEY IDENTITY(1,1),
    FName varchar(50) NOT NULL,
    LName varchar(50) NOT NULL,
    Speciality varchar(100),
    HiringDate date NOT NULL,
    Email varchar(254),
    Username VARCHAR(15),
    Passwordhash VARCHAR(255), 
    Phone varchar(11) NOT NULL );


CREATE TABLE ClinicStaff(
    StaffID INT PRIMARY KEY IDENTITY(1,1),
    FName varchar(50) NOT NULL,
    LName varchar(50) NOT NULL,
    HiringDate date NOT NULL,
    Email varchar(254),
    Username VARCHAR(15),
    Passwordhash VARCHAR(255),
    IsAdmin BIT NOT NULL,
    Phone varchar(11) NOT NULL );

CREATE TABLE Equipment(
    EquipmentID INT PRIMARY KEY IDENTITY(1,1),
    EName varchar(50) NOT NULL,
    Purpose varchar(200) NOT NULL,
    Estatus varchar(20) NOT NULL );

CREATE TABLE MedicalRecords (
    RecordID INT PRIMARY KEY IDENTITY(1,1),
    PatientID INT NOT NULL,
    FOREIGN KEY (PatientID) REFERENCES Patients(PatientID),
    DateCreated DATE NOT NULL,
    Diagnosis VARCHAR(MAX),
    NumberOfPrescriptions int,
    NumberOfAppointments int );





CREATE TABLE Appointments(
    AppointmentID INT PRIMARY KEY IDENTITY(1,1),
    PID INT NOT NULL,
    FOREIGN KEY(PID) REFERENCES Patients(PatientID),
    DID  INT NOT NULL,
    FOREIGN KEY(DID) REFERENCES Doctors(DoctorID),
    RID INT NOT NULL,
    FOREIGN KEY(RID) REFERENCES MedicalRecords(RecordID),
    ADate date NOT NULL,
    ATime time,
    AStatus varchar(20));
    
CREATE TABLE Bills(
    BillID INT PRIMARY KEY IDENTITY(1,1),
    PaymentMethod varchar(50) NOT NULL,
    PaymentDate date,
    PaymentAmount int NOT NULL,
    PID INT NOT NULL,
    FOREIGN KEY(PID) REFERENCES Patients(PatientID),
    StID INT NOT NULL,
    FOREIGN KEY(StID) REFERENCES ClinicStaff(StaffID),
    AID INT NOT NULL,
    FOREIGN KEY(AID) REFERENCES Appointments(AppointmentID));







CREATE TABLE Prescriptions (
    PrescriptionID INT PRIMARY KEY,
    MedicationName VARCHAR(100) NOT NULL,
    Dosage VARCHAR(100) NOT NULL,
    Instructions VARCHAR(200) NOT NULL,
    DateIssued DATE NOT NULL,
    PatientID INT NOT NULL, 
    FOREIGN KEY (PatientID) REFERENCES Patients(PatientID),
    RecordID INT NOT NULL,
    FOREIGN KEY (RecordID) REFERENCES MedicalRecords(RecordID),
    DoctorID INT NOT NULL,
    FOREIGN KEY (DoctorID) REFERENCES Doctors(DoctorID));

CREATE TABLE Reports(
    ReportID INT PRIMARY KEY IDENTITY(1,1),
    StID INT NOT NULL,
    FOREIGN KEY(StID) REFERENCES ClinicStaff(StaffID),
    RType varchar(50) NOT NULL,
    DateCreated date NOT NULL,
    Purpose varchar(250),
    Description varchar(250));

CREATE TABLE Doctor_Equipment(
    DID INT NOT NULL,
    FOREIGN KEY(DID) REFERENCES Doctors(DoctorID),
    EID INT NOT NULL,
    FOREIGN KEY(EID) REFERENCES Equipment(EquipmentID),
    PRIMARY KEY(DID, EID));


CREATE TABLE Appointment_Equipment(
    EID INT NOT NULL,
    FOREIGN KEY(EID) REFERENCES Equipment(EquipmentID),
    AID INT NOT NULL,
    FOREIGN KEY(AID) REFERENCES Appointments(AppointmentID),
    PRIMARY KEY(EID, AID));

CREATE TABLE RecordUsedReport (
    ReportID INT REFERENCES Reports(ReportID),
    RecordID INT REFERENCES MedicalRecords(RecordID),
    PRIMARY KEY (ReportID, RecordID));

CREATE TABLE DoctorSchedules(
    DoctorID  INT PRIMARY KEY IDENTITY(1,1),
    FOREIGN KEY(DoctorID) REFERENCES Doctors(DoctorID),
    AttendanceTime time,
    DepartureTime time,
    NumShifts VARCHAR(60));

CREATE TABLE StaffSchedules(
    StaffID INT PRIMARY KEY IDENTITY(1,1),
    FOREIGN KEY(StaffID) REFERENCES ClinicStaff(StaffID),
    AttendanceTime time,
    DepartureTime time,
    NumShifts VARCHAR(60));
