USE ClinicDB
GO

-- Patient Queries:

SELECT FirstName, LastName , Email, PhoneNumber, Address, Gender, BirthDate
FROM Patients
WHERE PatientID = {PatientID}

UPDATE Patients
SET Email = {new email}
WHERE PatientID = {PatientID}

UPDATE Patients
SET PhoneNumber = {new number}
WHERE PatientID = {PatientID}

UPDATE Patients
SET Address = {new address}
WHERE PatientID = {PatientID}

UPDATE Patients
SET Username = {new username}
WHERE PatientID = {PatientID}

UPDATE Patients
SET Passwordhash = {new password}
WHERE PatientID = {PatientID}

SELECT ADate, AppointmentID
FROM Appointments
WHERE PID = {PatientID}

SELECT PatientID,  FirstName, ADate, ATime, AStatus
FROM Appointments INNER JOIN Patients ON PID = PatientID
WHERE AppointmentID = {Selected AppointmentID} 

SELECT Fname, Lname
FROM Doctors 
WHERE DoctorID = (SELECT DID 
				  FROM Appointments 
				  WHERE AppointmentID = {Selected AppointmentID} )

SELECT EName 
FROM Equipment
WHERE EquipmentID = (SELECT EID
					 FROM Appointment_Equipment
					 WHERE AID = {Selected AppointmentID} )

SELECT PrescriptionID, DateIssued
FROM Prescriptions 
WHERE PatientID = {PatientID}

SELECT Pa.PatientID, FirstName, LastName, MedicationName, Dosage, Instructions, DateIssued
FROM Prescriptions AS P INNER JOIN Patients AS Pa ON P.PatientID = Pa.PatientID 
WHERE PrescriptionID = {Selected PrescriptionID}

SELECT Fname, Lname
FROM Doctors 
WHERE DoctorID = (SELECT DoctorID 
				  FROM Prescriptions
				  WHERE PrescriptionID = {Selected PrescriptionID} )

SELECT Pa.PatientID, Diagnosis, DateCreated, NumberOfAppointments, NumberOfPrescriptions, Gender, BirthDate
FROM MedicalRecords AS MR INNER JOIN Patients AS Pa ON MR.PatientID = Pa.PatientID 
WHERE MR.PatientID = {PatientID}

SELECT BillID 
FROM Bills
WHERE PID = {PatientID}

SELECT FirstName, LastName, PaymentDate, PaymentAmount, PaymentMethod, AID
FROM Bills AS BL INNER JOIN Patients AS Pa ON BL.PID = Pa.PatientID
WHERE BillID = {Selected BillID}


---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

-- Doctors Queries:

USE ClinicDB
GO

SELECT Fname, LName, Speciality, Email, Phone
FROM Doctors
WHERE DoctorID = {DoctorID}

UPDATE Doctors
SET Phone = {new number}
WHERE DoctorID = {DoctorID}

UPDATE Doctors
SET Email = {new email}
WHERE DoctorID = {DoctorID}

UPDATE Doctors
SET Username = {new username}
WHERE DoctorID = {DoctorID}

UPDATE Doctors
SET Passwordhash = {new password}
WHERE DoctorID = {DoctorID}

SELECT RecordID, FirstName
FROM MedicalRecords AS M INNER JOIN Patients AS P ON M.PatientID = P.PatientID

SELECT FirstName,  Diagnosis, P.PatientID, DateCreated, NumberOfPrescriptions, NumberOfAppointments, Gender, BirthDate
FROM MedicalRecords AS M INNER JOIN Patients AS P ON M.PatientID = P.PatientID
WHERE RecordID = {SelectedRecordID} 

SELECT ADate, AppointmentID
FROM Appointments
WHERE RID = {Selected RecordID} AND DID = {DoctorID}

UPDATE MedicalRecords
SET Diagnosis = {new diagnosis}
WHERE RecordID = {record id}

SELECT PatientID,  FirstName, ADate, ATime, AStatus
FROM Appointments INNER JOIN Patients ON PID = PatientID
WHERE AppointmentID = {Selected AppointmentID} 

SELECT Fname, Lname
FROM Doctors 
WHERE DoctorID = (SELECT DID 
				  FROM Appointments 
				  WHERE AppointmentID = {Selected AppointmentID} )

SELECT EName 
FROM Equipment
WHERE EquipmentID = (SELECT EID
					 FROM Appointment_Equipment
					 WHERE AID = {Selected AppointmentID} )

SELECT RID
FROM Appointments
WHERE AppointmentID = {Selected AppointmentID}

SELECT FirstName, MedicationName, Dosage, Instructions, DateIssued
FROM Prescriptions AS P INNER JOIN Patients AS Pa ON P.PatientID = Pa.PatientID 
WHERE Pa.PatientID = {Selected PatientID} AND DoctorID = {currentDoctor ID}

SELECT PrescriptionID, DateIssued
FROM Prescriptions 
WHERE DoctorID = {currentDoctor ID}

INSERT INTO Prescriptions values({MedicationName}, {Dosage}, {Instructions}, {DateIssued}, {PatiendID}, {RecordID}, {currentDoctorID})

SELECT Pa.PatientID, FirstName, LastName, MedicationName, Dosage, Instructions, DateIssued
FROM Prescriptions AS P INNER JOIN Patients AS Pa ON P.PatientID = Pa.PatientID 
WHERE PrescriptionID = {Selected PrescriptionID}

SELECT Fname, Lname
FROM Doctors 
WHERE DoctorID = (SELECT DoctorID 
				  FROM Prescriptions
				  WHERE PrescriptionID = {Selected PrescriptionID} )

SELECT RecordID
FROM Prescriptions
WHERE PrescriptionID = {Selected PrescriptionID}

SELECT AppointmentID, ADate
FROM Appointments 
WHERE DID = {CurrentDoctor ID}

SELECT EquipmentID, Purpose, Estatus
FROM Equipment
WHERE EquipmentID = (SELECT EID
					 FROM Doctor_Equipment
					 WHERE DID = {currentDoctor ID})

UPDATE Equipment
SET Estatus = {newStatus}
WHERE EquipmentID = {EqID}

SELECT ReportID
FROM Reports

SELECT ReportID, StID, RType, DateCreated, Purpose, Description
FROM Reports
WHERE ReportID = {Selected ReportID}

SELECT RecordID, FirstName
FROM MedicalRecords AS M INNER JOIN Patients AS P ON M.PatientID = P.PatientID
WHERE RecordID = (SELECT RecordID
				  FROM RecordUsedReport
				  WHERE ReportID = {Selected ReportID})

SELECT AttendanceTime, DepartureTime, NumShifts
FROM DoctorSchedules
WHERE DoctorID = {currentDoctor ID}

INSERT INTO MedicalRecords values({PatientID},{DateCreated}, {Diagnosis} )

--------------------------------------------------------------------------------------------------------------------------------------------------------------------------

-- Staff (including Admin) Queries:

USE ClinicDB
GO

SELECT PatientId
FROM Patients
WHERE Email = {Email} AND Passwordhash = {Password}

SELECT DoctorId
FROM Doctors
WHERE Email = {Email} AND Passwordhash = {Password}

SELECT StaffId, IsAdmin 
FROM ClinicStaff
WHERE Email = {Email} AND Passwordhash = {Password}

INSERT INTO Patients (FirstName, LastName, DateOfBirth, Gender, Email, PhoneNumber, Address, Passwordhash)
VALUES ({FirstName}, {LastName}, {DateOfBirth}, {Gender}, {Email}, {PhoneNumber}, {Address}, {Password})

Update ClinicStaff
Set Phone = {new number}
where StaffID = {StaffID}

Update ClinicStaff
Set Email = {new email}
where StaffID = {StaffID}

UPDATE ClinicStaff
SET Username = {new username}
WHERE StaffID = {StaffID}

UPDATE ClinicStaff
SET Passwordhash = {new password}
WHERE StaffID = {StaffID}

Select  AttendanceTime, DepartureTime, NumShifts 
From StaffSchedules 
Where StaffID = {StaffID}

SELECT SUM(PaymentAmount) AS TotalRevenue
FROM Bills

SELECT COUNT(*) AS TotalPatients
FROM Patients

SELECT D.FName, D.LName, COUNT(A.AppointmentID) AS TotalAppointments
FROM Doctors AS D LEFT JOIN Appointments AS A ON D.DoctorID = A.DID
GROUP BY D.DoctorID, D.FName, D.LName;

INSERT INTO Doctors (FName, LName, Speciality, HiringDate, Email, Phone, Passwordhash)
VALUES ({FirstName}, {LastName}, {Speciality}, {HiringDate}, {Email}, {PhoneNumber}, {Password})

INSERT INTO ClinicStaff (FName, LName, HiringDate, Email, Number, Passwordhash, IsAdmin)
VALUES ({FirstName}, {LastName}, {HiringDate}, {Email}, {PhoneNumber}, {Password}, {IsAdmin})

UPDATE DoctorSchedules
SET AttendanceTime = {AttendanceTime},
    DepartureTime = {DepartureTime},
    NumberOfShifts = {NumberOfShifts}
WHERE DoctorId = {DoctorId}

UPDATE StaffSchedules
SET AttendanceTime = {AttendanceTime},
    DepartureTime = {DepartureTime},
    NumberOfShifts = {NumberOfShifts}
WHERE StaffId = {StaffId}

SELECT ADate, AppointmentID
FROM Appointments

INSERT INTO Appointments values({PatientID}, {DoctorID}, (SELECT RecordID FROM MedicalRecords WHERE PatientID = PatientID}), {AptDate}, {AptTime} )
INSERT INTO Appointment_Equipment values({equipID}, {RecordID})

SELECT PatientID,  FirstName, ADate, ATime, AStatus
FROM Appointments INNER JOIN Patients ON PID = PatientID
WHERE AppointmentID = {Selected AppointmentID} 

SELECT Fname, Lname
FROM Doctors 
WHERE DoctorID = (SELECT DID 
				  FROM Appointments 
				  WHERE AppointmentID = {Selected AppointmentID} )

SELECT EName 
FROM Equipment
WHERE EquipmentID = (SELECT EID
					 FROM Appointment_Equipment
					 WHERE AID = {Selected AppointmentID} )

SELECT RID
FROM Appointments
WHERE AppointmentID = {Selected AppointmentID}

SELECT RecordID, FirstName
FROM MedicalRecords AS M INNER JOIN Patients AS P ON M.PatientID = P.PatientID

SELECT FirstName,  Diagnosis, P.PatientID, DateCreated, NumberOfPrescriptions, NumberOfAppointments, Gender, BirthDate
FROM MedicalRecords AS M INNER JOIN Patients AS P ON M.PatientID = P.PatientID
WHERE RecordID = {SelectedRecordID} 

SELECT ADate, AppointmentID
FROM Appointments
WHERE RID = {Selected RecordID} 

SELECT BillID 
FROM Bills

SELECT FirstName, LastName, PaymentDate, PaymentAmount, PaymentMethod, AID
FROM Bills AS BL INNER JOIN Patients AS Pa ON BL.PID = Pa.PatientID
WHERE BillID = {Selected BillID}

SELECT ReportID
FROM Reports

INSERT INTO Reports values ( {currentstaffID}, {RType}, {DateCreated}, {purpose}, {description})
INSERT INTO RecordUsedReport values({reportID},{RecordID})

SELECT ReportID, StID, RType, DateCreated, Purpose, Description
FROM Reports
WHERE ReportID = {Selected ReportID}

SELECT RecordID, FirstName
FROM MedicalRecords AS M INNER JOIN Patients AS P ON M.PatientID = P.PatientID
WHERE RecordID = (SELECT RecordID
				  FROM RecordUsedReport
				  WHERE ReportID = {Selected ReportID})


