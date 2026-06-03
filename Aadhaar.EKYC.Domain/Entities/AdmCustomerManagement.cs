using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("adm_customer_management")]
public class AdmCustomerManagement
{
    [Key]
    [Column("customer_detail_id")]
    public long CustomerDetailId { get; set; }

    [Column("ekyc_transaction_log_id")]
    public long? EkycTransactionLogId { get; set; }

    [Column("customer_reference_number")]
    public string CustomerReferenceNumber { get; set; }

    [Column("first_name")]
    public string FirstName { get; set; }

    [Column("middle_name")]
    public string MiddleName { get; set; }

    [Column("last_name")]
    public string LastName { get; set; }

    [Column("reference_key_vault")]
    public string ReferenceKeyVault { get; set; }

    [Column("adharcard_no")]
    public string AdharcardNo { get; set; }

    [Column("uid_token")]
    public string UidToken { get; set; }

    [Column("uid_name")]
    public string UidName { get; set; }

    [Column("birth_date")]
    public DateTime? BirthDate { get; set; }

    [Column("gender")]
    public string Gender { get; set; }

    [Column("mobile_no")]
    public string MobileNo { get; set; }

    [Column("email_id")]
    public string EmailId { get; set; }

    [Column("care_of")]
    public string CareOf { get; set; }

    [Column("house")]
    public string House { get; set; }

    [Column("street")]
    public string Street { get; set; }

    [Column("landmark")]
    public string Landmark { get; set; }

    [Column("locality")]
    public string Locality { get; set; }

    [Column("vtc")]
    public string Vtc { get; set; }

    [Column("sub_dist")]
    public string SubDist { get; set; }

    [Column("dist")]
    public string Dist { get; set; }

    [Column("state")]
    public string State { get; set; }

    [Column("country")]
    public string Country { get; set; }

    [Column("pincode")]
    public string Pincode { get; set; }

    [Column("post_office_name")]
    public string PostOfficeName { get; set; }

    [Column("cbs_customer_id")]
    public string CbsCustomerId { get; set; }

    [Column("ekyc_done_by")]
    public string EkycDoneBy { get; set; }

    [Column("time_till_valid")]
    public DateTime? TimeTillValid { get; set; }

    [Column("created_by")]
    public long? CreatedBy { get; set; }

    [Column("created_date")]
    public DateTime? CreatedDate { get; set; }

    [Column("organisation_detail_id")]
    public long? OrganisationDetailId { get; set; }

    [Column("birth_place")]
    public string BirthPlace { get; set; }

    [Column("pancard_no")]
    public string PancardNo { get; set; }

    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("is_system_user")]
    public bool? IsSystemUser { get; set; }

    [Column("updated_by")]
    public long? UpdatedBy { get; set; }

    [Column("updated_date")]
    public DateTime? UpdatedDate { get; set; }

    [Column("deleted_by")]
    public long? DeletedBy { get; set; }

    [Column("deleted_date")]
    public DateTime? DeletedDate { get; set; }

    [Column("customer_type_id")]
    public long? CustomerTypeId { get; set; }

    [Column("is_customer")]
    public bool? IsCustomer { get; set; }

    [Column("is_ekyc_done")]
    public bool? IsEkycDone { get; set; }

    [Column("application_number")]
    public string ApplicationNumber { get; set; }

    [Column("last_ekyc_date")]
    public DateTime? LastEkycDate { get; set; }

    [Column("is_display")]
    public bool? IsDisplay { get; set; }

    [Column("vendor_id")]
    public string VendorId { get; set; }

    [Column("is_encrypt")]
    public bool? IsEncrypt { get; set; }

}