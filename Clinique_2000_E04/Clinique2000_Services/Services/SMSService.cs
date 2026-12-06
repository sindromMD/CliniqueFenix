using Clinique2000_DataAccess.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IO.ClickSend.ClickSend.Api;
using IO.ClickSend.Client;
using IO.ClickSend.ClickSend.Model;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Net.Http;
using Clinique2000_Core.Models;
using Clinique2000_Core.ViewModels;
using Clinique2000_Services.IServices;
using Newtonsoft.Json.Linq;
using Humanizer;
using Microsoft.Extensions.Configuration;


namespace Clinique2000_Services.Services
{
    public class SMSService:ISMSService
    {

        private readonly CliniqueDbContext _dbcontext;
        private readonly IConfiguration _configuration;
        private readonly IPatientService _patientService;


        public SMSService(
            CliniqueDbContext dbcontext,
            IPatientService patientService,
            IConfiguration configuration)
        {

            _dbcontext = dbcontext;
            _patientService=patientService;
            _configuration = configuration;

        }

        private SMSApi CreateSmsApi()
        {
            var username = _configuration["ClickSend:Username"];
            var password = _configuration["ClickSend:Password"];
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException("ClickSend credentials are not configured.");
            }

            return new SMSApi(new Configuration
            {
                Username = username,
                Password = password
            });
        }

        public void SendSMS(string phoneNumber)
        {


            var listOfSms = new List<SmsMessage>
          {
             new SmsMessage(to: $"+1{phoneNumber}", body: "test message", source: "sdk",from:"+15142290514",country:"Canada")
          };

            var smsCollection = new SmsMessageCollection(listOfSms);
            CreateSmsApi().SmsSendPost(smsCollection);
        }



        public void SendConfirmationSMS(Consultation consultation, string phoneNumber)
        {
            var patient = consultation.Patient;
            var messageBody = $"Bonjour, {patient.Nom} {patient.Prenom}! " +
                              $"Confirmation consultation: {consultation.HeureDateDebutPrevue.ToShortDateString()} " +
                              $"à {consultation.HeureDateFinPrevue.ToShortTimeString()}, " +
                              $"Clinique: {consultation.PlageHoraire.ListeAttente.Clinique.NomClinique}. " +
                              $"Merci, Clinique2000.";

            var listOfSms = new List<SmsMessage>
         {
        new SmsMessage(to: $"+1{phoneNumber}", body: messageBody, source: "sdk", from: "+15142290514")
          };

            var smsCollection = new SmsMessageCollection(listOfSms);
             CreateSmsApi().SmsSendPostAsync(smsCollection);

        }


        public void SendConfirmationSMSApresImportationPatient(string phoneNumber)
        {
            var user= _dbcontext.Users.FirstOrDefault(u => u.PhoneNumber == phoneNumber);
            var patient =  _patientService.GetPatientParUserIdAsync(user.Id).Result;


            var messageBody = $"Bonjour, {patient.Nom} {patient.Prenom}! " +
                              $"Votre dossier patient a été enregistré avec succès au système Clinique2000. " +
                              $"Merci, Clinique2000.";

            var listOfSms = new List<SmsMessage>
        {
        new SmsMessage(to: $"+1{phoneNumber}", body: messageBody, source: "sdk", from: "+15142290514")
        };

            var smsCollection = new SmsMessageCollection(listOfSms);
            CreateSmsApi().SmsSendPostAsync(smsCollection);
        }


        public void SendConsultationReminderSMS(Consultation consultation)
        {
            var patient = consultation.Patient;
            var messageBody = $"Bonjour, {patient.Nom} {patient.Prenom}! " +
                              $"Rappel consultation: {consultation.HeureDateDebutPrevue.ToShortDateString()} " +
                              $"à {consultation.HeureDateFinPrevue.ToShortTimeString()}, " +
                              $"Clinique: {consultation.PlageHoraire.ListeAttente.Clinique.NomClinique}. " +
                              $"Merci, Clinique2000.";

            var listOfSms = new List<SmsMessage>
            {
                new SmsMessage(to: $"+1{patient.NumTelephone}", body: messageBody, source: "sdk", from: "+15142290514")
            };

            var smsCollection = new SmsMessageCollection(listOfSms);
            CreateSmsApi().SmsSendPostAsync(smsCollection);

        }





    }
}
