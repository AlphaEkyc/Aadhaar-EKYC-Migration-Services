using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Helper
{
    public static class EkycErrorMapper
    {

        private static readonly Dictionary<string, string> ErrorCodes = new()
        {

            { "100", "Pi (basic) attributes of demographic data did not match" },
            { "110", "Aadhaar number does not have email ID" },
            { "111", "Aadhaar number does not have mobile number" },
            { "112", "Aadhaar number does not have both email ID and mobile number" },
            { "113", "Aadhaar Number doesn’t have verified email ID" },
            { "114", "Aadhaar Number doesn’t have verified Mobile Number" },
            { "115", "Aadhaar Number doesn’t have verified email and Mobile" },

            { "200", "Pa (address) attributes of demographic data did not match" },

            { "300", "Biometric data did not match" },
            { "310", "Duplicate fingers used" },
            { "311", "Duplicate Irises used" },
            { "312", "FMR and FIR cannot be used in same transaction" },
            { "313", "Single FIR record contains more than one finger" },
            { "314", "Number of FMR/FIR should not exceed 10" },
            { "315", "Number of IIR should not exceed 2" },
            { "316", "Number of FID should not exceed 1" },
            { "317", "Number of biometric modalities should not exceed 2" },
            { "318", "BFD transaction should not contain other modalities in input" },

            { "330", "Biometrics locked by Aadhaar holder" },
            { "331", "Aadhaar locked by Aadhaar number holder for all authentications" },
            { "332", "Aadhaar number usage is blocked by Aadhaar number holder" },

            // =========================
            // OTP ERRORS
            // =========================

            { "400", "Invalid OTP value" },
            { "401", "Invalid TKN value" },
            { "402", "Txn value did not match with Request OTP API" },
            { "403", "Maximum number of attempts for OTP match is exceeded or OTP is not generated. Please generate a fresh OTP and try to authenticate again."},


            { "500", "Invalid encryption of session key" },
            { "501", "Invalid certificate identifier in ci attribute of Skey" },
            { "502", "Invalid encryption of Pid" },
            { "503", "Invalid encryption of Hmac" },
            { "504", "Session key re-initiation required" },

            { "510", "Invalid Auth XML format" },
            { "0510", "Invalid Otp XML format." },
            { "511", "Invalid PID XML format" },
            { "512", "Invalid consent value in rc attribute of Auth." },
            { "513", "Invalid Protobuf Format." },
            { "514", "Invalid UID token in input." },
            { "515", "Invalid VID Number in input." },
            { "517", "Expired VID is used in input." },
            { "520", "Invalid “tid” value" },
            { "521", "Invalid “dc” code under Meta tag" },
            { "522", "Invalid IDC code under Meta tag" },
            { "0520", "Invalid device." },
            { "0521", "Invalid mobile number." },
            { "0522", "Invalid type attribute." },
            { "0523", "Invalid ts attribute. Either it is not in correct format or is older than 20 min." },

            { "524", "Invalid “mi” code under Meta tag" },
            { "527","Invalid “mc” code under Meta tag" },
            { "528", "Device key rotation related issue." },
            { "530", "Invalid authenticator code" },
            { "531", "Invalid SUBAUA code" },
            { "540", "Invalid Auth XML version" },
            { "0540", "Invalid OTP XML version." },
            { "541", "Invalid PID XML version" },
            { "542", "AUA not authorized for ASA. This error will be returned if AUA and ASA do not have linking in the portal" },
            { "543", "Sub-AUA not associated with “AUA”. This error will be returned if Sub-AUA specified in “sa” attribute is not added as “Sub-AUA” in portal" },
            { "550", "Invalid “Uses” element attributes" },
            { "551","Invalid “tid” value." },
            { "552", "Invalid wadh element." },
            { "553", "Registered devices currently not supported. This feature is being implemented in a phased manner."},
            { "554","Public devices are not allowed to be used" },
            { "555", "rdsId is invalid and not part of certification registry" },
            { "556", "rdsVer is invalid and not part of certification registry" },
            { "557", "dpId is invalid and not part of certification registry" },
            { "558", "Invalid dih" },
            { "559", "Device Certificat has expired" },
            { "560", "DP Master Certificate has expired" },

            { "561", "Request expired (Pid->ts value is older than threshold configured in authentication server)" },

            { "562", "Timestamp value is future time" },

            { "563", "Duplicate request" },

            { "564", "HMAC Validation failed" },
            { "565", " AUA license has expired" },
            { "566", "Invalid non-decryptable license key." },
            { "O566", "ASA license key has expired or is invalid." },

            { "567", "Invalid input due to unsupported characters" },
            { "568", "Unsupported Language" },

            { "569", "Digital signature verification failed" },

            { "570", "Invalid key info in digital signature" },

            { "571", "PIN Requires reset" },
            { "572", "Invalid biometric position" },
            { "573", "Pi usage not allowed as per license" },
            { "574", "Pa usage not allowed as per license" },
            { "575", "Pfa usage not allowed as per license" },
            { "576", "FMR usage not allowed as per license" },
            { "577", "FIR usage not allowed as per license" },
            { "578", "IIR usage not allowed as per license" },
            { "579", "OTP usage not allowed as per license" },
            { "580", "PIN usage not allowed as per license" },
            { "581", "Fuzzy matching usage not allowed as per license" },
            { "582", "Local language usage not allowed as per license" },

            { "584", "Invalid pincode in LOV attribute under Meta tag" },
            { "585", "Invalid geo-code in LOV attribute under Meta tag" },
            { "586", "FID usage not allowed as per license" },

            { "587", "Name space not allowed" },
            { "588", "Registered device not allowed as per license" },

            { "590", "Public device not allowed as per license" },

            { "591", "BFD usage is not allowed as per license." },
            { "710", "Missing Pi data as specified in Uses" },
            { "720", "Missing Pa data as specified in Uses" },
            { "721", "Missing Pfa data as specified in Uses" },
            { "730", "Missing PIN data as specified in Uses" },
            { "740", "Missing OTP data as specified in Uses" },

            { "800", "Invalid biometric data" },

            { "810", "Missing biometric data as specified in Uses" },

            { "811", "Missing biometric data in CIDR for the given Aadhaar number" },

            { "812", "Resident has not done Best Finger Detection. Application should initiate BFD application to help resident identify their best fingers. See Aadhaar Best Finger Detection API specification." },

            { "820", "Missing or empty value for bt attribute in Uses element" },

            { "821", "Invalid value in the bt attribute of Uses element" },

            { "822", "Invalid value in the bs attribute of Bio element within Pid." },

            { "901", "No authentication data found in the request (this corresponds to a scenario wherein none of the auth data Demo, Pv, or Bios is present)" },

            {  "902", "Invalid dob value in the Pi element (this corresponds to scenarios wherein dob attribute is not of the format YYYY or YYYY-MM-DD, or the age of resident is not in valid range)" },

            { "910", "Invalid mv value in the Pi element" },

            { "911", "Invalid mv value in the Pfa element" },

            { "912", "Invalid ms value" },

            { "913", "Both Pa and Pfa are present in the authentication request (Pa and Pfa are mutually exclusive)" },

            { "914", "Face alone is not allowed as biometric modality. You should send face along with another biometric modality like Finger or IRIS or OTP." },

            { "915", "Face auth is not allowed for this age of resident." },

            { "916", "Invalid face Image format in input." },

            { "917", "Invalid face capture type." },

            { "930", "Technical error that are internal to authentication server" },
            { "931", "Technical error that are internal to authentication server" },
            { "932", "Technical error that are internal to authentication server" },
            { "933", "Technical error that are internal to authentication server" },
            { "934", "Technical error that are internal to authentication server" },
            { "935", "Technical error that are internal to authentication server" },
            { "936", "Technical error that are internal to authentication server" },
            { "938", "Technical error that are internal to authentication server" },
{ "939", "Technical error that are internal to authentication server" },

{ "940", "Unauthorized ASA channel" },

{ "941", "Unspecified ASA channel" },

{ "950", "Could not generate and/or send OTP." },

{ "951", "Biometric lock related technical error" },

{ "952", "OTP Flooding error." },

{ "953", "Exceeded Maximum OTP generation Limit. Try After some time" },

{ "980", "Unsupported option" },

{ "995", "Aadhaar suspended by competent authority" },

{ "996", "Aadhaar cancelled (Aadhaar is not in authenticable status)." },

{ "997", "Aadhaar suspended (Aadhaar is not in authenticatable status)." },

{ "998", "Invalid Aadhaar Number/Virtual ID." },

{ "999", "Unknown error" },

{ "A201", "Aadhaar number is incorrect. Resident shall use correct Aadhaar" },

{ "A202", "Authentication temporarily not available, resident shall retry after sometime." },

{ "A301", "Aadhaar cancelled due to erroneous enrolment (Iris). Shall re-enrol if resident does not have a valid Aadhaar" },

{ "A302", "Aadhaar suspended due to Biometrics integrity issue. Resident shall visit Permanent Enrolment Centre with document proofs for update." },

{ "A303", "Aadhaar suspended due to Demographic integrity issue. Resident shall visit Permanent Enrolment Centre or UIDAI website with document proofs for update." },

{ "A304", "Aadhaar suspended due to Address dispute. Resident shall visit Permanent Enrolment Centre with document proofs for update" },

{ "A305", "Aadhaar suspended due to Photo dispute. Resident shall visit Permanent Enrolment Centre with document proofs for update" },

{ "A306", "Aadhaar suspended due to Age dispute. Resident shall update the age." },

{ "A307", "Aadhaar suspended since child has not updated biometrics after age of 5. Resident shall update the biometrics." },

{ "A308", "Aadhaar suspended since resident has not updated biometrics after age of 15. Resident shall update the biometrics." },

{ "A309", "Aadhaar is locked by resident. Resident shall follow the unlocking process." },

{ "A401", "Aadhaar cancelled being a duplicate. Resident shall use valid Aadhaar" },

{ "A402", "Aadhaar cancelled due to disputed enrolment. Shall re-enrol if resident does not have a valid Aadhaar" },

{ "A403", "Aadhaar cancelled due to technical issues. Resident shall contact UIDAI contact centre" },

{ "A404", "Aadhaar cancelled due to disputed enrolment (BE). Shall re-enrol if resident does not have a valid Aadhaar" },

{ "A405", "Aadhaar cancelled due to erroneous enrolment (Iris). Shall re-enrol if resident does not have a valid Aadhaar" },

{ "E-000", "Request received is a HTTP request" },

{ "E-001", "Request received is a get request" },

{ "E-100", "AUTH XML Not Parsed Properly." },

{ "E-101", "KYC XML Not Parsed Properly." },

{ "E-102", "Audit Logging in DB is failed for request." },

{ "E-103", "Audit Logging in DB is failed for response." },

{ "E-104", "Audit Logging in DB is failed for Error occurred." },

{ "E-105", "KYC XSD Validation Failed." },

{ "E-106", "KYC Request Signature Verification Failed." },

{ "E-107", "AUTH Signature Verification Failed." },

{ "E-108", "IP Verification failed for entity." },

{ "E-109", "Blank Response Received from UIDAI" },

{ "E-110", "Unable to Decrypt Response at KSA." },

{ "E-111", "KYC Response Signature Verification Failed." },

{ "E-112", "BFD XSD Validation Failed" },

{ "E-113", "OTP XSD Validation Failed." },

{ "E-114", "KYC Response XML Not Parsed Properly." },

{ "E-115", "AUTH Response XML Not Parsed Properly" },

{ "E-116", "Signed Auth XML Generation Error." },

{ "E-117", "Signed KYC XML Generation Error." },

{ "E-118", "Auth Response Signature Verification Failed" },

{ "E-119", "ASA/KSA is unable to connect to UIDAI server" },

{ "E-120", "Auth XSD Validation Failed." },

{ "E-122", "Property File unavailable." },

{ "E-123", "BFD Request XML Not Parsed Properly." },

{ "E-124", "OTP Request XML Not Parsed Properly." },

{ "E-125", "BFD Request Signature Verification Failed" },

{ "E-126", "OTP Request Signature Verification Failed" },

{ "E-127", "Signed BFD XML Generation Error." },

{ "E-128", "Signed OTP XML Generation Error" },

{ "E-129", "BFD Response XML Not Parsed Properly." },

{ "E-130", "OTP Response XML Not Parsed Properly." },

{ "E-131", "XML Decryption Error." },

{ "E-132", "Error during KYC Request Signature Verification" },

{ "E-133", "Error during KYC Response Signature Verification." },

{ "E-134", "Error during AUTH Request Signature Verification." },

{ "E-135", "Error during AUTH Response Signature Verification." },

{ "E-136", "Error during BFD Request Signature Verification." },

{ "E-137", "Error during OTP Request Signature Verification." },

{ "E-138", "Error during KYC XSD Validation." },

{ "E-139", "Error during AUTH XSD Validation" },

{ "E-140", "Error during BFD XSD Validation." },

{ "E-141", "Error during OTP XSD Validation." },

{ "E-142", "Error during IP Verification" },

{ "E-143", "Response Received is E" },

{ "E-144", "BFD Response Signature Verification." },

{ "E-145", "OTP Signature Tag Missing in Request XML" },

{ "E-199", "KSA/ASA Internal Error" },

{ "E-200", "One of the Mandatory Sub-Aua element is null" },

{ "E-201", "Error while validating strSaCd parameter" },

{ "E-202", "One of the Mandatory Sub-Aua element is Blank" },

{ "E-203", "Error while validating strAadhaar parameter" },

{ "E-204", "Error while validating strAadhaarName parameter." },

{ "E-205", "Error while validating strYear parameter." },

{ "E-206", "Error while validating strGender parameter." },

{ "E-207", "Error while validating strTransId parameter." },

{ "E-208", "Error while validating strUDC parameter" },

{ "E-209", "Error while validating strMV parameter." },

{ "E-210", "Value of mvThreshold in property file should be in range 1-100." },

{ "E-211", "Error while validating strLang : If strLname is provided then strLang is mandatory" },

{ "E-212", "Error while validating strLmv parameter. Value should be in range 1-100 (inclusive)" },

{ "E-213", "DSC Signature Validation Failed for Sub-Aua" },

{ "E-214", "Error while validating strOtp parameter" },

{ "E-215", "Error while validating strRequestType parameter" },

{ "E-216", "Error while validating strBioType parameter" },

{ "E-217", "Error while validating strFingerOnePos parameter" },

{ "E-218", "Error while validating strFingerTwoPos parameter" },

{ "E-219", "Error while validating strMS parameter" },

{ "E-220", "Blank Signature Tag Exception" },

{ "E-221", "Incorrect OTP Version" },

{ "E-222", "Error during MOU Request Signature Verification" },

{ "E-223", "Error during MOU Response Signature Verification" },

{ "E-224", "Error during MOU XSD Validation" },

{ "E-225", "MOU XSD Validation Failed" },

{ "E-226", "MOU Request Signature Verification Failed" },

{ "E-227", "MOU Response Signature Verification Failed" },

{ "E-228", "MOU XML Not Parsed Properly" },

{ "E-229", "MOU Response XML Not Parsed Properly" },

{ "E-230", "Error during DSC signature verification for Sub-AUA" },

{ "E-231", "Signed MOU XML Generation Error" },

{ "E-232", "RESIDENT AUTH XML Not Parsed Properly" },

{ "E-233", "OPERATOR AUTH XML Not Parsed Properly" },

{ "E-234", "MOU Signature Tag Missing in Request XML" },

{ "E-235", "Request Signature Verification Failed" },

{ "E-236", "Error during Request Signature Verification" },

{ "E-237", "Error during KYC Response Encryption" },

{ "E-555", "Duplicate Transaction Id Error." },

{ "E-563", "Read timeout while connecting to UIDAI" },

{ "K-100", "Resident authentication failed" },

{ "K-200", "Resident data currently not available" },

{ "K-540", "Invalid KYC XML" },

{ "K-541", "Invalid e-KYC API version" },

{ "K-542", "Invalid resident consent (rc attribute in Kyc element)" },

{ "K-543", "Invalid timestamp (ts attribute in Kyc element)" },

{ "K-544", "Invalid resident auth type (ra attribute in Kyc element does not match what is in PID block)" },

{ "K-545", "Resident has opted-out of this service. This feature is not implemented currently." },

{ "K-546", "Invalid value for pfr attribute" },

{ "K-547", "Invalid value for wadh attribute within PID block" },

{ "K-550", "Invalid Uses attribute" },

{ "K-551", "Invalid Txn namespace" },

{ "K-552", "Invalid License key" },

{ "K-569", "Digital signature verification failed for e-KYC XML" },

{ "K-570", "Invalid key info in digital signature for e-KYC XML (it is either expired, or does not belong to the AUA or is not created by a well-known Certification Authority)" },

{ "K-600", "AUA is invalid or not an authorized KUA" },

{ "K-601", "ASA is invalid or not an authorized ASA" },

{ "K-602", "KUA encryption key not available" },

{ "K-603", "ASA encryption key not available" },

{ "K-604", "ASA Signature not allowed" },

{ "K-605", "Neither KUA key nor ASA encryption key are available" },

{ "K-955", "Technical Failure" },

{ "K-999", "Unknown error" },

{ "M-100", "Resident authentication failed, see Rar element to see details of resident authentication error." },

{ "M-110", "Operator authentication failed, see Oar element to see details of operator authentication error" },

{ "M-111", "RESIDENT_OPERATOR_UID_SAME" },

{ "M-120", "Authentication code that was sent under Oad is invalid. Operator must be re-authenticated." },

{ "M-121", "Aadhaar number of the operator does not match with the earlier authentication request for which response code was provided." },

{ "M-200", "Update service currently not available." },

{ "M-540", "Invalid Mobile Update XML." },

{ "M-541", "Invalid Mobile Update API version." },

{ "M-542", "Invalid resident consent (rc attribute in Mou element)" },

{ "M-543", "Invalid timestamp (ts attribute in Mou element)" },

{ "M-544", "Invalid resident auth type (ra attribute in Mou element does not match what is in PID block within Rad)." },

{ "M-545", "Resident has opted-out of this service." },

{ "M-546", "Invalid mobile verification code." },

{ "M-547", "Invalid email address (nem value has invalid format)." },

{ "M-548", "Invalid value for data sharing consent (dsc value is invalid)." },

{ "M-551", "Invalid Txn namespace either for UMN:R or for UMN:O" },

{ "M-553", "INVALID RESIDENT AUTH XML" },

{ "M-569", "Digital signature verification failed for Mobile Update XML" },

{ "M-570", "Invalid key info in digital signature for Mobile Update XML (it is either expired, or does not belong to the AUA or is not created by a well-known Certification Authority)" },

{ "M-600", "AUA is invalid or not an authorized to call this API" },

{ "M-999", "Unknown error" },

{ "T-100", "Invalid value (Aadhaar number) in id attribute" },

{ "T-200", "The Aadhaar number in id (Aadhaar number) and inside eKYC XML must be the same" },

{ "T-500", "Invalid encryption of session key" },

{ "T-501", "Invalid certificate identifier in ci attribute of Skey" },

{ "T-502", "Invalid encryption of TokenizeData" },

{ "T-503", "Invalid encryption of Hmac" },

{ "T-510", "Invalid Tokenize API XML format" },

{ "T-542", "AUA not authorized for ASA. This error will be returned if AUA and ASA do not have linking in the portal" },

{ "T-562", "Timestamp value is future time (value specified in ts is ahead of CIDR time beyond acceptable threshold)." },

{ "T-563", "Duplicate request (this error occurs when exactly same Tokenize request was re-sent by AUA)" },

{ "T-564", "HMAC Validation failed" },

{ "T-565", "AUA license has expired" },

{ "T-566", "Invalid non-decryptable license key" },

{ "T-569", "Digital signature verification failed (means that Tokenize request XML was modified after it was signed)" },

{ "T-570", "Invalid key info in digital signature (this means that certificate used for signing the tokenization request is not valid. It is either expired or does not belong to the AUA or is not created by a well-known Certification Authority)" },

{ "T-930", "Technical error that are internal to CIDR." },

{ "T-940", "Unauthorized ASA channel" },

{ "T-941", "Unspecified ASA channel" },

{ "T-999", "Unknown error" },

{ "ER-017", "Some Exception Occurred. Check Log For More Details" },

{ "ER-001", "AUA is Unable to connect to ASA/UIDAI Server" }





        };


        public static string GetErrorMessage(string? errorcode)
        {
            if(string.IsNullOrEmpty(errorcode))
                return "Unknown Error";

            return ErrorCodes.TryGetValue(errorcode.Trim(), out var message)
            ? message
                : "NO Response From UIDAI";
        }

    }
}
