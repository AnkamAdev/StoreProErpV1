using StoreProERP.Infrastructure.Logging;
using StoreProERP.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StoreProERP.Forms;
public partial class EmailInvoiceForm : Form
{
    private readonly IEmailService _emailService;

    private readonly List<string>
        _attachmentFiles = new();


    // =====================================================
    // Constructor
    // =====================================================

    public EmailInvoiceForm(
        IEmailService emailService,
        string recipientEmail,
        string subject,
        string message,
        string pdfFilePath)
    {
        FileLogger.LogMessage(
    "EmailInvoiceForm constructed.");

        InitializeComponent();

        _emailService =
            emailService;

        // -------------------------------------------------
        // Populate email fields
        // -------------------------------------------------

        txtTo.Text =
            recipientEmail;

        txtSubject.Text =
            subject;

        txtMessage.Text =
            message;

        // -------------------------------------------------
        // Add generated invoice PDF
        // as the initial attachment.
        //
        // The user is allowed to remove it.
        // -------------------------------------------------

        if (!string.IsNullOrWhiteSpace(
                pdfFilePath)
            &&
            File.Exists(
                pdfFilePath))
        {
            _attachmentFiles.Add(
                pdfFilePath);
        }

        RefreshAttachmentList();
    }


    // =====================================================
    // Refresh attachment list
    // =====================================================

    private void RefreshAttachmentList()
    {
        lstAttachments.Items.Clear();

        foreach (var file
                 in _attachmentFiles)
        {
            lstAttachments.Items.Add(
                Path.GetFileName(
                    file));
        }
    }


    // =====================================================
    // Browse / Add Attachments
    // =====================================================

    private void btnBrowseAttachments_Click(
        object sender,
        EventArgs e)
    {
        using OpenFileDialog dialog =
            new();

        dialog.Title =
            "Add Email Attachments";

        dialog.Multiselect =
            true;

        dialog.CheckFileExists =
            true;

        dialog.CheckPathExists =
            true;

        dialog.Filter =
            "All Files (*.*)|*.*|" +
            "PDF Files (*.pdf)|*.pdf|" +
            "Image Files (*.jpg;*.jpeg;*.png)|" +
            "*.jpg;*.jpeg;*.png|" +
            "Documents (*.doc;*.docx;*.xls;*.xlsx)|" +
            "*.doc;*.docx;*.xls;*.xlsx";

        if (dialog.ShowDialog(this)
            != DialogResult.OK)
        {
            return;
        }

        foreach (var file
                 in dialog.FileNames)
        {
            bool alreadyAttached =
                _attachmentFiles.Any(
                    existingFile =>
                        string.Equals(
                            existingFile,
                            file,
                            StringComparison
                                .OrdinalIgnoreCase));

            if (!alreadyAttached)
            {
                _attachmentFiles.Add(
                    file);
            }
        }

        RefreshAttachmentList();
    }


    // =====================================================
    // Remove Attachment
    // =====================================================

    private void btnRemoveAttachment_Click(        object sender,        EventArgs e)
    {
        if (lstAttachments.SelectedIndex < 0)
        {
            MessageBox.Show(
                "Please select an attachment to remove.",
                "Email Invoice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        int selectedIndex =
            lstAttachments.SelectedIndex;

        _attachmentFiles.RemoveAt(
            selectedIndex);

        RefreshAttachmentList();
    }


    // =====================================================
    // Send Email
    // =====================================================

    private async void btnSend_Click(        object sender,        EventArgs e)
    {
        // -------------------------------------------------
        // Validate email service availability
        // -------------------------------------------------

        if (_emailService == null)
        {
            MessageBox.Show(
                "Email service is not available.",
                "Email Invoice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return;
        }
        // -------------------------------------------------
        // Validate recipient
        // -------------------------------------------------

        if (string.IsNullOrWhiteSpace(
                txtTo.Text))
        {
            MessageBox.Show(
                "Please enter the recipient email address.",
                "Email Invoice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            txtTo.Focus();

            return;
        }

        // -------------------------------------------------
        // Validate subject
        // -------------------------------------------------

        if (string.IsNullOrWhiteSpace(
                txtSubject.Text))
        {
            MessageBox.Show(
                "Please enter the email subject.",
                "Email Invoice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            txtSubject.Focus();

            return;
        }

        // -------------------------------------------------
        // Check attachment files
        // -------------------------------------------------

        foreach (var file
                 in _attachmentFiles)
        {
            if (!File.Exists(file))
            {
                MessageBox.Show(
                    "The following attachment " +
                    "could not be found:"
                    + Environment.NewLine
                    + Environment.NewLine
                    + Path.GetFileName(file),
                    "Email Invoice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
        }



        try
        {
            btnSend.Enabled =
                false;

            btnCancel.Enabled =
                false;

            btnBrowseAttachments.Enabled =
                false;

            btnRemoveAttachment.Enabled =
                false;

            Cursor =
                Cursors.WaitCursor;

            // ---------------------------------------------
            // Send email with current attachment list
            // ---------------------------------------------

            await _emailService
                .SendInvoiceAsync(
                    txtTo.Text.Trim(),
                    txtSubject.Text.Trim(),
                    txtMessage.Text.Trim(),
                    _attachmentFiles);

            MessageBox.Show(
                "Invoice emailed successfully.",
                "Email Invoice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult =
                DialogResult.OK;

            //Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Unable to email invoice."
                + Environment.NewLine
                + Environment.NewLine
                + ex.Message,
                "Email Invoice",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnSend.Enabled =
                true;

            btnCancel.Enabled =
                true;

            btnBrowseAttachments.Enabled =
                true;

            btnRemoveAttachment.Enabled =
                true;

            Cursor =
                Cursors.Default;
        }
    }


    // =====================================================
    // Cancel
    // =====================================================

    private void btnCancel_Click(
        object sender,
        EventArgs e)
    {
        DialogResult =
            DialogResult.Cancel;

        Close();
    }


    private void EmailInvoiceForm_FormClosing(
    object? sender,
    FormClosingEventArgs e)
    {
        FileLogger.LogMessage(
            $"EmailInvoiceForm closing. " +
            $"Reason: {e.CloseReason}");
    }

    private void EmailInvoiceForm_FormClosed(
    object? sender,
    FormClosedEventArgs e)
    {
        FileLogger.LogMessage(
            $"EmailInvoiceForm closed. Reason: {e.CloseReason}");
    }
}
