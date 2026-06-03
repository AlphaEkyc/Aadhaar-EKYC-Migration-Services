using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("adm_customer_upload_documents")]
public class AdmCustomerUploadDocuments
{
    [Key]
    [Column("customer_document_id")]
    public long CustomerDocumentId { get; set; }

    [Column("customer_manager_pk")]
    public long? CustomerManagerPk { get; set; }

    [Column("ekyc_transaction_log_id")]
    public long? EkycTransactionLogId { get; set; }

    [Column("customer_detail_id")]
    public long? CustomerDetailId { get; set; }

    [Column("ekyc_pdf")]
    public string EkycPdf { get; set; }

    [Column("document_type")]
    public string DocumentType { get; set; }

    [Column("reference_key_vault")]
    public string ReferenceKeyVault { get; set; }

    [Column("document_name")]
    public string DocumentName { get; set; }

    [Column("ekyc_photo")]
    public string EkycPhoto { get; set; }

    [Column("photo_type")]
    public string PhotoType { get; set; }

    [Column("photo_name")]
    public string PhotoName { get; set; }

    [Column("created_by")]
    public long? CreatedBy { get; set; }

    [Column("created_date")]
    public DateTime? CreatedDate { get; set; }

    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("updated_by")]
    public long? UpdatedBy { get; set; }

    [Column("updated_date")]
    public DateTime? UpdatedDate { get; set; }

    [Column("deleted_by")]
    public long? DeletedBy { get; set; }

    [Column("deleted_date")]
    public DateTime? DeletedDate { get; set; }

    [Column("row_guid")]
    public Guid? RowGuid { get; set; }
}