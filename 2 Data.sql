USE ClinicDB;
GO

-- =============================================
-- 1. INSERT PATIENTS (40 Rows)
-- =============================================
INSERT INTO Patients (FirstName, LastName, BirthDate, Gender, Email, Username, Passwordhash, PhoneNumber, Address) VALUES
('Ahmed', 'Ali', '1990-05-12', 'M', 'ahmed@mail.com', 'p1', 'password', '01012345678', 'Cairo'),
('Sara', 'Mohamed', '1985-03-22', 'F', 'sara@mail.com', 'p2', 'password', '01098765432', 'Giza'),
('Mohamed', 'Salah', '1992-06-15', 'M', 'mo@mail.com', 'p3', 'password', '01234567890', 'Alexandria'),
('Mona', 'Zaki', '1988-11-20', 'F', 'mona@mail.com', 'p4', 'password', '01112223334', 'Cairo'),
('Ali', 'Baba', '1975-01-30', 'M', 'ali@mail.com', 'p5', 'password', '01555555555', 'Luxor'),
('Hend', 'Sabry', '1995-02-14', 'F', 'hend@mail.com', 'p6', 'password', '01000000001', 'Aswan'),
('Khaled', 'Sawy', '2000-07-07', 'M', 'khaled@mail.com', 'p7', 'password', '01000000002', 'Giza'),
('Nelly', 'Karim', '1980-09-09', 'F', 'nelly@mail.com', 'p8', 'password', '01000000003', 'Cairo'),
('Amr', 'Diab', '1960-10-11', 'M', 'amr@mail.com', 'p9', 'password', '01000000004', 'Port Said'),
('Sherine', 'Abdel', '1982-12-12', 'F', 'sherine@mail.com', 'p10', 'password', '01000000005', 'Cairo'),
('Tamer', 'Hosny', '1979-08-16', 'M', 'tamer@mail.com', 'p11', 'password', '01000000006', 'Alexandria'),
('Angham', 'Mohamed', '1972-01-19', 'F', 'angham@mail.com', 'p12', 'password', '01000000007', 'Cairo'),
('Hany', 'Shaker', '1955-12-21', 'M', 'hany@mail.com', 'p13', 'password', '01000000008', 'Giza'),
('Nancy', 'Ajram', '1983-05-16', 'F', 'nancy@mail.com', 'p14', 'password', '01000000009', 'Beirut St'),
('Kazem', 'Saher', '1957-09-12', 'M', 'kazem@mail.com', 'p15', 'password', '01000000010', 'Cairo'),
('Elissa', 'Khoury', '1972-10-27', 'F', 'elissa@mail.com', 'p16', 'password', '01000000011', 'Giza'),
('Ragheb', 'Alama', '1962-06-07', 'M', 'ragheb@mail.com', 'p17', 'password', '01000000012', 'Cairo'),
('Najwa', 'Karam', '1966-02-26', 'F', 'najwa@mail.com', 'p18', 'password', '01000000013', 'Alex'),
('George', 'Wassouf', '1961-12-23', 'M', 'george@mail.com', 'p19', 'password', '01000000014', 'Cairo'),
('Assala', 'Nasri', '1969-05-15', 'F', 'assala@mail.com', 'p20', 'password', '01000000015', 'Nasr City'),
('Fares', 'Karam', '1973-01-01', 'M', 'fares@mail.com', 'p21', 'password', '01000000016', 'Cairo'),
('Myriam', 'Fares', '1983-05-03', 'F', 'myriam@mail.com', 'p22', 'password', '01000000017', 'New Cairo'),
('Wael', 'Kfoury', '1974-09-15', 'M', 'wael@mail.com', 'p23', 'password', '01000000018', 'Zamalek'),
('Carole', 'Samaha', '1972-07-25', 'F', 'carole@mail.com', 'p24', 'password', '01000000019', 'Maadi'),
('Saber', 'Rebai', '1967-03-13', 'M', 'saber@mail.com', 'p25', 'password', '01000000020', 'Cairo'),
('Latifa', 'Arfaoui', '1961-02-14', 'F', 'latifa@mail.com', 'p26', 'password', '01000000021', 'Giza'),
('Hakim', 'Lion', '1962-10-06', 'M', 'hakim@mail.com', 'p27', 'password', '01000000022', 'Helwan'),
('Ruby', 'Hussein', '1981-10-08', 'F', 'ruby@mail.com', 'p28', 'password', '01000000023', 'Cairo'),
('Hamaki', 'Mohamed', '1975-11-04', 'M', 'hamaki@mail.com', 'p29', 'password', '01000000024', 'Nasr City'),
('Donia', 'Ghanem', '1985-01-01', 'F', 'donia@mail.com', 'p30', 'password', '01000000025', 'Cairo'),
('Emy', 'Ghanem', '1987-03-31', 'F', 'emy@mail.com', 'p31', 'password', '01000000026', 'Giza'),
('Hassan', 'Raddad', '1984-01-02', 'M', 'hassan@mail.com', 'p32', 'password', '01000000027', 'Cairo'),
('Yasmine', 'Aziz', '1980-01-16', 'F', 'yasmine@mail.com', 'p33', 'password', '01000000028', 'Maadi'),
('Ahmed', 'Helmy', '1969-11-18', 'M', 'helmy@mail.com', 'p34', 'password', '01000000029', 'Cairo'),
('Maged', 'Kidwany', '1967-12-10', 'M', 'maged@mail.com', 'p35', 'password', '01000000030', 'Shoubra'),
('Karim', 'Mahmoud', '1985-06-15', 'M', 'karim@mail.com', 'p36', 'password', '01000000031', 'Cairo'),
('Menna', 'Shalaby', '1982-07-24', 'F', 'menna@mail.com', 'p37', 'password', '01000000032', 'Mohandessin'),
('Ghada', 'Adel', '1974-12-25', 'F', 'ghada@mail.com', 'p38', 'password', '01000000033', 'Cairo'),
('Amir', 'Karara', '1977-10-10', 'M', 'amir@mail.com', 'p39', 'password', '01000000034', 'Tagamoa'),
('Nelly', 'Fouad', '1970-05-05', 'F', 'nellyf@mail.com', 'p40', 'password', '01000000035', 'Cairo');

-- =============================================
-- 2. INSERT DOCTORS (10 Rows)
-- =============================================
INSERT INTO Doctors (FName, LName, Speciality, HiringDate, Email, Username, Passwordhash, Phone) VALUES
('Hassan', 'El-Sayed', 'Cardiology', '2015-03-12', 'hassan@clinic.com', 'doc1', 'password', '01111111111'),
('Mona', 'Farouk', 'Pediatrics', '2016-07-01', 'mona@clinic.com', 'doc2', 'password', '01122222222'),
('Ali', 'Ibrahim', 'Dermatology', '2018-01-20', 'ali@clinic.com', 'doc3', 'password', '01133333333'),
('Sarah', 'Nabil', 'Neurology', '2019-11-05', 'sarah@clinic.com', 'doc4', 'password', '01144444444'),
('Khaled', 'Amer', 'Orthopedics', '2020-02-14', 'khaled@clinic.com', 'doc5', 'password', '01155555555'),
('Dina', 'Samir', 'General Practice', '2021-05-30', 'dina@clinic.com', 'doc6', 'password', '01166666666'),
('Youssef', 'Gamal', 'Cardiology', '2017-09-18', 'youssef@clinic.com', 'doc7', 'password', '01177777777'),
('Rania', 'Helmy', 'Dentistry', '2022-01-10', 'rania@clinic.com', 'doc8', 'password', '01188888888'),
('Omar', 'Sherif', 'Psychiatry', '2019-06-25', 'omar@clinic.com', 'doc9', 'password', '01199999999'),
('Nour', 'Ezzat', 'Ophthalmology', '2020-12-12', 'nour@clinic.com', 'doc10', 'password', '01100000000');

-- =============================================
-- 3. INSERT CLINIC STAFF (10 Rows, 2 Admins)
-- =============================================
INSERT INTO ClinicStaff (FName, LName, HiringDate, Email, Username, Passwordhash, IsAdmin, Phone) VALUES
('Amal', 'Maher', '2015-01-01', 'admin1@clinic.com', 'staff1', 'password', 1, '01211111111'),
('Tarek', 'Zaki', '2016-05-15', 'admin2@clinic.com', 'staff2', 'password', 1, '01222222222'),
('Huda', 'Sultan', '2017-08-20', 'reception1@clinic.com', 'staff3', 'password', 0, '01233333333'),
('Karim', 'Abdelaziz', '2018-02-10', 'billing1@clinic.com', 'staff4', 'password', 0, '01244444444'),
('Salma', 'Hayek', '2019-11-22', 'reception2@clinic.com', 'staff5', 'password', 0, '01255555555'),
('Mostafa', 'Amar', '2020-03-30', 'nurse1@clinic.com', 'staff6', 'password', 0, '01266666666'),
('Noha', 'Saad', '2021-07-05', 'nurse2@clinic.com', 'staff7', 'password', 0, '01277777777'),
('Wael', 'Ghonim', '2022-09-12', 'it@clinic.com', 'staff8', 'password', 0, '01288888888'),
('Yasmin', 'Sabry', '2023-01-15', 'hr@clinic.com', 'staff9', 'password', 0, '01299999999'),
('Fady', 'Roshdy', '2023-04-01', 'janitor@clinic.com', 'staff10', 'password', 0, '01200000000');

-- =============================================
-- 4. INSERT EQUIPMENT (10 Rows)
-- =============================================
INSERT INTO Equipment (EName, Purpose, Estatus) VALUES
('MRI Scanner', 'Detailed Imaging', 'Available'),
('X-Ray Machine', 'Bone Imaging', 'Maintenance'),
('Ultrasound', 'Prenatal Scan', 'Available'),
('ECG Machine', 'Heart Monitoring', 'Available'),
('Defibrillator', 'Emergency Resuscitation', 'Available'),
('Dental Chair', 'Dentistry Operations', 'Available'),
('BP Monitor', 'Checkup', 'Available'),
('Ventilator', 'Life Support', 'In Use'),
('Surgical Light', 'Surgery Illumination', 'Available'),
('Wheelchair', 'Patient Transport', 'Available');

-- =============================================
-- 5. INSERT SCHEDULES
-- Format: "Number (Days)"
-- =============================================
-- Doctor Schedules (10 rows, auto-IDs 1-10 match DoctorID 1-10)
INSERT INTO DoctorSchedules (AttendanceTime, DepartureTime, NumShifts) VALUES
('09:00', '17:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('09:00', '17:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('10:00', '18:00', '4 (Mon, Wed, Fri, Sat)'),
('08:00', '16:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('12:00', '20:00', '3 (Tue, Thu, Sat)'),
('09:00', '17:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('10:00', '18:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('09:00', '15:00', '6 (Sat, Sun, Mon, Tue, Wed, Thu)'),
('11:00', '19:00', '4 (Mon, Tue, Wed, Thu)'),
('08:00', '16:00', '5 (Sun, Tue, Wed, Thu, Fri)');

-- Staff Schedules (10 rows, auto-IDs 1-10 match StaffID 1-10)
INSERT INTO StaffSchedules (AttendanceTime, DepartureTime, NumShifts) VALUES
('08:00', '16:00', '6 (Sat, Sun, Mon, Tue, Wed, Thu)'),
('08:00', '16:00', '6 (Sat, Sun, Mon, Tue, Wed, Thu)'),
('09:00', '17:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('09:00', '17:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('10:00', '18:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('07:00', '15:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('15:00', '23:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('09:00', '17:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('09:00', '17:00', '5 (Sun, Mon, Tue, Wed, Thu)'),
('08:00', '16:00', '5 (Sun, Mon, Tue, Wed, Thu)');

-- =============================================
-- 6. INSERT MEDICAL RECORDS (40 Rows, 1 per Patient)
-- =============================================
INSERT INTO MedicalRecords (PatientID, DateCreated, Diagnosis, NumberOfPrescriptions, NumberOfAppointments) VALUES
(1, '2023-01-10', 'Hypertension', 1, 1), (2, '2023-02-15', 'Type 2 Diabetes', 1, 1),
(3, '2023-03-20', 'Migraine', 1, 1), (4, '2023-04-05', 'Asthma', 1, 1),
(5, '2023-05-12', 'Arthritis', 1, 1), (6, '2023-06-18', 'Healthy', 0, 1),
(7, '2023-07-22', 'Flu', 1, 1), (8, '2023-08-30', 'Bronchitis', 1, 1),
(9, '2023-09-14', 'High Cholesterol', 1, 1), (10, '2023-10-01', 'Back Pain', 1, 1),
(11, '2023-11-11', 'Seasonal Allergy', 1, 1), (12, '2023-12-05', 'Anemia', 1, 1),
(13, '2024-01-09', 'Gastritis', 1, 1), (14, '2024-02-14', 'Routine Checkup', 0, 1),
(15, '2024-03-19', 'Insomnia', 1, 1), (16, '2024-04-22', 'Skin Rash', 1, 1),
(17, '2024-05-25', 'Vitamin D Deficiency', 1, 1), (18, '2024-06-28', 'Knee Injury', 1, 1),
(19, '2024-07-02', 'Sore Throat', 1, 1), (20, '2024-07-15', 'Fever', 1, 1),
(21, '2024-08-01', 'Hypertension', 1, 1), (22, '2024-08-10', 'Pregnancy', 1, 1),
(23, '2024-08-20', 'Acne', 1, 1), (24, '2024-09-01', 'Mild Depression', 1, 1),
(25, '2024-09-10', 'Fracture', 1, 1), (26, '2024-09-15', 'Eczema', 1, 1),
(27, '2024-09-20', 'Dental Cavity', 1, 1), (28, '2024-09-25', 'Sinusitis', 1, 1),
(29, '2024-10-01', 'Kidney Stones', 1, 1), (30, '2024-10-05', 'Fatigue', 1, 1),
(31, '2024-10-10', 'Eye Infection', 1, 1), (32, '2024-10-15', 'Healthy', 0, 1),
(33, '2024-10-20', 'Thyroid Disorder', 1, 1), (34, '2024-10-25', 'Obesity', 1, 1),
(35, '2024-11-01', 'Anxiety', 1, 1), (36, '2024-11-05', 'Chest Pain', 1, 1),
(37, '2024-11-10', 'Healthy', 0, 1), (38, '2024-11-15', 'Flu', 1, 1),
(39, '2024-11-20', 'Sports Injury', 1, 1), (40, '2024-11-25', 'Headache', 1, 1);

-- =============================================
-- 7. INSERT APPOINTMENTS (40 Rows)
-- Ensures every Patient (PID) and Doctor (DID) is used.
-- PID matches ID 1-40.
-- DID cycles 1-10.
-- RID matches ID 1-40 (since we made 1 record per patient).
-- =============================================
INSERT INTO Appointments (PID, DID, RID, ADate, ATime, AStatus) VALUES
(1, 1, 1, '2025-01-01', '09:00', 'Completed'), (2, 2, 2, '2025-01-01', '10:00', 'Completed'),
(3, 3, 3, '2025-01-01', '11:00', 'Completed'), (4, 4, 4, '2025-01-01', '12:00', 'Completed'),
(5, 5, 5, '2025-01-02', '09:00', 'Completed'), (6, 6, 6, '2025-01-02', '10:00', 'Completed'),
(7, 7, 7, '2025-01-02', '11:00', 'Completed'), (8, 8, 8, '2025-01-02', '12:00', 'Completed'),
(9, 9, 9, '2025-01-03', '09:00', 'Completed'), (10, 10, 10, '2025-01-03', '10:00', 'Completed'),
(11, 1, 11, '2025-01-03', '11:00', 'Completed'), (12, 2, 12, '2025-01-03', '12:00', 'Completed'),
(13, 3, 13, '2025-01-04', '09:00', 'Completed'), (14, 4, 14, '2025-01-04', '10:00', 'Completed'),
(15, 5, 15, '2025-01-04', '11:00', 'Completed'), (16, 6, 16, '2025-01-04', '12:00', 'Completed'),
(17, 7, 17, '2025-01-05', '09:00', 'Completed'), (18, 8, 18, '2025-01-05', '10:00', 'Completed'),
(19, 9, 19, '2025-01-05', '11:00', 'Completed'), (20, 10, 20, '2025-01-05', '12:00', 'Completed'),
(21, 1, 21, '2025-01-06', '09:00', 'Completed'), (22, 2, 22, '2025-01-06', '10:00', 'Completed'),
(23, 3, 23, '2025-01-06', '11:00', 'Completed'), (24, 4, 24, '2025-01-06', '12:00', 'Completed'),
(25, 5, 25, '2025-01-07', '09:00', 'Completed'), (26, 6, 26, '2025-01-07', '10:00', 'Completed'),
(27, 7, 27, '2025-01-07', '11:00', 'Completed'), (28, 8, 28, '2025-01-07', '12:00', 'Completed'),
(29, 9, 29, '2025-01-08', '09:00', 'Completed'), (30, 10, 30, '2025-01-08', '10:00', 'Completed'),
(31, 1, 31, '2025-01-08', '11:00', 'Completed'), (32, 2, 32, '2025-01-08', '12:00', 'Completed'),
(33, 3, 33, '2025-01-09', '09:00', 'Scheduled'), (34, 4, 34, '2025-01-09', '10:00', 'Scheduled'),
(35, 5, 35, '2025-01-09', '11:00', 'Scheduled'), (36, 6, 36, '2025-01-09', '12:00', 'Scheduled'),
(37, 7, 37, '2025-01-10', '09:00', 'Scheduled'), (38, 8, 38, '2025-01-10', '10:00', 'Scheduled'),
(39, 9, 39, '2025-01-10', '11:00', 'Scheduled'), (40, 10, 40, '2025-01-10', '12:00', 'Scheduled');

-- =============================================
-- 8. INSERT BILLS (40 Rows)
-- Ensures every Staff (StID 1-10) processes at least one bill.
-- =============================================
INSERT INTO Bills (PaymentMethod, PaymentDate, PaymentAmount, PID, StID, AID) VALUES
('Cash', '2025-01-01', 500, 1, 1, 1), ('Credit', '2025-01-01', 300, 2, 2, 2),
('Cash', '2025-01-01', 450, 3, 3, 3), ('Insurance', '2025-01-01', 200, 4, 4, 4),
('Cash', '2025-01-02', 600, 5, 5, 5), ('Credit', '2025-01-02', 150, 6, 6, 6),
('Insurance', '2025-01-02', 250, 7, 7, 7), ('Cash', '2025-01-02', 400, 8, 8, 8),
('Credit', '2025-01-03', 350, 9, 9, 9), ('Cash', '2025-01-03', 550, 10, 10, 10),
('Cash', '2025-01-03', 200, 11, 1, 11), ('Credit', '2025-01-03', 300, 12, 2, 12),
('Cash', '2025-01-04', 400, 13, 3, 13), ('Insurance', '2025-01-04', 100, 14, 4, 14),
('Cash', '2025-01-04', 600, 15, 5, 15), ('Credit', '2025-01-04', 250, 16, 6, 16),
('Insurance', '2025-01-05', 150, 17, 7, 17), ('Cash', '2025-01-05', 700, 18, 8, 18),
('Credit', '2025-01-05', 200, 19, 9, 19), ('Cash', '2025-01-05', 300, 20, 10, 20),
('Cash', '2025-01-06', 500, 21, 1, 21), ('Credit', '2025-01-06', 450, 22, 2, 22),
('Cash', '2025-01-06', 350, 23, 3, 23), ('Insurance', '2025-01-06', 600, 24, 4, 24),
('Cash', '2025-01-07', 800, 25, 5, 25), ('Credit', '2025-01-07', 300, 26, 6, 26),
('Insurance', '2025-01-07', 500, 27, 7, 27), ('Cash', '2025-01-07', 250, 28, 8, 28),
('Credit', '2025-01-08', 600, 29, 9, 29), ('Cash', '2025-01-08', 400, 30, 10, 30),
('Cash', '2025-01-08', 150, 31, 1, 31), ('Credit', '2025-01-08', 100, 32, 2, 32),
('Cash', '2025-01-09', 450, 33, 3, 33), ('Insurance', '2025-01-09', 550, 34, 4, 34),
('Cash', '2025-01-09', 600, 35, 5, 35), ('Credit', '2025-01-09', 700, 36, 6, 36),
('Insurance', '2025-01-10', 100, 37, 7, 37), ('Cash', '2025-01-10', 200, 38, 8, 38),
('Credit', '2025-01-10', 350, 39, 9, 39), ('Cash', '2025-01-10', 400, 40, 10, 40);

-- =============================================
-- 9. INSERT PRESCRIPTIONS (10 Rows)
-- Note: Manually setting PrescriptionID as it is NOT Identity
-- =============================================
INSERT INTO Prescriptions (PrescriptionID, MedicationName, Dosage, Instructions, DateIssued, PatientID, RecordID, DoctorID) VALUES
(1, 'Lisinopril', '10mg', 'Once daily', '2025-01-01', 1, 1, 1),
(2, 'Metformin', '500mg', 'Twice daily', '2025-01-01', 2, 2, 2),
(3, 'Sumatriptan', '50mg', 'As needed', '2025-01-01', 3, 3, 3),
(4, 'Albuterol', 'Inhaler', 'Every 4 hours', '2025-01-01', 4, 4, 4),
(5, 'Ibuprofen', '400mg', 'With food', '2025-01-02', 5, 5, 5),
(6, 'Tamiflu', '75mg', 'Twice daily', '2025-01-02', 7, 7, 7),
(7, 'Amoxicillin', '500mg', 'Three times daily', '2025-01-02', 8, 8, 8),
(8, 'Atorvastatin', '20mg', 'At night', '2025-01-03', 9, 9, 9),
(9, 'Naproxen', '250mg', 'Twice daily', '2025-01-03', 10, 10, 10),
(10, 'Loratadine', '10mg', 'Once daily', '2025-01-03', 11, 11, 1);

-- =============================================
-- 10. INSERT REPORTS (10 Rows)
-- =============================================
INSERT INTO Reports (StID, RType, DateCreated, Purpose, Description) VALUES
(1, 'Daily Summary', '2025-01-10', 'Admin', 'Summary of daily patients'),
(2, 'Revenue Report', '2025-01-11', 'Finance', 'Weekly revenue analysis'),
(3, 'Inventory Log', '2025-01-11', 'Logistics', 'Equipment status check'),
(4, 'Staff Attendance', '2025-01-12', 'HR', 'Monthly attendance sheet'),
(5, 'Patient Feedback', '2025-01-12', 'Quality', 'Survey results'),
(6, 'Maintenance Log', '2025-01-13', 'Logistics', 'X-ray machine repair notes'),
(7, 'Payroll', '2025-01-14', 'Finance', 'Doctor salaries for Dec'),
(8, 'Audit', '2025-01-14', 'Compliance', 'Yearly compliance check'),
(9, 'Shift Plan', '2025-01-15', 'HR', 'Next month shift distribution'),
(10, 'Incident Report', '2025-01-15', 'Safety', 'Minor injury in waiting room');

-- =============================================
-- 11. RECORD USED REPORT (50 Rows)
-- 10 Reports, each using 5 Records
-- =============================================
INSERT INTO RecordUsedReport (ReportID, RecordID) VALUES
(1, 1), (1, 2), (1, 3), (1, 4), (1, 5),
(2, 6), (2, 7), (2, 8), (2, 9), (2, 10),
(3, 11), (3, 12), (3, 13), (3, 14), (3, 15),
(4, 16), (4, 17), (4, 18), (4, 19), (4, 20),
(5, 21), (5, 22), (5, 23), (5, 24), (5, 25),
(6, 26), (6, 27), (6, 28), (6, 29), (6, 30),
(7, 31), (7, 32), (7, 33), (7, 34), (7, 35),
(8, 36), (8, 37), (8, 38), (8, 39), (8, 40),
(9, 1), (9, 2), (9, 3), (9, 4), (9, 5),    -- Reusing records for last reports
(10, 6), (10, 7), (10, 8), (10, 9), (10, 10);

-- =============================================
-- 12. DOCTOR EQUIPMENT (Link Doctors to Equipment)
-- =============================================
INSERT INTO Doctor_Equipment (DID, EID) VALUES
(1, 4), -- Cardiologist uses ECG
(2, 7), -- Pediatrician uses BP Monitor
(3, 9), -- Dermatologist uses Surgical Light
(4, 1), -- Neurologist uses MRI
(5, 2), -- Ortho uses X-Ray
(6, 7), -- GP uses BP Monitor
(7, 4), -- Cardiologist uses ECG
(8, 6), -- Dentist uses Dental Chair
(9, 1), -- Psychiatrist uses MRI (occasionally)
(10, 9); -- Ophthalmologist uses Surgical Light

-- =============================================
-- 13. APPOINTMENT EQUIPMENT (Link Appointments to Equipment)
-- =============================================
INSERT INTO Appointment_Equipment (EID, AID) VALUES
(4, 1), (7, 2), (9, 3), (1, 4), (2, 5),
(7, 6), (4, 7), (6, 8), (1, 9), (9, 10);